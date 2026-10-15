using System.Diagnostics;

namespace ComboboxCheck.Samples;

public partial class Scrolling : ContentPage
{
    private bool _isLoaded;
    private Stopwatch? _stopwatch;

    public Scrolling()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        if (!_isLoaded)
        {
            _isLoaded = true;
            await LoadItemsAsync(100_000);
        }
    }

    private async Task LoadItemsAsync(int count)
    {
        StatusLabel.Text = $"Preparing {count:N0} items...";
        var items = await Task.Run(() =>
            Enumerable.Range(1, count).Select(i => $"Item {i:D6}").ToList());

        PerfCombo.ItemsSource = items;
        StartButton.IsEnabled = true;
        StatusLabel.Text = $"Ready: {count:N0} items. Data preparation is excluded from the scroll interval.";
    }

    private void StartButton_Clicked(object? sender, EventArgs e)
    {
        //PerfCombo.Unfocus();
        PerfCombo.IsDropDownOpen = true;
        _stopwatch = Stopwatch.StartNew();
        StopButton.IsEnabled = true;
        StartButton.IsEnabled = false;
        StatusLabel.Text = "Timer running. Scroll the open dropdown, then tap Stop.";
        PerfCombo.Focus();
    }

    private void StopButton_Clicked(object? sender, EventArgs e)
    {
        if (_stopwatch is not { IsRunning: true })
        {
            return;
        }

        _stopwatch.Stop();
        StatusLabel.Text =
            $"Manual scrolling interval: {_stopwatch.Elapsed.TotalMilliseconds:F2} ms for 100,000 items. This includes user interaction and is not a frame-rate measurement.";
        StopButton.IsEnabled = false;
        StartButton.IsEnabled = true;
    }
}
