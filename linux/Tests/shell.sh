#!/usr/bin/env bash
# Verify the extensions as installed in temporary, nested desktop sessions.
set -euo pipefail
if [[ ${1:-} != session ]]; then
    scratch=$(mktemp -d)
    trap 'rm -rf "$scratch"' EXIT
    export HOME=$scratch XDG_CONFIG_HOME=$scratch/config XDG_DATA_HOME=$scratch/data \
        XDG_CACHE_HOME=$scratch/cache XDG_RUNTIME_DIR=$scratch/run
    mkdir -p -m700 "$XDG_RUNTIME_DIR" "$XDG_CONFIG_HOME" "$XDG_DATA_HOME" "$XDG_CACHE_HOME"
    export LIBGL_ALWAYS_SOFTWARE=1 NO_AT_BRIDGE=1 XDG_SESSION_TYPE=wayland
    timeout 120 xvfb-run -a -s "-noreset -screen 0 1600x1000x24" dbus-run-session -- bash "$0" session
    exit
fi
trap 'echo "Integration failed on line $LINENO" >&2' ERR
log="$HOME/compositor.log"
inside="$HOME/paw.log"
original=$DISPLAY
cp "$XAUTHORITY" "$HOME/outer.auth"
finish() {
    if [[ -n ${app:-} ]]; then kill "$app" 2>/dev/null || true; fi
    if [[ -n ${wm:-} ]]; then kill "$wm" 2>/dev/null || true; fi
    tail -n 50 "$log" 2>/dev/null || true
    tail -n 20 "$inside" 2>/dev/null || true
}
trap finish EXIT
cd /opt/pawcursor
case "$DESKTOP" in
    GNOME|GNOME42)
        export XDG_CURRENT_DESKTOP=GNOME
        gnome-shell --version
        extension=pawcursor@miniongk.github.io.zip
        if [[ $DESKTOP == GNOME42 ]]; then extension=pawcursor-gnome42.zip; fi
        gnome-extensions install "Wayland/$extension"
        gsettings set org.gnome.shell enabled-extensions "['pawcursor@miniongk.github.io']"
        gsettings set org.gnome.shell disable-user-extensions false
        gsettings set org.gnome.desktop.session idle-delay 0
        gnome-shell --nested --wayland --wayland-display=wayland-paw --sm-disable > "$log" 2>&1 &
        wm=$!
        gdbus wait --session --timeout 40 org.gnome.Shell
        sleep 3
        # The optional Extensions management service uses systemd --user
        # on Ubuntu. In a nested bus check dconf and the live bridge directly.
        gsettings get org.gnome.shell enabled-extensions | grep -F pawcursor@miniongk.github.io
        # Use Mutter's XWayland display, not the outer Xvfb session.
        outer=${DISPLAY#:}
        for socket in /tmp/.X11-unix/X*; do
            [[ -S $socket && $socket != "/tmp/.X11-unix/X$outer" ]] || continue
            export DISPLAY=":${socket##*/X}"
            break
        done
        [[ "$DISPLAY" != "$original" ]]
        for f in "$XDG_RUNTIME_DIR"/.mutter-Xwaylandauth.*; do
            if [[ -f $f ]]; then export XAUTHORITY=$f; break; fi
        done
        echo "Nested XWayland on $DISPLAY"
        xdpyinfo | grep 'dimensions:'
        expected=xwayland
        ;;
    KWin|KWin5)
        export XDG_CURRENT_DESKTOP=KDE
        kwin_wayland --version
        tool=kpackagetool6
        if [[ $DESKTOP == KWin5 ]]; then tool=kpackagetool5; fi
        "$tool" --type KWin/Script --install Wayland/pawcursor.kwinscript
        # Enable the installed package in this test user's disposable home.
        printf '[Plugins]\npawcursor-pointerEnabled=true\n' > "$XDG_CONFIG_HOME/kwinrc"
        kwin_wayland --x11-display="$DISPLAY" --width 1280 --height 800 \
            --socket wayland-paw --no-lockscreen > "$log" 2>&1 &
        wm=$!
        gdbus wait --session --timeout 40 org.kde.KWin
        sleep 2
        gdbus call --session --dest org.kde.KWin --object-path /Scripting \
            --method org.kde.kwin.Scripting.isScriptLoaded pawcursor-pointer | grep -i true
        expected=layer
        ;;
    *) exit 2 ;;
esac
export WAYLAND_DISPLAY=wayland-paw
[[ -S "$XDG_RUNTIME_DIR/$WAYLAND_DISPLAY" ]]
pawcursor --desktop > "$inside" 2>&1 &
app=$!
# Do not start a second GtkApplication while the first one is connecting
# to a cold compositor. The tracking endpoint is registered on first tick.
gdbus wait --session --timeout 40 io.github.miniongk.PawCursor.Tracking
# Allow a cold software compositor to allocate its first surfaces before
# measuring input. A D-Bus response alone does not prove the scene is live.
for i in {1..25}; do
    sleep .5
    kill -0 "$app"
    status=$(pawcursor --status)
    if grep -Eq 'frames=[1-9][0-9]+' <<< "$status"; then break; fi
done
echo "$status"
grep -Eq 'frames=[1-9][0-9]+' <<< "$status"
first=$(sed -E 's/.*frames=([0-9]+).*/\1/' <<< "$status")
# Move the host pointer over the nested compositor. No client injects D-Bus
# coordinates during this check. Only the desktop integration can supply them.
for n in {1..10}; do
    XAUTHORITY=$HOME/outer.auth DISPLAY=$original xdotool mousemove "$((280+30*n))" "$((410+n))"
    sleep .25
done
status=$(pawcursor --status)
echo "$status"
grep -q "mode=$expected state=desktop.*bridge=1" <<< "$status"
last=$(sed -E 's/.*frames=([0-9]+).*/\1/' <<< "$status")
((last > first))
grep -Eq "updates=([3-9]|[1-9][0-9]+)( |$)" <<< "$status"
pawcursor --pause
pawcursor --status | grep 'state=paused.*bridge=0'
pawcursor --quit
wait "$app"
app=
echo "$DESKTOP bridge and pause check passed"
