using NAudio.Wave;

namespace TrainScene;

/// Plays the sounds. Missing files or no audio device never stop the app.
public sealed class AudioManager : IDisposable
{
    private readonly (WaveOutEvent Out, AudioFileReader File)? _whistle = Load("whistle.wav", false);
    private readonly (WaveOutEvent Out, AudioFileReader File)? _train = Load("train.wav", true);
    private bool _closing;

    private static (WaveOutEvent, AudioFileReader)? Load(string name, bool loop)
    {
        try
        {
            var file = new AudioFileReader(Path.Combine(AppContext.BaseDirectory, "Sounds", name));
            var output = new WaveOutEvent();
            output.Init(file);
            if (loop)
                output.PlaybackStopped += (_, e) =>
                {
                    // restart only when the file ended by itself
                    if (e.Exception == null && file.Position >= file.Length)
                    {
                        file.Position = 0;
                        output.Play();
                    }
                };
            return (output, file);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Sound '{name}' unavailable: {ex.Message}");
            return null;
        }
    }

    public void Whistle()
    {
        if (_whistle is not { } w) return;
        w.Out.Stop();
        w.File.Position = 0;
        w.Out.Play();
    }

    public void SetTrainMoving(bool moving)
    {
        if (_closing || _train is not { } t) return;
        if (moving && t.Out.PlaybackState != PlaybackState.Playing) t.Out.Play();
        else if (!moving && t.Out.PlaybackState == PlaybackState.Playing) t.Out.Pause();
    }

    public void Dispose()
    {
        _closing = true;
        foreach (var s in new[] { _whistle, _train })
        {
            s?.Out.Dispose();
            s?.File.Dispose();
        }
    }
}
