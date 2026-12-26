#!/usr/bin/env bash
set -euo pipefail
export GDK_BACKEND=x11
export PAW_QA_DIR="$PAW_QA_ROOT/x11"
echo "Checking classic X11 without compositing"
timeout 55 "$PAW_BIN" --smoke-test
xcompmgr -a > "$PAW_QA_ROOT/xcompmgr.log" 2>&1 &
compositor=$!
trap 'kill "$compositor" || true' EXIT
export PAW_QA_DIR="$PAW_QA_ROOT/composited"
echo "Checking X11 with a compositor"
timeout 55 "$PAW_BIN" --smoke-test
"$PAW_BIN" --desktop &
app=$!
sleep 1
"$PAW_BIN" --status | grep 'mode=x11 state=desktop.*hotkey=1'
xdotool mousemove 670 375
sleep .5
xdotool click 1 click 3 click 4
sleep .6
"$PAW_BIN" --status | grep -E 'sounds=[1-9]'
xdotool key alt+p
sleep .6
"$PAW_BIN" --status | grep 'state=studio'
"$PAW_BIN" --desktop
"$PAW_BIN" --mute
"$PAW_BIN" --status | grep 'state=desktop.*muted=1'
"$PAW_BIN" --mute
"$PAW_BIN" --pause
"$PAW_BIN" --status | grep 'state=paused'
"$PAW_BIN" --resume
"$PAW_BIN" --status | grep 'state=desktop'
"$PAW_BIN" --quit
wait "$app"
echo "X11 input, native sound, hotkey, pause and single-instance controls passed"
