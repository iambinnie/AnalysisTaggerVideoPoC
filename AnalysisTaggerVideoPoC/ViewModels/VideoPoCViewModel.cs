// ViewModels/VideoPoCViewModel.cs
using CommunityToolkit.Maui.Core;
using CommunityToolkit.Maui.Core.Primitives;
using CommunityToolkit.Maui.Views;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;

namespace AnalysisTaggerVideoPoC.ViewModels;

public partial class VideoPoCViewModel : ObservableObject
{
    // Reference to the MediaElement control — set from code-behind
    private MediaElement? _mediaElement;

    [ObservableProperty]
    private string _currentTimecode = "00:00:00.00";

    [ObservableProperty]
    private bool _isPlaying = false;

    [ObservableProperty]
    private MediaSource? _videoSource;

    // Simple in-memory tag list
    public ObservableCollection<string> Tags { get; } = new();

    // Called from code-behind after InitializeComponent
    public void SetMediaElement(MediaElement mediaElement)
    {
        _mediaElement = mediaElement;

        _mediaElement.PositionChanged += (_, e) =>
        {
            MainThread.BeginInvokeOnMainThread(() =>
            {
                CurrentTimecode = e.Position.ToString(@"hh\:mm\:ss\.ff");
            });
        };

        _mediaElement.StateChanged += (_, e) =>
        {
            MainThread.BeginInvokeOnMainThread(() =>
            {
                IsPlaying = e.NewState == MediaElementState.Playing;
            });
        };
    }

    [RelayCommand]
    private async Task LoadVideoAsync()
    {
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

        VideoSource = MediaSource.FromFile(result.FullPath);
    }

    [RelayCommand]
    private void PlayPause()
    {
        if (_mediaElement is null) return;

        if (_mediaElement.CurrentState == MediaElementState.Playing)
            _mediaElement.Pause();
        else
            _mediaElement.Play();
    }

    [RelayCommand]
    private void Stop()
    {
        _mediaElement?.Stop();
        CurrentTimecode = "00:00:00.00";
    }

    [RelayCommand]
    private void StepForward()
    {
        if (_mediaElement is null) return;
        _mediaElement.SeekTo(_mediaElement.Position + TimeSpan.FromMilliseconds(40));
    }

    [RelayCommand]
    private void StepBackward()
    {
        if (_mediaElement is null) return;
        var newPos = _mediaElement.Position - TimeSpan.FromMilliseconds(40);
        _mediaElement.SeekTo(newPos < TimeSpan.Zero ? TimeSpan.Zero : newPos);
    }

    [RelayCommand]
    private void SetRate(string rateString)
    {
        if (_mediaElement is null) return;
        if (double.TryParse(rateString, out var rate))
            _mediaElement.Speed = rate;
    }

    [RelayCommand]
    private void TagEvent(string label)
    {
        if (_mediaElement is null) return;
        var entry = $"[{_mediaElement.Position:hh\\:mm\\:ss\\.ff}]  {label}";
        Tags.Add(entry);
    }
}