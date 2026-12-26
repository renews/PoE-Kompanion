namespace PoEKompanion;

using System;
using System.Globalization;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;

public sealed partial class TownAlert(string logPath, DateTime gameStarted)
{
    private long offset;
    private DateTime? enteredTown;

    public string LogPath => logPath;
    public AlertSound Sound { get; } = new();

    private void EndVisit()
    {
        this.enteredTown = null;
        this.Sound.Stop();
    }

    public bool Check(DateTime now, int delaySeconds)
    {
        using var file = File.Open(logPath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
        var length = file.Length;
        if (length < this.offset)
        {
            this.offset = 0;
            this.EndVisit();
        }

        if (length > this.offset)
        {
            // shortcut: Read the last 256 KiB on startup. Scan further back if long visits are missed.
            var start = Math.Max(this.offset, length - 256 * 1024);
            file.Position = start;
            var bytes = new byte[length - start];
            file.ReadExactly(bytes);
            var count = Array.LastIndexOf(bytes, (byte)'\n') + 1;
            using var lines = new StringReader(Encoding.UTF8.GetString(bytes, 0, count));
            while (lines.ReadLine() is { } line)
            {
                this.ReadEvent(line, now);
            }

            this.offset = start + count;
            if (this.offset < length) return false;
        }

        if (this.enteredTown is null || now - this.enteredTown.Value < TimeSpan.FromSeconds(delaySeconds))
            return false;

        this.enteredTown = null;
        return true;
    }

    private void ReadEvent(string line, DateTime now)
    {
        var match = AreaEvent().Match(line);
        if (!match.Success) return;

        this.EndVisit();
        var area = match.Groups["area"].Value;
        if (!area.EndsWith("_town", StringComparison.OrdinalIgnoreCase) ||
            !(area.StartsWith('G') || area.StartsWith('P'))) return;

        if (DateTime.TryParseExact(line.AsSpan(0, 19), "yyyy/MM/dd HH:mm:ss", CultureInfo.InvariantCulture,
                DateTimeStyles.None, out var entry) && gameStarted - entry < TimeSpan.FromSeconds(1))
        {
            // The log has one-second precision. Start live timers when the entry arrives.
            this.enteredTown = this.offset == 0 && entry < now ? entry : now;
        }
    }

    [GeneratedRegex(
        @"^\d{4}/\d{2}/\d{2} \d{2}:\d{2}:\d{2} \d+ [\da-fA-F]+ " +
        """(?:\[DEBUG Client \d+\] Generating level \d+ area "(?<area>[^"]+)" with seed \d+""" +
        @"|\[INFO Client \d+\] (?:Abnormal disconnect|Async connecting to |Connecting to instance server|Disconnected))")]
    private static partial Regex AreaEvent();
}
