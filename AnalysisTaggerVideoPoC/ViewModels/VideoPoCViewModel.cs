// ViewModels/VideoPoCViewModel.cs
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;

namespace AnalysisTaggerVideoPoC.ViewModels;

public partial class VideoPoCViewModel : ObservableObject
{
    private readonly LibVLCSharp.Shared.LibVLC _libVLC;
    private LibVLCSharp.Shared.MediaPlayer _mediaPlayer;

    public VideoPoCViewModel(LibVLCSharp.Shared.LibVLC libVLC)
    {
        _libVLC = libVLC;
        System.Diagnostics.Debug.WriteLine("VideoPoCViewModel created!");
    }

    // The MediaPlayer instance the VideoView surface binds to
    public LibVLCSharp.Shared.MediaPlayer? MediaPlayer
    {
        get => _mediaPlayer;
        private set => SetProperty(ref _mediaPlayer, value);
    }

    [ObservableProperty]
    private string _currentTimecode = "00:00:00.00";

    [ObservableProperty]
    private bool _isPlaying = false;

    [ObservableProperty]
    private float _playbackRate = 1.0f;

    // Simple in-memory tag list — no database in the PoC
    public ObservableCollection<string> Tags { get; } = new();

    [RelayCommand]
    private async Task LoadVideoAsync()
    {
        System.Diagnostics.Debug.WriteLine("LoadVideoAsync called!");
        // Opens a file picker — validates that MAUI file APIs work too
        var result = await FilePicker.PickAsync(new PickOptions
        {
            PickerTitle = "Select a video file",
            FileTypes = new FilePickerFileType(new Dictionary<DevicePlatform, IEnumerable<string>>
            {
                { DevicePlatform.WinUI, new[] { ".mp4", ".mkv", ".avi", ".mov" } },
                { DevicePlatform.macOS, new[] { "mp4", "mkv", "avi", "mov" } },
            })
        });

        if (result is null) return;

        // Dispose previous player if one exists
        _mediaPlayer?.Dispose();

        var player = new LibVLCSharp.Shared.MediaPlayer(_libVLC);
        var media = new LibVLCSharp.Shared.Media(_libVLC, result.FullPath, LibVLCSharp.Shared.FromType.FromPath);
        player.Media = media;

        // Subscribe to position changes — this fires ~10x per second during playback
        player.TimeChanged += (_, e) =>
        {
            // Must marshal back to UI thread
            MainThread.BeginInvokeOnMainThread(() =>
            {
                var ts = TimeSpan.FromMilliseconds(e.Time);
                CurrentTimecode = ts.ToString(@"hh\:mm\:ss\.ff");
            });
        };

        player.Playing += (_, _) =>
            MainThread.BeginInvokeOnMainThread(() => IsPlaying = true);

        player.Paused += (_, _) =>
            MainThread.BeginInvokeOnMainThread(() => IsPlaying = false);

        player.Stopped += (_, _) =>
            MainThread.BeginInvokeOnMainThread(() =>
            {
                IsPlaying = false;
                CurrentTimecode = "00:00:00.00";
            });

        MediaPlayer = player;
    }

    [RelayCommand]
    private void PlayPause()
    {
        if (_mediaPlayer is null) return;

        if (_mediaPlayer.IsPlaying)
            _mediaPlayer.Pause();
        else
            _mediaPlayer.Play();
    }

    [RelayCommand]
    private void Stop()
    {
        _mediaPlayer?.Stop();
    }

    [RelayCommand]
    private void StepForward()
    {
        if (_mediaPlayer is null) return;
        _mediaPlayer.Time += 40; // ~1 frame at 25fps (milliseconds)
    }

    [RelayCommand]
    private void StepBackward()
    {
        if (_mediaPlayer is null) return;
        _mediaPlayer.Time = Math.Max(0, _mediaPlayer.Time - 40);
    }

    [RelayCommand]
    private void SetRate(string rateString)
    {
        if (_mediaPlayer is null) return;
        if (float.TryParse(rateString, out var rate))
        {
            _mediaPlayer.SetRate(rate);
            PlaybackRate = rate;
        }
    }

    // The core tagging action — stamps current timecode with a label
    [RelayCommand]
    private void TagEvent(string label)
    {
        if (_mediaPlayer is null) return;

        var ts = TimeSpan.FromMilliseconds(_mediaPlayer.Time);
        var entry = $"[{ts:hh\\:mm\\:ss\\.ff}]  {label}";
        Tags.Add(entry);
    }

    public void Dispose()
    {
        _mediaPlayer?.Dispose();
    }
}