"""Exercise the installed package's XCB transfer on an isolated Xvfb server."""
import ctypes as c
import os
import sys
from pathlib import Path

host = c.CDLL(str(Path(sys.argv[1]).with_name("libPawLinux.so")))
read = host.PawReadSpace
read.argtypes = [c.c_int] * 7 + [c.POINTER(c.c_uint32)]
read.restype = c.c_int
buffer = (c.c_uint32 * (320 * 224))()
x11 = c.CDLL("libX11.so.6")


def xcall(name, result, *args):
    call = getattr(x11, name)
    call.restype, call.argtypes = result, args
    return call


ptr, xid, integer = c.c_void_p, c.c_ulong, c.c_int
display = xcall("XOpenDisplay", ptr, c.c_char_p)(None)
assert display
root = xcall("XDefaultRootWindow", xid, ptr)(display)
gc = xcall("XDefaultGC", ptr, ptr, integer)(display, 0)
fill = xcall("XFillRectangle", integer, ptr, xid, ptr, integer, integer, c.c_uint, c.c_uint)
color = xcall("XSetForeground", integer, ptr, ptr, xid)
color(display, gc, 0)
fill(display, root, gc, 60, 30, 640, 448)
color(display, gc, 0xFFFFFF)
fill(display, root, gc, 60, 30, 320, 224)
xcall("XSync", integer, ptr, integer)(display, 0)
assert read(0, 60, 30, 640, 448, 320, 224, buffer) == 1
assert (buffer[17 * 320 + 44] & 0xFFFFFF) == 0xFFFFFF
assert not (buffer[17 * 320 + 180] & 0xFFFFFF)
assert not (buffer[135 * 320 + 44] & 0xFFFFFF)
assert not read(0, 980, 30, 640, 448, 320, 224, buffer)
assert not read(0, 0, 0, 640, 448, 640, 448, buffer)
os.environ["WAYLAND_DISPLAY"] = "wayland-test"
assert not read(0, 60, 30, 640, 448, 320, 224, buffer)
xcall("XCloseDisplay", integer, ptr)(display)
print("X11 virtual patch, origin, scaling, bounds and Wayland exclusion OK")
