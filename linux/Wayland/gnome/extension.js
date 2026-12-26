import Clutter from 'gi://Clutter';
import Gio from 'gi://Gio';
import GLib from 'gi://GLib';
import {Extension} from 'resource:///org/gnome/shell/extensions/extension.js';

const service = 'io.github.miniongk.PawCursor.Tracking';
const path = '/io/github/miniongk/PawCursor/Pointer';
const iface = 'io.github.miniongk.PawCursor.Pointer1';

export default class PawCursorPointer extends Extension {
    enable() {
        this._watch = Gio.bus_watch_name(Gio.BusType.SESSION, service,
            Gio.BusNameWatcherFlags.NONE,
            (bus, name, owner) => {
                this._stop();
                this._timer = GLib.timeout_add(GLib.PRIORITY_DEFAULT, 16, () => {
                    const [x, y, state] = global.get_pointer();
                    const m = Clutter.ModifierType;
                    const buttons = (state & m.BUTTON1_MASK ? 1 : 0) |
                        (state & m.BUTTON3_MASK ? 2 : 0) |
                        (state & m.BUTTON2_MASK ? 4 : 0);
                    const value = [x, y, buttons].join(',');
                    if (this._last !== value) {
                        this._last = value;
                        bus.call(owner, path, iface, 'Update', new GLib.Variant('(s)', [value]),
                            null, Gio.DBusCallFlags.NO_AUTO_START, 500, null, null);
                    }
                    return GLib.SOURCE_CONTINUE;
                });
            }, () => this._stop());
    }

    _stop() {
        if (this._timer)
            GLib.Source.remove(this._timer);
        this._timer = 0;
        this._last = null;
    }

    disable() {
        Gio.bus_unwatch_name(this._watch);
        this._watch = 0;
        this._stop();
    }
}
