namespace PoEKompanion;

using System;
using System.Text.Json.Nodes;
using SharpHook.Data;

internal static class LegacyHotkeys
{
    public static void Upgrade(JsonNode settings)
    {
        // HideoutHotkey was saved as F5 even after the picker moved to the chat commands.
        var hideout = Number(settings["HideoutHotkey"]);
        if (hideout == (int)KeyCode.VcF5) return;
        if (hideout != (int)OldKey.VcF5 && Number(settings["OpenSettingsHotkey"]) != (int)OldKey.VcF10 &&
            Number(settings["LogoutHotkey"]) != (int)OldKey.VcBackQuote && Number(settings["ExitHotkey"]) != (int)OldKey.VcSpace) return;

        UpgradeKey(settings["LogoutHotkey"]);
        UpgradeKey(settings["OpenSettingsHotkey"]);
        UpgradeKey(settings["ExitHotkey"]);
        UpgradeKey(settings["HideoutHotkey"]);
        UpgradeKey(settings["TownAlert"]?["StopHotkey"]);
        UpgradeKey(settings["AutoWeaponSwap"]?["Key"]);
        UpgradeKey(settings["AutoWeaponSwap"]?["ToggleHotkey"]);
        if (settings["ChatCommandHotkeys"] is JsonArray commands)
        {
            foreach (var command in commands) UpgradeKey(command?["Hotkey"]);
        }
    }

    private static int? Number(JsonNode? combo) =>
        combo?["key"] is JsonValue value && value.TryGetValue<int>(out var number) ? number : null;

    private static void UpgradeKey(JsonNode? combo)
    {
        if (combo is not null && Number(combo) is int code && Enum.IsDefined((OldKey)code))
            combo["key"] = ((OldKey)code).ToString();
    }

    // SharpHook 7 stored these numbers. SharpHook 8 kept the names but reassigned the numbers.
    private enum OldKey
    {
        VcBackspace = 8, VcTab, VcEnter,
        VcNumPadClear = 12,
        VcPause = 19, VcCapsLock, VcKana,
        VcEscape = 27, VcConvert, VcNonConvert, VcAccept,
        VcSpace = 32,
        VcPageUp = 33, VcPageDown, VcEnd, VcHome,
        VcLeft = 37, VcUp, VcRight, VcDown,
        VcComma = 44, VcMinus, VcPeriod, VcSlash,
        Vc0 = 48, Vc1, Vc2, Vc3, Vc4, Vc5, Vc6, Vc7, Vc8, Vc9,
        VcSemicolon = 59,
        VcEquals = 61,
        VcA = 65, VcB, VcC, VcD, VcE, VcF, VcG, VcH, VcI, VcJ, VcK, VcL, VcM, VcN, VcO, VcP, VcQ,
        VcR = 82, VcS, VcT, VcU, VcV, VcW, VcX, VcY, VcZ, VcOpenBracket, VcCloseBracket,
        VcBackslash = 93,
        VcNumPad0 = 96,
        VcNumPad1 = 97, VcNumPad2, VcNumPad3, VcNumPad4, VcNumPad5, VcNumPad6, VcNumPad7,
        VcNumPad8 = 104, VcNumPad9,
        VcNumPadMultiply = 106, VcNumPadAdd, VcNumPadSeparator, VcNumPadSubtract,
        VcNumPadDecimal = 110, VcNumPadDivide,
        VcF1 = 112, VcF2, VcF3, VcF4, VcF5, VcF6, VcF7, VcF8, VcF9, VcF10, VcF11, VcF12,
        VcNumPadEquals = 124, VcNumPadEnter,
        VcDelete = 127,
        VcNumLock = 144, VcScrollLock,
        VcPrintScreen = 154, VcInsert,
        VcHelp = 159,
        VcBackQuote = 192,
        VcCancel = 211,
        VcQuote = 222,
        VcHanja = 230, VcFinal, VcJunja,
        VcAlphanumeric = 240, VcKatakana, VcHiragana,
        VcProcess = 261, VcKatakanaHiragana, VcModeChange, VcImeOff, VcImeOn,
        VcUnderscore = 523, VcYen, VcContextMenu, VcFunction, VcChangeInputSource, VcJpComma,
        VcMisc = 3585,
        VcLeftShift = 40976, VcLeftControl, VcLeftAlt,
        VcLeftMeta = 41117,
        VcRightShift = 45072, VcRightControl, VcRightAlt,
        VcRightMeta = 45213,
        VcMediaPrevious = 57360,
        VcMediaNext = 57369,
        VcVolumeMute = 57376, VcAppCalculator, VcMediaPlay,
        VcMediaStop = 57380, VcAppBrowser,
        VcApp1 = 57382, VcApp2, VcApp3, VcApp4,
        VcMediaEject = 57388,
        VcVolumeUp = 57390,
        VcVolumeDown = 57392,
        VcBrowserHome = 57394,
        VcPower = 57438, VcSleep,
        VcBrowserSearch = 57445, VcBrowserFavorites, VcBrowserRefresh, VcBrowserStop,
        VcBrowserForward = 57449, VcBrowserBack,
        VcAppMail = 57452, VcMediaSelect,
        VcF13 = 61440, VcF14, VcF15, VcF16, VcF17, VcF18, VcF19, VcF20, VcF21, VcF22, VcF23,
        VcF24 = 61451,
    }
}
