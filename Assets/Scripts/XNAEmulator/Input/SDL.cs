using System;
using System.Runtime.InteropServices;
using System.Text;

namespace SDL3
{
    // MobileUO: managed SDL3 API compatibility for Unity, not a native SDL3 binding.
    public static class SDL
    {
        public enum SDL_MessageBoxFlags
        {
            SDL_MESSAGEBOX_ERROR
        }

        public enum SDL_EventType : uint
        {
            SDL_EVENT_WINDOW_MOUSE_ENTER = 0x20C,
            SDL_EVENT_WINDOW_MOUSE_LEAVE = 0x20D,
            SDL_EVENT_WINDOW_FOCUS_GAINED = 0x20E,
            SDL_EVENT_WINDOW_FOCUS_LOST = 0x20F,
            SDL_EVENT_KEY_DOWN = 0x300,
            SDL_EVENT_KEY_UP = 0x301,
            SDL_EVENT_TEXT_INPUT = 0x303,
            SDL_EVENT_MOUSE_MOTION = 0x400,
            SDL_EVENT_MOUSE_BUTTON_DOWN = 0x401,
            SDL_EVENT_MOUSE_BUTTON_UP = 0x402,
            SDL_EVENT_MOUSE_WHEEL = 0x403,
            SDL_EVENT_AUDIO_DEVICE_ADDED = 0x1100,
            SDL_EVENT_AUDIO_DEVICE_REMOVED = 0x1101
        }

        public enum SDL_Keycode : uint
        {
          SDLK_UNKNOWN = 0,
          SDLK_BACKSPACE = 8,
          SDLK_TAB = 9,
          SDLK_RETURN = 13, // 0x0000000D
          SDLK_ESCAPE = 27, // 0x0000001B
          SDLK_SPACE = 32, // 0x00000020
          SDLK_EXCLAIM = 33, // 0x00000021
          SDLK_QUOTEDBL = 34, // 0x00000022
          SDLK_HASH = 35, // 0x00000023
          SDLK_DOLLAR = 36, // 0x00000024
          SDLK_PERCENT = 37, // 0x00000025
          SDLK_AMPERSAND = 38, // 0x00000026
          SDLK_APOSTROPHE = 39, // 0x00000027
          SDLK_LEFTPAREN = 40, // 0x00000028
          SDLK_RIGHTPAREN = 41, // 0x00000029
          SDLK_ASTERISK = 42, // 0x0000002A
          SDLK_PLUS = 43, // 0x0000002B
          SDLK_COMMA = 44, // 0x0000002C
          SDLK_MINUS = 45, // 0x0000002D
          SDLK_PERIOD = 46, // 0x0000002E
          SDLK_SLASH = 47, // 0x0000002F
          SDLK_0 = 48, // 0x00000030
          SDLK_1 = 49, // 0x00000031
          SDLK_2 = 50, // 0x00000032
          SDLK_3 = 51, // 0x00000033
          SDLK_4 = 52, // 0x00000034
          SDLK_5 = 53, // 0x00000035
          SDLK_6 = 54, // 0x00000036
          SDLK_7 = 55, // 0x00000037
          SDLK_8 = 56, // 0x00000038
          SDLK_9 = 57, // 0x00000039
          SDLK_COLON = 58, // 0x0000003A
          SDLK_SEMICOLON = 59, // 0x0000003B
          SDLK_LESS = 60, // 0x0000003C
          SDLK_EQUALS = 61, // 0x0000003D
          SDLK_GREATER = 62, // 0x0000003E
          SDLK_QUESTION = 63, // 0x0000003F
          SDLK_AT = 64, // 0x00000040
          SDLK_LEFTBRACKET = 91, // 0x0000005B
          SDLK_BACKSLASH = 92, // 0x0000005C
          SDLK_RIGHTBRACKET = 93, // 0x0000005D
          SDLK_CARET = 94, // 0x0000005E
          SDLK_UNDERSCORE = 95, // 0x0000005F
          SDLK_GRAVE = 96, // 0x00000060
          SDLK_A = 97, // 0x00000061
          SDLK_B = 98, // 0x00000062
          SDLK_C = 99, // 0x00000063
          SDLK_D = 100, // 0x00000064
          SDLK_E = 101, // 0x00000065
          SDLK_F = 102, // 0x00000066
          SDLK_G = 103, // 0x00000067
          SDLK_H = 104, // 0x00000068
          SDLK_I = 105, // 0x00000069
          SDLK_J = 106, // 0x0000006A
          SDLK_K = 107, // 0x0000006B
          SDLK_L = 108, // 0x0000006C
          SDLK_M = 109, // 0x0000006D
          SDLK_N = 110, // 0x0000006E
          SDLK_O = 111, // 0x0000006F
          SDLK_P = 112, // 0x00000070
          SDLK_Q = 113, // 0x00000071
          SDLK_R = 114, // 0x00000072
          SDLK_S = 115, // 0x00000073
          SDLK_T = 116, // 0x00000074
          SDLK_U = 117, // 0x00000075
          SDLK_V = 118, // 0x00000076
          SDLK_W = 119, // 0x00000077
          SDLK_X = 120, // 0x00000078
          SDLK_Y = 121, // 0x00000079
          SDLK_Z = 122, // 0x0000007A
          SDLK_DELETE = 127, // 0x0000007F
          SDLK_CAPSLOCK = 1073741881, // 0x40000039
          SDLK_F1 = 1073741882, // 0x4000003A
          SDLK_F2 = 1073741883, // 0x4000003B
          SDLK_F3 = 1073741884, // 0x4000003C
          SDLK_F4 = 1073741885, // 0x4000003D
          SDLK_F5 = 1073741886, // 0x4000003E
          SDLK_F6 = 1073741887, // 0x4000003F
          SDLK_F7 = 1073741888, // 0x40000040
          SDLK_F8 = 1073741889, // 0x40000041
          SDLK_F9 = 1073741890, // 0x40000042
          SDLK_F10 = 1073741891, // 0x40000043
          SDLK_F11 = 1073741892, // 0x40000044
          SDLK_F12 = 1073741893, // 0x40000045
          SDLK_PRINTSCREEN = 1073741894, // 0x40000046
          SDLK_SCROLLLOCK = 1073741895, // 0x40000047
          SDLK_PAUSE = 1073741896, // 0x40000048
          SDLK_INSERT = 1073741897, // 0x40000049
          SDLK_HOME = 1073741898, // 0x4000004A
          SDLK_PAGEUP = 1073741899, // 0x4000004B
          SDLK_END = 1073741901, // 0x4000004D
          SDLK_PAGEDOWN = 1073741902, // 0x4000004E
          SDLK_RIGHT = 1073741903, // 0x4000004F
          SDLK_LEFT = 1073741904, // 0x40000050
          SDLK_DOWN = 1073741905, // 0x40000051
          SDLK_UP = 1073741906, // 0x40000052
          SDLK_NUMLOCKCLEAR = 1073741907, // 0x40000053
          SDLK_KP_DIVIDE = 1073741908, // 0x40000054
          SDLK_KP_MULTIPLY = 1073741909, // 0x40000055
          SDLK_KP_MINUS = 1073741910, // 0x40000056
          SDLK_KP_PLUS = 1073741911, // 0x40000057
          SDLK_KP_ENTER = 1073741912, // 0x40000058
          SDLK_KP_1 = 1073741913, // 0x40000059
          SDLK_KP_2 = 1073741914, // 0x4000005A
          SDLK_KP_3 = 1073741915, // 0x4000005B
          SDLK_KP_4 = 1073741916, // 0x4000005C
          SDLK_KP_5 = 1073741917, // 0x4000005D
          SDLK_KP_6 = 1073741918, // 0x4000005E
          SDLK_KP_7 = 1073741919, // 0x4000005F
          SDLK_KP_8 = 1073741920, // 0x40000060
          SDLK_KP_9 = 1073741921, // 0x40000061
          SDLK_KP_0 = 1073741922, // 0x40000062
          SDLK_KP_PERIOD = 1073741923, // 0x40000063
          SDLK_APPLICATION = 1073741925, // 0x40000065
          SDLK_POWER = 1073741926, // 0x40000066
          SDLK_KP_EQUALS = 1073741927, // 0x40000067
          SDLK_F13 = 1073741928, // 0x40000068
          SDLK_F14 = 1073741929, // 0x40000069
          SDLK_F15 = 1073741930, // 0x4000006A
          SDLK_F16 = 1073741931, // 0x4000006B
          SDLK_F17 = 1073741932, // 0x4000006C
          SDLK_F18 = 1073741933, // 0x4000006D
          SDLK_F19 = 1073741934, // 0x4000006E
          SDLK_F20 = 1073741935, // 0x4000006F
          SDLK_F21 = 1073741936, // 0x40000070
          SDLK_F22 = 1073741937, // 0x40000071
          SDLK_F23 = 1073741938, // 0x40000072
          SDLK_F24 = 1073741939, // 0x40000073
          SDLK_EXECUTE = 1073741940, // 0x40000074
          SDLK_HELP = 1073741941, // 0x40000075
          SDLK_MENU = 1073741942, // 0x40000076
          SDLK_SELECT = 1073741943, // 0x40000077
          SDLK_STOP = 1073741944, // 0x40000078
          SDLK_AGAIN = 1073741945, // 0x40000079
          SDLK_UNDO = 1073741946, // 0x4000007A
          SDLK_CUT = 1073741947, // 0x4000007B
          SDLK_COPY = 1073741948, // 0x4000007C
          SDLK_PASTE = 1073741949, // 0x4000007D
          SDLK_FIND = 1073741950, // 0x4000007E
          SDLK_MUTE = 1073741951, // 0x4000007F
          SDLK_VOLUMEUP = 1073741952, // 0x40000080
          SDLK_VOLUMEDOWN = 1073741953, // 0x40000081
          SDLK_KP_COMMA = 1073741957, // 0x40000085
          SDLK_KP_EQUALSAS400 = 1073741958, // 0x40000086
          SDLK_ALTERASE = 1073741977, // 0x40000099
          SDLK_SYSREQ = 1073741978, // 0x4000009A
          SDLK_CANCEL = 1073741979, // 0x4000009B
          SDLK_CLEAR = 1073741980, // 0x4000009C
          SDLK_PRIOR = 1073741981, // 0x4000009D
          SDLK_RETURN2 = 1073741982, // 0x4000009E
          SDLK_SEPARATOR = 1073741983, // 0x4000009F
          SDLK_OUT = 1073741984, // 0x400000A0
          SDLK_OPER = 1073741985, // 0x400000A1
          SDLK_CLEARAGAIN = 1073741986, // 0x400000A2
          SDLK_CRSEL = 1073741987, // 0x400000A3
          SDLK_EXSEL = 1073741988, // 0x400000A4
          SDLK_KP_00 = 1073742000, // 0x400000B0
          SDLK_KP_000 = 1073742001, // 0x400000B1
          SDLK_THOUSANDSSEPARATOR = 1073742002, // 0x400000B2
          SDLK_DECIMALSEPARATOR = 1073742003, // 0x400000B3
          SDLK_CURRENCYUNIT = 1073742004, // 0x400000B4
          SDLK_CURRENCYSUBUNIT = 1073742005, // 0x400000B5
          SDLK_KP_LEFTPAREN = 1073742006, // 0x400000B6
          SDLK_KP_RIGHTPAREN = 1073742007, // 0x400000B7
          SDLK_KP_LEFTBRACE = 1073742008, // 0x400000B8
          SDLK_KP_RIGHTBRACE = 1073742009, // 0x400000B9
          SDLK_KP_TAB = 1073742010, // 0x400000BA
          SDLK_KP_BACKSPACE = 1073742011, // 0x400000BB
          SDLK_KP_A = 1073742012, // 0x400000BC
          SDLK_KP_B = 1073742013, // 0x400000BD
          SDLK_KP_C = 1073742014, // 0x400000BE
          SDLK_KP_D = 1073742015, // 0x400000BF
          SDLK_KP_E = 1073742016, // 0x400000C0
          SDLK_KP_F = 1073742017, // 0x400000C1
          SDLK_KP_XOR = 1073742018, // 0x400000C2
          SDLK_KP_POWER = 1073742019, // 0x400000C3
          SDLK_KP_PERCENT = 1073742020, // 0x400000C4
          SDLK_KP_LESS = 1073742021, // 0x400000C5
          SDLK_KP_GREATER = 1073742022, // 0x400000C6
          SDLK_KP_AMPERSAND = 1073742023, // 0x400000C7
          SDLK_KP_DBLAMPERSAND = 1073742024, // 0x400000C8
          SDLK_KP_VERTICALBAR = 1073742025, // 0x400000C9
          SDLK_KP_DBLVERTICALBAR = 1073742026, // 0x400000CA
          SDLK_KP_COLON = 1073742027, // 0x400000CB
          SDLK_KP_HASH = 1073742028, // 0x400000CC
          SDLK_KP_SPACE = 1073742029, // 0x400000CD
          SDLK_KP_AT = 1073742030, // 0x400000CE
          SDLK_KP_EXCLAM = 1073742031, // 0x400000CF
          SDLK_KP_MEMSTORE = 1073742032, // 0x400000D0
          SDLK_KP_MEMRECALL = 1073742033, // 0x400000D1
          SDLK_KP_MEMCLEAR = 1073742034, // 0x400000D2
          SDLK_KP_MEMADD = 1073742035, // 0x400000D3
          SDLK_KP_MEMSUBTRACT = 1073742036, // 0x400000D4
          SDLK_KP_MEMMULTIPLY = 1073742037, // 0x400000D5
          SDLK_KP_MEMDIVIDE = 1073742038, // 0x400000D6
          SDLK_KP_PLUSMINUS = 1073742039, // 0x400000D7
          SDLK_KP_CLEAR = 1073742040, // 0x400000D8
          SDLK_KP_CLEARENTRY = 1073742041, // 0x400000D9
          SDLK_KP_BINARY = 1073742042, // 0x400000DA
          SDLK_KP_OCTAL = 1073742043, // 0x400000DB
          SDLK_KP_DECIMAL = 1073742044, // 0x400000DC
          SDLK_KP_HEXADECIMAL = 1073742045, // 0x400000DD
          SDLK_LCTRL = 1073742048, // 0x400000E0
          SDLK_LSHIFT = 1073742049, // 0x400000E1
          SDLK_LALT = 1073742050, // 0x400000E2
          SDLK_LGUI = 1073742051, // 0x400000E3
          SDLK_RCTRL = 1073742052, // 0x400000E4
          SDLK_RSHIFT = 1073742053, // 0x400000E5
          SDLK_RALT = 1073742054, // 0x400000E6
          SDLK_RGUI = 1073742055, // 0x400000E7
          SDLK_MODE = 1073742081, // 0x40000101
          SDLK_AUDIONEXT = 1073742082, // 0x40000102
          SDLK_AUDIOPREV = 1073742083, // 0x40000103
          SDLK_AUDIOSTOP = 1073742084, // 0x40000104
          SDLK_AUDIOPLAY = 1073742085, // 0x40000105
          SDLK_AUDIOMUTE = 1073742086, // 0x40000106
          SDLK_MEDIASELECT = 1073742087, // 0x40000107
          SDLK_WWW = 1073742088, // 0x40000108
          SDLK_MAIL = 1073742089, // 0x40000109
          SDLK_CALCULATOR = 1073742090, // 0x4000010A
          SDLK_COMPUTER = 1073742091, // 0x4000010B
          SDLK_AC_SEARCH = 1073742092, // 0x4000010C
          SDLK_AC_HOME = 1073742093, // 0x4000010D
          SDLK_AC_BACK = 1073742094, // 0x4000010E
          SDLK_AC_FORWARD = 1073742095, // 0x4000010F
          SDLK_AC_STOP = 1073742096, // 0x40000110
          SDLK_AC_REFRESH = 1073742097, // 0x40000111
          SDLK_AC_BOOKMARKS = 1073742098, // 0x40000112
          SDLK_BRIGHTNESSDOWN = 1073742099, // 0x40000113
          SDLK_BRIGHTNESSUP = 1073742100, // 0x40000114
          SDLK_DISPLAYSWITCH = 1073742101, // 0x40000115
          SDLK_KBDILLUMTOGGLE = 1073742102, // 0x40000116
          SDLK_KBDILLUMDOWN = 1073742103, // 0x40000117
          SDLK_KBDILLUMUP = 1073742104, // 0x40000118
          SDLK_EJECT = 1073742105, // 0x40000119
          SDLK_SLEEP = 1073742106, // 0x4000011A
          SDLK_APP1 = 1073742107, // 0x4000011B
          SDLK_APP2 = 1073742108, // 0x4000011C
          SDLK_AUDIOREWIND = 1073742109, // 0x4000011D
          SDLK_AUDIOFASTFORWARD = 1073742110, // 0x4000011E
        }

        [Flags]
        public enum SDL_Keymod : ushort
        {
            SDL_KMOD_NONE = 0,
            SDL_KMOD_LSHIFT = 1,
            SDL_KMOD_RSHIFT = 2,
            SDL_KMOD_LCTRL = 64, // 0x0040
            SDL_KMOD_RCTRL = 128, // 0x0080
            SDL_KMOD_LALT = 256, // 0x0100
            SDL_KMOD_RALT = 512, // 0x0200
            SDL_KMOD_LGUI = 1024, // 0x0400
            SDL_KMOD_RGUI = 2048, // 0x0800
            SDL_KMOD_NUM = 4096, // 0x1000
            SDL_KMOD_CAPS = 8192, // 0x2000
            SDL_KMOD_MODE = 16384, // 0x4000
            SDL_KMOD_SCROLL = 32768, // 0x8000
            SDL_KMOD_CTRL = SDL_KMOD_RCTRL | SDL_KMOD_LCTRL, // 0x00C0
            SDL_KMOD_SHIFT = SDL_KMOD_RSHIFT | SDL_KMOD_LSHIFT, // 0x0003
            SDL_KMOD_ALT = SDL_KMOD_RALT | SDL_KMOD_LALT, // 0x0300
            SDL_KMOD_GUI = SDL_KMOD_RGUI | SDL_KMOD_LGUI // 0x0C00
        }

        public enum SDL_PACKEDLAYOUT_ENUM
        {
            SDL_PACKEDLAYOUT_1555
        }

        public enum SDL_PIXELORDER_ENUM
        {
            SDL_PACKEDORDER_ARGB = 3
        }

        public enum SDL_PIXELTYPE_ENUM
        {
            SDL_PIXELTYPE_PACKED16
        }

        public enum SDL_SYSWM_TYPE
        {
            SDL_SYSWM_WINDOWS
        }

        public const string SDL_HINT_MOUSE_FOCUS_CLICKTHROUGH = "SDL_MOUSE_FOCUS_CLICKTHROUGH";
        public const uint SDL_BUTTON_LEFT = 1;
        public const uint SDL_BUTTON_MIDDLE = 2;
        public const uint SDL_BUTTON_RIGHT = 3;
        public const uint SDL_BUTTON_X1 = 4;
        public const uint SDL_BUTTON_X2 = 5;

        public enum SDL_PixelFormat : uint
        {
            SDL_PIXELFORMAT_UNKNOWN = 0,
            SDL_PIXELFORMAT_ARGB1555 = 0x15331002,
            SDL_PIXELFORMAT_ARGB8888 = 0x16362004,
            SDL_PIXELFORMAT_ABGR8888 = 0x16762004
        }

        internal static byte[] UTF8_ToNative(string s)
        {
            if (s == null)
                return null;
            return Encoding.UTF8.GetBytes(s + "\0");
        }

        public static unsafe string UTF8_ToManaged(IntPtr s, bool freePtr = false)
        {
            if (s == IntPtr.Zero)
                return null;
            var numPtr = (byte*) (void*) s;
            while (*numPtr != 0)
                ++numPtr;
            var num = (int) (numPtr - (byte*) (void*) s);
            if (num == 0)
                return string.Empty;
            var chars1 = stackalloc char[num];
            var chars2 = Encoding.UTF8.GetChars((byte*) (void*) s, num, chars1, num);
            var str = new string(chars1, 0, chars2);
            if (!freePtr)
                return str;
            SDL_free(s);
            return str;
        }

        internal static void SDL_free(IntPtr memblock)
        {
        }

        private static IntPtr INTERNAL_SDL_GL_GetProcAddress(byte[] proc)
        {
            return IntPtr.Zero;
        }

        public static IntPtr SDL_GL_GetProcAddress(string proc)
        {
            return INTERNAL_SDL_GL_GetProcAddress(UTF8_ToNative(proc));
        }

        public static uint SDL_DEFINE_PIXELFORMAT(
            SDL_PIXELTYPE_ENUM type,
            SDL_PIXELORDER_ENUM order,
            SDL_PACKEDLAYOUT_ENUM layout,
            byte bits,
            byte bytes)
        {
            return (uint) (268435456 | ((byte) type << 24) | ((byte) order << 20) | ((byte) layout << 16) |
                           (bits << 8)) | bytes;
        }

        private const uint SDL_PREALLOC = 0x00000001;  // Surface uses preallocated memory

        public static IntPtr SDL_CreateSurfaceFrom(
            int width,
            int height,
            SDL_PixelFormat format,
            IntPtr pixels,
            int pitch)
        {
            // Parameter validation
            if (pixels == IntPtr.Zero)
            {
                return IntPtr.Zero;
            }

            if (width < 0)
            {
                return IntPtr.Zero;
            }

            if (height < 0)
            {
                return IntPtr.Zero;
            }

            // Create a new SDL_Surface structure
            SDL_Surface surface = new SDL_Surface
            {
                flags = (uint)SDL_PREALLOC, // Mark as using external pixel data
                pixels = pixels,
                w = width,
                h = height,
                pitch = pitch,
                format = format,
                locked = 0,
                refcount = 1
            };

            // Allocate memory for the surface structure.
            IntPtr surfacePtr = Marshal.AllocHGlobal(Marshal.SizeOf<SDL_Surface>());

            // Set default clip rectangle
            surface.clip_rect = new SDL_Rect
            {
                x = 0,
                y = 0,
                w = width,
                h = height
            };

            // Copy the surface structure to unmanaged memory
            Marshal.StructureToPtr(surface, surfacePtr, false);

            return surfacePtr;
        }

        public static void SDL_DestroySurface(IntPtr surface)
        {
            if (surface == IntPtr.Zero)
                return;

            // MobileUO: CreateSurfaceFrom wraps caller-owned pixels. Only free the surface.
            Marshal.FreeHGlobal(surface);
        }

        public static bool SDL_HasClipboardText()
        {
            return false;
        }

        private static IntPtr INTERNAL_SDL_GetClipboardText()
        {
            return IntPtr.Zero;
        }

        public static string SDL_GetClipboardText()
        {
            return UTF8_ToManaged(INTERNAL_SDL_GetClipboardText());
        }

        private static int INTERNAL_SDL_SetClipboardText(byte[] text)
        {
            return 1;
        }

        public static int SDL_SetClipboardText(string text)
        {
            return INTERNAL_SDL_SetClipboardText(UTF8_ToNative(text));
        }

        public static bool SDL_CaptureMouse(bool enabled)
        {
            return true;
        }

        public static IntPtr SDL_CreateColorCursor(IntPtr surface, int hot_x, int hot_y)
        {
            return IntPtr.Zero;
        }

        public static void SDL_SetCursor(IntPtr cursor)
        {
        }

        public static void SDL_FreeCursor(IntPtr cursor){}

        public static uint SDL_GetTicks()
        {
            return 0;
        }

        // MobileUO: Unity does not expose an SDL native window.
        public const string SDL_PROP_WINDOW_WIN32_HWND_POINTER = "SDL.window.win32.hwnd";

        public static uint SDL_GetWindowProperties(IntPtr window)
        {
            return 0;
        }

        public static IntPtr SDL_GetPointerProperty(uint properties, string name, IntPtr defaultValue)
        {
            return defaultValue;
        }

        public struct SDL_DisplayEvent
        {
            public SDL_EventType type;
            public uint timestamp;
            public uint display;
            private byte padding1;
            private byte padding2;
            private byte padding3;
            public int data1;
        }

        public struct SDL_WindowEvent
        {
            public SDL_EventType type;
            public uint timestamp;
            public uint windowID;
            public int data1;
            public int data2;
        }

        public struct SDL_KeyboardEvent
        {
            public SDL_EventType type;
            public uint timestamp;
            public uint windowID;
            public uint key;
            public SDL_Keymod mod;
            public bool repeat;
        }

        public struct SDL_TextEditingEvent
        {
            public SDL_EventType type;
            public uint timestamp;
            public uint windowID;
            public unsafe fixed byte text[32];
            public int start;
            public int length;
        }

        public struct SDL_TextInputEvent
        {
            public SDL_EventType type;
            public uint timestamp;
            public uint windowID;
            public unsafe fixed byte text[32];
        }

        public struct SDL_MouseMotionEvent
        {
            public SDL_EventType type;
            public uint timestamp;
            public uint windowID;
            public uint which;
            public byte state;
            private byte padding1;
            private byte padding2;
            private byte padding3;
            public int x;
            public int y;
            public int xrel;
            public int yrel;
        }

        public struct SDL_MouseButtonEvent
        {
            public SDL_EventType type;
            public uint timestamp;
            public uint windowID;
            public uint which;
            public byte button;
            public byte state;
            public byte clicks;
            private byte padding1;
            public int x;
            public int y;
        }

        public struct SDL_MouseWheelEvent
        {
            public SDL_EventType type;
            public uint timestamp;
            public uint windowID;
            public uint which;
            public float x;
            public float y;
            public uint direction;
        }

        public struct SDL_JoyAxisEvent
        {
            public SDL_EventType type;
            public uint timestamp;
            public int which;
            public byte axis;
            private byte padding1;
            private byte padding2;
            private byte padding3;
            public short axisValue;
            public ushort padding4;
        }

        public struct SDL_JoyBallEvent
        {
            public SDL_EventType type;
            public uint timestamp;
            public int which;
            public byte ball;
            private byte padding1;
            private byte padding2;
            private byte padding3;
            public short xrel;
            public short yrel;
        }

        public struct SDL_JoyHatEvent
        {
            public SDL_EventType type;
            public uint timestamp;
            public int which;
            public byte hat;
            public byte hatValue;
            private byte padding1;
            private byte padding2;
        }

        public struct SDL_JoyButtonEvent
        {
            public SDL_EventType type;
            public uint timestamp;
            public int which;
            public byte button;
            public byte state;
            private byte padding1;
            private byte padding2;
        }

        public struct SDL_JoyDeviceEvent
        {
            public SDL_EventType type;
            public uint timestamp;
            public int which;
        }

        public struct SDL_ControllerAxisEvent
        {
            public SDL_EventType type;
            public uint timestamp;
            public int which;
            public byte axis;
            private byte padding1;
            private byte padding2;
            private byte padding3;
            public short axisValue;
            private ushort padding4;
        }

        public struct SDL_ControllerButtonEvent
        {
            public SDL_EventType type;
            public uint timestamp;
            public int which;
            public byte button;
            public byte state;
            private byte padding1;
            private byte padding2;
        }

        public struct SDL_ControllerDeviceEvent
        {
            public SDL_EventType type;
            public uint timestamp;
            public int which;
        }

        public struct SDL_AudioDeviceEvent
        {
            public uint type;
            public uint timestamp;
            public uint which;
            public byte iscapture;
            private byte padding1;
            private byte padding2;
            private byte padding3;
        }

        public struct SDL_TouchFingerEvent
        {
            public uint type;
            public uint timestamp;
            public long touchId;
            public long fingerId;
            public float x;
            public float y;
            public float dx;
            public float dy;
            public float pressure;
        }

        public struct SDL_MultiGestureEvent
        {
            public uint type;
            public uint timestamp;
            public long touchId;
            public float dTheta;
            public float dDist;
            public float x;
            public float y;
            public ushort numFingers;
            public ushort padding;
        }

        public struct SDL_DollarGestureEvent
        {
            public uint type;
            public uint timestamp;
            public long touchId;
            public long gestureId;
            public uint numFingers;
            public float error;
            public float x;
            public float y;
        }

        public struct SDL_DropEvent
        {
            public SDL_EventType type;
            public uint timestamp;
            public IntPtr file;
            public uint windowID;
        }

        public struct SDL_SensorEvent
        {
            public SDL_EventType type;
            public uint timestamp;
            public int which;
            public unsafe fixed float data[6];
        }

        public struct SDL_QuitEvent
        {
            public SDL_EventType type;
            public uint timestamp;
        }

        public struct SDL_UserEvent
        {
            public uint type;
            public uint timestamp;
            public uint windowID;
            public int code;
            public IntPtr data1;
            public IntPtr data2;
        }

        public struct SDL_SysWMEvent
        {
            public SDL_EventType type;
            public uint timestamp;
            public IntPtr msg;
        }

        [StructLayout(LayoutKind.Explicit)]
        public struct SDL_Event
        {
            [FieldOffset(0)] public SDL_EventType type;
            [FieldOffset(0)] public SDL_DisplayEvent display;
            [FieldOffset(0)] public SDL_WindowEvent window;
            [FieldOffset(0)] public SDL_KeyboardEvent key;
            [FieldOffset(0)] public SDL_TextEditingEvent edit;
            [FieldOffset(0)] public SDL_TextInputEvent text;
            [FieldOffset(0)] public SDL_MouseMotionEvent motion;
            [FieldOffset(0)] public SDL_MouseButtonEvent button;
            [FieldOffset(0)] public SDL_MouseWheelEvent wheel;
            [FieldOffset(0)] public SDL_JoyAxisEvent jaxis;
            [FieldOffset(0)] public SDL_JoyBallEvent jball;
            [FieldOffset(0)] public SDL_JoyHatEvent jhat;
            [FieldOffset(0)] public SDL_JoyButtonEvent jbutton;
            [FieldOffset(0)] public SDL_JoyDeviceEvent jdevice;
            [FieldOffset(0)] public SDL_ControllerAxisEvent caxis;
            [FieldOffset(0)] public SDL_ControllerButtonEvent cbutton;
            [FieldOffset(0)] public SDL_ControllerDeviceEvent cdevice;
            [FieldOffset(0)] public SDL_AudioDeviceEvent adevice;
            [FieldOffset(0)] public SDL_SensorEvent sensor;
            [FieldOffset(0)] public SDL_QuitEvent quit;
            [FieldOffset(0)] public SDL_UserEvent user;
            [FieldOffset(0)] public SDL_SysWMEvent syswm;
            [FieldOffset(0)] public SDL_TouchFingerEvent tfinger;
            [FieldOffset(0)] public SDL_MultiGestureEvent mgesture;
            [FieldOffset(0)] public SDL_DollarGestureEvent dgesture;
            [FieldOffset(0)] public SDL_DropEvent drop;
        }
        
        [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        public unsafe delegate bool SDL_EventFilter(IntPtr userdata, SDL_Event* sdlevent);
        
        public static void SDL_AddEventWatch(SDL.SDL_EventFilter filter, IntPtr userdata)
        {}

        public static void SDL_SetEventFilter(SDL.SDL_EventFilter filter, IntPtr userdata)
        {}

        public static void SDL_ShowSimpleMessageBox(SDL_MessageBoxFlags sdlMessageboxError, string error, string msg, IntPtr windowHandle)
        {
        }

        public static void SDL_GetGlobalMouseState(out float i, out float i1)
        {
            i = 0;
            i1 = 0;
        }

        public static void SDL_GetWindowPosition(IntPtr windowHandle, out int i, out int i1)
        {
            i = 0;
            i1 = 0;
        }

        public static void SDL_GetMouseState(out float positionX, out float positionY)
        {
            positionX = 0;
            positionY = 0;
        }

        public static void SDL_GetWindowBordersSize(IntPtr windowHandle, out int i, out int i1, out int i2, out int i3)
        {
            i = 0;
            i1 = 0;
            i2 = 0;
            i3 = 0;
        }

        public static void SDL_SetWindowPosition(IntPtr windowHandle, int i, int i1)
        {
        }

        public enum SDL_WindowFlags
        {
            SDL_WINDOW_BORDERLESS = 0,
            SDL_WINDOW_MAXIMIZED = 1
        }

        public static SDL_WindowFlags SDL_GetWindowFlags(IntPtr windowHandle)
        {
            return SDL_WindowFlags.SDL_WINDOW_BORDERLESS;
        }

        public static void SDL_SetWindowBordered(IntPtr windowHandle, bool bordered)
        {
        }

        public static void SDL_SetWindowMinimumSize(IntPtr windowHandle, int width, int height)
        {
            
        }

        public static void SDL_GetCurrentDisplayMode(uint displayId, out SDL_DisplayMode sdlDisplayMode)
        {
            sdlDisplayMode = new SDL_DisplayMode();
        }

        public static uint SDL_GetDisplayForWindow(IntPtr windowHandle)
        {
            return 0;
        }

        public static int SDL_GetDisplayUsableBounds(uint displayId, out SDL_Rect rect)
        {
            rect = new SDL_Rect();
            rect.x = 0;
            rect.y = 0;

            return 0;
        }

        public struct SDL_DisplayMode
        {
            public int w;
            public int h;
        }
        
        public struct SDL_Surface
        {
            public uint flags;
            public SDL_PixelFormat format;
            public int w;
            public int h;
            public int pitch;
            public IntPtr pixels;
            public IntPtr userdata;
            public int locked;
            public IntPtr lock_data;
            public SDL.SDL_Rect clip_rect;
            public IntPtr map;
            public int refcount;
        }
        
        public struct SDL_Rect
        {
            public int x;
            public int y;
            public int w;
            public int h;
        }

        public static void SDL_MaximizeWindow(IntPtr windowHandle)
        {
        }

        public static void SDL_RestoreWindow(IntPtr windowHandle)
        {
        }

        //NOTE: Not implemented properly on purpose. Any usages so far are not relevant to MobileUO
        public static string SDL_GetPlatform()
        {
            return string.Empty;
        }

        public static SDL_PixelFormat SDL_GetPixelFormatForMasks(int bpp, uint rmask, uint gmask, uint bmask, uint amask)
        {
            if (bpp == 32 && rmask == 0x00FF0000 && gmask == 0x0000FF00 && bmask == 0x000000FF && amask == 0xFF000000)
            {
                return SDL_PixelFormat.SDL_PIXELFORMAT_ARGB8888;
            }

            return SDL_PixelFormat.SDL_PIXELFORMAT_UNKNOWN;
        }

        // MobileUO: allocating and converting SDL surfaces remains unsupported by the Unity shim.
        public static IntPtr SDL_CreateSurface(int width, int height, SDL_PixelFormat format)
        {
            throw new NotImplementedException();
        }

        public static IntPtr SDL_ConvertSurface(IntPtr surface, SDL_PixelFormat format)
        {
            throw new NotImplementedException();
        }
    }
}