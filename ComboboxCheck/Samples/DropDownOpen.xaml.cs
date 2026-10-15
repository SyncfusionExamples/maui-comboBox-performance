using System.Diagnostics;

namespace ComboboxCheck.Samples;

public partial class DropDownOpen : ContentPage
{
    private bool _isLoaded;
    private bool _isMeasuring;
    private Stopwatch? _stopwatch;

    public DropDownOpen()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        if (!_isLoaded)
        {
            _isLoaded = true;
            await LoadItemsAsync(10_000);
        }
    }

    private async Task LoadItemsAsync(int count)
    {
        StatusLabel.Text = $"Preparing {count:N0} items...";
        var items = await Task.Run(() =>
            Enumerable.Range(1, count).Select(i => $"Item {i:D6}").ToList());

        PerfCombo.ItemsSource = items;
        StatusLabel.Text = $"Ready: {count:N0} items. Tap the ComboBox to measure.";
    }

    private void PerfCombo_DropdownOpened(object sender, EventArgs e)
    {
        if (_stopwatch == null)
            return;

        _stopwatch.Stop();
        StatusLabel.Text = $"Drop-down response: {_stopwatch.Elapsed.TotalMilliseconds:F2} ms";
        StatusLabel.FontAttributes = FontAttributes.Bold;
        StatusLabel.FontSize = 20;
        StatusLabel.HorizontalOptions = LayoutOptions.Center;
        _isMeasuring = false;
    }

    private void PerfCombo_DropdownOpening(object sender, System.ComponentModel.CancelEventArgs e)
    {
        if (PerfCombo.ItemsSource is null || _isMeasuring)
        {
            return;
        }

        _isMeasuring = true;
        _stopwatch = Stopwatch.StartNew();
    }
}
