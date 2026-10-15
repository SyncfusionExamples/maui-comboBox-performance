using System.Diagnostics;

namespace ComboboxCheck.Samples;

public partial class InitialLoad : ContentPage
{
    private readonly Stopwatch? _navStopwatch;
    private bool _initialized;

    public InitialLoad() : this(null)
    {
    }

    public InitialLoad(Stopwatch? navStopwatch)
    {
        InitializeComponent();
        _navStopwatch = navStopwatch;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        // Load an initial dataset (10K) the first time the page appears
        if (!_initialized)
        {
            _initialized = true;
            await LoadItemsAsync(50_000);
        }
    }

    private async Task LoadItemsAsync(int count)
    {
        StatusLabel.Text = $"Generating {count:N0} items...";
        var sw = Stopwatch.StartNew();

        // Generate on a background thread
        var items = await Task.Run(() =>
            Enumerable.Range(1, count).Select(i => $"Item {i:D6}").ToList()
        );

        // Bind to ComboBox on UI thread (resumes here on UI thread)
        PerfCombo.ItemsSource = items;

        sw.Stop();
        StatusLabel.Text = $"Loaded {count:N0} items in {sw.ElapsedMilliseconds} ms";
        StatusLabel.HorizontalOptions = LayoutOptions.Center;
        StatusLabel.FontAttributes = FontAttributes.Bold;
        StatusLabel.FontSize = 20;
        Debug.WriteLine($"[Perf] Loaded {count:N0} items into ComboBox in {sw.ElapsedMilliseconds} ms");
    }

   
    private async void Load10K_Clicked(object sender, EventArgs e) => await LoadItemsAsync(10_000);
    private async void Load100K_Clicked(object sender, EventArgs e) => await LoadItemsAsync(50_000);
}