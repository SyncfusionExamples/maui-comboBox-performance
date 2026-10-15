# maui-comboBox-performance

This demo showcases performance testing examples for the .NET MAUI ComboBox (`SfComboBox`). The sample helps developers measure and evaluate ComboBox performance during two common scenarios:

- Initial data loading performance.
- Drop-down opening performance.

The sample provides a simple navigation page that allows users to test both scenarios independently. Large datasets are generated and bound to the ComboBox to observe how the control behaves when handling thousands of items.

## Overview

Performance is an important factor when working with large data collections. Applications that display thousands of records should remain responsive during data loading and user interactions such as opening the drop-down list.

This sample measures:

- Time required to generate and bind items to the ComboBox.
- Time required to open the ComboBox drop-down after interaction.
- Responsiveness when working with large datasets.
- Performance behavior with 10,000 to 50,000 items.

## Main Menu

The main page provides two options:

- **Initial Load** - Measures the time required to populate the ComboBox with a large number of items.
- **DropDown** - Measures the time required to open the ComboBox drop-down.

### XAML

```xml
<VerticalStackLayout Spacing="10">
    <Button Clicked="Button_Clicked"
            Text="Initial Load"
            WidthRequest="200"/>

    <Button Clicked="Button_Clicked_1"
            Text="DropDown"
            WidthRequest="200"/>
</VerticalStackLayout>
```

## Initial Load Performance Test

The Initial Load sample measures how long it takes to generate and bind data to the ComboBox.

### Features

- Generates large collections dynamically.
- Loads data on a background thread.
- Measures binding time using `Stopwatch`.
- Supports performance testing with different dataset sizes.
- Displays the loading time directly in the UI.

### Supported Data Sizes

- 10,000 items
- 50,000 items

### How It Works

When a load button is clicked:

1. A large collection of items is generated in the background.
2. The collection is assigned to the ComboBox `ItemsSource`.
3. A `Stopwatch` calculates the total loading time.
4. The result is displayed to the user.

```csharp
var sw = Stopwatch.StartNew();

var items = await Task.Run(() =>
    Enumerable.Range(1, count)
              .Select(i => $"Item {i:D6}")
              .ToList());

PerfCombo.ItemsSource = items;

sw.Stop();
```

### Performance Metrics

The sample displays:

```text
Loaded 50,000 items in XXX ms
```

This helps evaluate the efficiency of the loading operation when working with large collections.

## Drop-Down Opening Performance Test

The DropDown sample measures the time taken for the ComboBox drop-down to become visible after the opening process starts.

### Features

- Loads 10,000 records.
- Measures drop-down opening response.
- Uses the ComboBox opening and opened events.
- Displays the elapsed time in milliseconds.
- Helps identify UI responsiveness issues.

### Event Sequence

The measurement begins when the `DropdownOpening` event is triggered.

```csharp
private void PerfCombo_DropdownOpening(
    object sender,
    CancelEventArgs e)
{
    _stopwatch = Stopwatch.StartNew();
}
```

The measurement ends when the `DropdownOpened` event occurs.

```csharp
private void PerfCombo_DropdownOpened(
    object sender,
    EventArgs e)
{
    _stopwatch.Stop();
}
```

### Performance Result

The sample displays the measured response time:

```text
Drop-down response: XX.XX ms
```

This allows developers to understand how quickly the ComboBox responds when users attempt to open the drop-down list.

## Sample Configuration

The ComboBox is configured as follows:

```xml
<SfInput:SfComboBox
    x:Name="PerfCombo"
    WidthRequest="300"
    MaxDropDownHeight="200"
    IsFilteringEnabled="True"
    ShowSuggestionsOnFocus="True" />
```

### Configuration Details

| Property | Description |
|----------|-------------|
| MaxDropDownHeight | Limits the drop-down height. |
| IsFilteringEnabled | Enables built-in filtering. |
| ShowSuggestionsOnFocus | Shows suggestions when the control receives focus. |
| WidthRequest | Defines the ComboBox width. |

## What This Sample Measures

### Initial Load Test

Measures:

- Item generation time.
- Data binding time.
- Total loading duration.
- Memory handling efficiency.

### Drop-Down Test

Measures:

- Drop-down opening response time.
- Popup rendering speed.
- Interaction responsiveness.
- User experience during large data operations.

## Expected Output

### Initial Load

After loading completes:

```text
Loaded 10,000 items in XX ms
```

or

```text
Loaded 50,000 items in XX ms
```

### Drop-Down Open

When the drop-down is opened:

```text
Drop-down response: XX.XX ms
```

## Benefits

- Helps evaluate ComboBox scalability.
- Measures data loading performance.
- Measures drop-down rendering performance.
- Verifies responsiveness with large datasets.
- Assists in identifying performance bottlenecks.
- Useful for benchmarking ComboBox behavior across devices.
- Provides real-world performance testing scenarios.

## Use Cases

This sample is useful for applications that work with large amounts of data, including:

- Enterprise management systems.
- HR and employee portals.
- Data analytics dashboards.
- Reporting applications.
- Inventory management systems.
- CRM solutions.
- Financial applications.
- Product catalog applications.

## Conclusion

The .NET MAUI ComboBox Performance sample demonstrates how to measure both initial loading performance and drop-down opening performance using the `SfComboBox` control. By testing with datasets containing thousands of records, developers can better understand the control's responsiveness and optimize their applications for large-scale data scenarios.