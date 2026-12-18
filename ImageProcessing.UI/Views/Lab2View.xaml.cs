using System;
using System.Globalization;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;
using Core.Metrics;
using Core.Models;
using SIOVI.Controls;
using SIOVI.Models;
using SIOVI.Services;

namespace SIOVI.Views;

public partial class Lab2View : UserControl
{
    private ImageData? originalImage;
    private BitmapSource? originalBitmap;
    private ImageData? noisyImage;
    private bool isBusy;

    public Lab2View()
    {
        InitializeComponent();
        NoiseSelector.SetAlgorithms(Lab2Algorithms.CreateNoiseOptions());
        FilterSelector.SetAlgorithms(Lab2Algorithms.CreateFilterOptions());
    }

    private async void ImageSelector_FileSelected(object? sender, string path)
    {
        await RunAsync(async () =>
        {
            var loaded = await Task.Run(() =>
            {
                var image = ImageFileService.LoadGrayscale(path);
                return (Image: image, Bitmap: ImageFileService.CreateBitmap(image));
            });

            originalImage = loaded.Image;
            originalBitmap = loaded.Bitmap;
            ImageSelector.FileName = path;
            ImageSelector.SetImageSize(originalImage.Width, originalImage.Height);
            ClearNoise();
        });
    }

    private async void AddNoise_Click(object sender, RoutedEventArgs e)
    {
        var original = originalImage;
        var option = NoiseSelector.SelectedOption;
        if (original == null || option == null)
        {
            return;
        }

        await RunAsync(async () =>
        {
            var algorithm = option.CreateAlgorithm();

            var result = await Task.Run(() =>
            {
                var noisy = algorithm.Process(original);
                var noiseLevel = DistortionsMetrics.CalculateRelativeSquaredError(original, noisy);
                return (Image: noisy, Bitmap: ImageFileService.CreateBitmap(noisy), NoiseLevel : noiseLevel);
            });

            noisyImage = result.Image;
            InputImage.Source = result.Bitmap;
            NoiseLevelText.Text = FormatError(result.NoiseLevel);
            ClearFilter();
        });
    }

    private async void ApplyFilter_Click(object sender, RoutedEventArgs e)
    {
        var original = originalImage;
        var noisy = noisyImage;
        var option = FilterSelector.SelectedOption;
        if (original == null || option == null)
        {
            return;
        }

        await RunAsync(async () =>
        {
            var filter = option.CreateAlgorithm();
            var input = noisy ?? original;
            var result = await Task.Run(() =>
            {
                var filtered = filter.Process(input);
                var filteredOriginal = noisy == null ? filtered : filter.Process(original);
                double? maintainingStepDifferences = ImageQualityMetrics.CalculateEnergy(original) == 0
                    ? null
                    : DistortionsMetrics.CalculateRelativeSquaredError(original, filteredOriginal);
                double? smoothingEffectiveness = noisy == null
                    ? null
                    : DistortionsMetrics.CalculateRelativeSquaredError(original, filtered);
                return (
                    Bitmap: ImageFileService.CreateBitmap(filtered), 
                    MaintainingStepDifferences: maintainingStepDifferences, 
                    SmoothingEffectiveness: smoothingEffectiveness);
            });

            FilteredImage.Source = result.Bitmap;
            MaintainingStepDifferencesErrorText.Text = FormatError(result.MaintainingStepDifferences);
            SmoothingEffectivenessNoiseText.Text = FormatError(result.SmoothingEffectiveness);
            TimeText.Text = "-";
            var seconds = await Task.Run(() => PerformanceMetrics.CalculateProcessingTime(filter, input));
            TimeText.Text = seconds.ToString("F4");
        });
    }

    private async void SaveImage_Click(object sender, RoutedEventArgs e)
    {
        if (sender is SaveImageButton { IsEnabled: true } button)
        {
            await RunAsync(button.SaveAsync);
        }
    }

    private void NoiseSelector_SettingsChanged(object? sender, EventArgs e) => ClearNoise();

    private void ResetNoise_Click(object sender, RoutedEventArgs e) => ClearNoise();

    private void FilterSelector_SettingsChanged(object? sender, EventArgs e) => ClearFilter();

    private void ClearNoise()
    {
        noisyImage = null;
        InputImage.Source = originalBitmap;
        NoiseLevelText.Text = "-";
        ClearFilter();
    }

    private void ClearFilter()
    {
        FilteredImage.Source = null;
        SmoothingEffectivenessNoiseText.Text = MaintainingStepDifferencesErrorText.Text = TimeText.Text = "-";
        ErrorText.Text = string.Empty;
        UpdateControls();
    }

    private static string FormatError(double? value) => value?.ToString("F4") ?? "-";

    private async Task RunAsync(Func<Task> action)
    {
        if (isBusy)
        {
            return;
        }

        isBusy = true;
        ErrorText.Text = string.Empty;
        UpdateControls();
        try
        {
            await action();
        }
        catch (Exception ex)
        {
            ErrorText.Text = ex.Message;
        }
        finally
        {
            isBusy = false;
            UpdateControls();
        }
    }

    private void UpdateControls()
    {
        InputImageGroup.Header = noisyImage == null ? "Исходное изображение" : "Зашумлённое изображение";
        ControlsPanel.IsEnabled = !isBusy;
        AddNoiseButton.IsEnabled = originalImage != null && NoiseSelector.SelectedOption != null;
        ResetNoiseButton.IsEnabled = noisyImage != null;
        ApplyFilterButton.IsEnabled = originalImage != null && FilterSelector.SelectedOption != null;
        SaveNoisyButton.IsEnabled = !isBusy && noisyImage != null;
        SaveFilteredButton.IsEnabled = !isBusy && FilteredImage.Source != null;
    }
}
