import Clutter from 'gi://Clutter';
import Gio from 'gi://Gio';
import GLib from 'gi://GLib';
import {Extension} from 'resource:///org/gnome/shell/extensions/extension.js';

// relay.js is appended when packaging the extension.
export default class PawCursorPointer extends Extension {
    enable() {
        this._relay = new PointerRelay();
        this._relay.enable();
    }

    disable() {
        this._relay.disable();
        this._relay = null;
    }
}
