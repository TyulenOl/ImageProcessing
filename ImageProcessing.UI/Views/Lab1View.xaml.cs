using System;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using Core.Models;
using ScottPlot.WPF;
using SIOVI.Models;
using SIOVI.Services;

namespace SIOVI.Views;

public partial class Lab1View : UserControl
{
    private ImageData? originalImage;
    private bool isBusy;

    public Lab1View()
    {
        InitializeComponent();
        ResetHistogram(OriginalHistogram);
        AlgorithmSelector.SetAlgorithms(Lab1Algorithms.CreateAll());
    }

    private async void ImageSelector_FileSelected(object? sender, string path)
    {
        if (isBusy)
        {
            return;
        }

        SetBusy(true);
        ErrorText.Text = string.Empty;

        try
        {
            var loaded = await Task.Run(() =>
            {
                var image = ImageFileService.LoadGrayscale(path);
                return (Image: image, Bitmap: ImageFileService.CreateBitmap(image),
                    Histogram: ImageHistogram.FromImageData(image));
            });

            originalImage = loaded.Image;
            OriginalImage.Source = loaded.Bitmap;
            DrawHistogram(OriginalHistogram, loaded.Histogram);
            ImageSelector.FileName = path;
            ImageSelector.SetImageSize(originalImage.Width, originalImage.Height);
            ClearResult();
        }
        catch (Exception ex)
        {
            ErrorText.Text = $"Не удалось открыть изображение: {ex.Message}";
        }
        finally
        {
            SetBusy(false);
        }
    }

    private void AlgorithmSelector_SettingsChanged(object? sender, EventArgs e)
    {
        UpdateApplyButton();
        ClearResult();
        ErrorText.Text = string.Empty;
    }

    private async void Apply_Click(object sender, RoutedEventArgs e)
    {
        var option = AlgorithmSelector.SelectedOption;
        if (isBusy || originalImage == null || option == null)
        {
            return;
        }

        ErrorText.Text = string.Empty;
        try
        {
            var algorithm = option.CreateAlgorithm();
            var source = originalImage;
            SetBusy(true);

            var processed = await Task.Run(() =>
            {
                var result = algorithm.Process(source);
                return (Bitmap: ImageFileService.CreateBitmap(result), Histogram: ImageHistogram.FromImageData(result));
            });

            ProcessedImage.Source = processed.Bitmap;
            DrawHistogram(ProcessedHistogram, processed.Histogram);
        }
        catch (ArgumentException ex)
        {
            ErrorText.Text = ex.Message;
        }
        catch (Exception ex)
        {
            ErrorText.Text = $"Не удалось обработать изображение: {ex.Message}";
        }
        finally
        {
            SetBusy(false);
        }
    }

    private void SetBusy(bool busy)
    {
        isBusy = busy;
        ControlsPanel.IsEnabled = !busy;
        UpdateApplyButton();
    }

    private void UpdateApplyButton()
    {
        ApplyButton.IsEnabled = !isBusy && originalImage != null && AlgorithmSelector.SelectedOption != null;
    }

    private void ClearResult()
    {
        ProcessedImage.Source = null;
        ResetHistogram(ProcessedHistogram);
    }

    private static void ResetHistogram(WpfPlot control)
    {
        control.Plot.Clear();
        control.Plot.XLabel("Яркость");
        control.Plot.YLabel("Количество пикселей");
        control.Plot.Axes.SetLimits(-0.5, 255.5, 0, 1);
        control.Refresh();
    }

    private static void DrawHistogram(WpfPlot control, ImageHistogram histogram)
    {
        control.Plot.Clear();
        var frequencies = histogram.Frequencies.Select(value => (double)value).ToArray();
        var bars = control.Plot.Add.Bars(frequencies);
        foreach (var bar in bars.Bars)
        {
            bar.Size = 1;
            bar.LineWidth = 0;
        }

        control.Plot.Axes.SetLimits(-0.5, 255.5, 0, Math.Max(1, frequencies.Max() * 1.05));
        control.Refresh();
    }
}
