namespace PoEKompanion;

using System;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

public sealed class AlertSound
{
    private readonly object sync = new();
    private CancellationTokenSource? playback;

    public static ProcessStartInfo CreateStartInfo(string path, int volume)
    {
        var pipeWire = File.Exists("/usr/bin/pw-play");
        var start = new ProcessStartInfo(pipeWire ? "/usr/bin/pw-play" : "paplay")
        {
            UseShellExecute = false,
        };

        var level = Math.Clamp(volume, 0, 100) / 100.0;
        start.ArgumentList.Add("--volume=" + (pipeWire
            ? level.ToString(CultureInfo.InvariantCulture)
            : Math.Round(level * 65536).ToString(CultureInfo.InvariantCulture)));
        start.ArgumentList.Add(Path.GetFullPath(path));
        return start;
    }

    public bool Stop()
    {
        lock (this.sync)
        {
            if (this.playback is not { IsCancellationRequested: false }) return false;
            this.playback.Cancel();
            return true;
        }
    }

    public Task PlayAsync(string path, int volume, bool repeat = false)
    {
        if (volume <= 0) return Task.CompletedTask;
        if (File.Exists(path)) return this.PlayAsync(CreateStartInfo(path, volume), repeat);

        NotificationManager.SendError("Cannot play the town alert", "Select an alert sound file.");
        return Task.CompletedTask;
    }

    public async Task PlayAsync(ProcessStartInfo start, bool repeat)
    {
        using var source = new CancellationTokenSource();
        lock (this.sync)
        {
            if (this.playback is not null) return;
            this.playback = source;
        }

        try
        {
            await PlayOnceAsync(start, source.Token);
            while (repeat)
            {
                await Task.Delay(1000, source.Token);
                await PlayOnceAsync(start, source.Token);
            }
        }
        catch (OperationCanceledException) when (source.IsCancellationRequested)
        {
            // The stop shortcut also cancels the pause between sounds.
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Cannot play the town alert. {ex.Message}");
            NotificationManager.SendError("Cannot play the town alert", "Check the sound file and install pw-play or paplay.");
        }
        finally
        {
            lock (this.sync) this.playback = null;
        }
    }

    private static async Task PlayOnceAsync(ProcessStartInfo start, CancellationToken token)
    {
        token.ThrowIfCancellationRequested();
        using var player = Process.Start(start) ?? throw new InvalidOperationException("Cannot start the audio player.");
        using var stop = token.Register(() =>
        {
            try { player.Kill(); }
            catch (InvalidOperationException) { /* The sound already ended. */ }
        });
        await player.WaitForExitAsync();
        token.ThrowIfCancellationRequested();
        if (player.ExitCode != 0) throw new InvalidOperationException("The audio player failed.");
    }
}
