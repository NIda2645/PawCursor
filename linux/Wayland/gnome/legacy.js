// GNOME Shell 42–44 uses GJS imports instead of ES modules.
const {Clutter, Gio, GLib} = imports.gi;

function init() {
    return new PointerRelay();
}
