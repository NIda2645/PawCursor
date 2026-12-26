#!/usr/bin/env bash
set -eu -o pipefail
cd "$(dirname "$0")/.."
base=$PWD
dest=$(realpath "${1:-bin/packages}")
qa=$(realpath -m "${2:-bin/qa}")
mkdir -p "$qa"
temp=$(mktemp -d)
trap 'rm -rf "$temp"' EXIT
export XDG_RUNTIME_DIR="$temp/runtime" XDG_CONFIG_HOME="$temp/config" XDG_CACHE_HOME="$temp/cache"
mkdir -m700 "$XDG_RUNTIME_DIR" "$XDG_CONFIG_HOME" "$XDG_CACHE_HOME"
export NO_AT_BRIDGE=1 GSETTINGS_BACKEND=memory LIBGL_ALWAYS_SOFTWARE=1
unset WAYLAND_DISPLAY DISPLAY GDK_BACKEND
cd "$dest"
dpkgarch=$(dpkg --print-architecture)
file=pawcursor_2.1.0_$dpkgarch.deb
dpkg-deb --info "$file"
dpkg-deb -x "$file" "$temp/deb"
test "$(readlink "$temp/deb/usr/bin/pawcursor")" = /opt/pawcursor/PawCursor
desktop-file-validate "$temp/deb/usr/share/applications/io.github.miniongk.PawCursor.desktop"
if [[ $dpkgarch = amd64 ]]; then arch=x64; else arch=arm64; fi
sha256sum -c "checksums-$arch.txt"
bundle=PawCursor-2.1.0-Linux-$arch
tar -zxf "$bundle.tar.gz" -C "$temp"
diff -qr "$temp/$bundle" "$temp/deb/opt/pawcursor"
export PAW_QA_ROOT="$qa" PAW_BIN="$temp/$bundle/PawCursor" PAW_BASE="$base"
test -x "$PAW_BIN"
ldd "$PAW_BIN"
ldd "$temp/$bundle/libPawLinux.so" | tee "$qa/native-libraries.txt"
if grep -q 'not found' "$qa/native-libraries.txt"; then exit 1; fi
"$PAW_BIN" --stress-test
"$temp/deb/opt/pawcursor/PawCursor" --version
if "$PAW_BIN" --studio; then echo "No-display startup must fail gracefully"; exit 1; fi
node --input-type=module --check < "$base/Wayland/gnome/extension.js"
node --check "$base/Wayland/kwin/contents/code/main.js"
unzip -t "$temp/$bundle/Wayland/pawcursor@miniongk.github.io.zip"
unzip -t "$temp/$bundle/Wayland/pawcursor.kwinscript"
cd "$temp"
dbus-run-session -- bash "$base/Tests/desktop.sh"
