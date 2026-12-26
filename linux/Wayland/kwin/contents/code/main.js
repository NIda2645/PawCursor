// KWin 6. No input grab or button/keyboard events. Check for an active
// companion before calling it and avoid activating a service on demand.
(function () {
    const name = 'io.github.miniongk.PawCursor.Tracking';
    let checked = 0, active = false, sent = 0;
    function update() {
        const time = Date.now();
        if (time - checked >= 600 || time < checked) {
            checked = time;
            callDBus('org.freedesktop.DBus', '/org/freedesktop/DBus',
                'org.freedesktop.DBus', 'NameHasOwner', name, function (exists) {
                    active = Boolean(exists);
                    if (active) send();
                });
        } else if (active && time - sent >= 10) {
            send();
        }
    }
    function send() {
        const point = workspace.cursorPos;
        sent = Date.now();
        callDBus(name, '/io/github/miniongk/PawCursor/Pointer',
            'io.github.miniongk.PawCursor.Pointer1', 'Update',
            [Math.round(point.x), Math.round(point.y), -1].join(','));
    }
    workspace.cursorPosChanged.connect(update);
    update();
})();
