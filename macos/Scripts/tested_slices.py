"""Find an earlier pair of tested binaries when only packaging has changed."""
import json
import os
import subprocess
import sys
import urllib.parse


def run(*args):
    return subprocess.check_output(args, text=True, encoding="utf-8", timeout=25)


def pick():
    env = os.environ
    repo = env["GITHUB_REPOSITORY"]
    branch = env["GITHUB_REF_NAME"]
    if env["GITHUB_EVENT_NAME"] != "push" or env["GITHUB_ACTOR"] != repo.split("/")[0]:
        return None  # A manual run always rebuilds both slices.

    def api(path):
        return json.loads(run("gh", "api", f"repos/{repo}/actions/{path}"))

    # Neither a branch name nor an artifact name alone establishes provenance.
    # Accept only owner-pushed ancestors with identical app/build inputs, both
    # native test jobs green, and both original ZIPs still present.
    current = run("git", "rev-parse", "HEAD").strip()
    ancestors = set(run("git", "rev-list", "--first-parent", "--max-count=12", "HEAD").split()[1:])
    query = urllib.parse.urlencode(dict(branch=branch, event="push", per_page=12))
    names = {"osx-arm64", "osx-x64"}

    def recipe(commit):
        # If the YAML no longer has this structure, fall back to fresh builds.
        workflow = run("git", "show", commit + ":.github/workflows/macos.yml")
        return (workflow.split("\n  mac:\n", 1)[1]
                .split("    name: macOS /", 1)[1].split("\n  universal:", 1)[0])
    native_job = recipe(current)
    for candidate in api("runs?" + query)["workflow_runs"]:
        sha = candidate["head_sha"]
        if (sha not in ancestors or candidate["path"] != ".github/workflows/macos.yml"
                or candidate["status"] != "completed" or candidate["actor"]["login"] != env["GITHUB_ACTOR"]
                or (candidate.get("head_repository") or {}).get("full_name") != repo):
            continue
        paths = run("git", "diff", "--name-only", sha, current).splitlines()
        if set(paths) - {".github/workflows/macos.yml", "macos/Scripts/universal.sh",
                         "macos/Scripts/tested_slices.py", "macos/README.md"}:
            continue
        # Require the native job's checkout, toolchain and commands to match.
        if recipe(sha) != native_job:
            continue
        run_id = int(candidate["id"])
        jobs = api(f"runs/{run_id}/jobs")["jobs"]
        passed = {job["name"] for job in jobs if job["conclusion"] == "success"}
        if not {"macOS / " + n for n in names}.issubset(passed):
            continue
        files = api(f"runs/{run_id}/artifacts")["artifacts"]
        available = {f["name"] for f in files if not f["expired"] and f["size_in_bytes"] > 0}
        if {"PawCursor-" + n for n in names}.issubset(available):
            print(f"Reusing tested native slices from run {run_id} ({sha}).", file=sys.stderr)
            return run_id
    return None


if __name__ == "__main__":
    try:
        result = pick()
    except (OSError, subprocess.SubprocessError, ValueError, IndexError, KeyError, TypeError):
        print("Could not verify an identical build. Compiling fresh slices.", file=sys.stderr)
        result = None
    print(f"run_id={result or ''}")
