using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;
using Microsoft.Win32;
using SIOVI.Services;

namespace SIOVI.Controls;

public sealed class SaveImageButton : Button
{
    public static readonly DependencyProperty SourceProperty =
        DependencyProperty.Register(nameof(Source), typeof(BitmapSource), typeof(SaveImageButton));

    public BitmapSource? Source
    {
        get => (BitmapSource?)GetValue(SourceProperty);
        set => SetValue(SourceProperty, value);
    }

    public string FileName { get; set; } = "image.png";

    public Task SaveAsync()
    {
        var bitmap = Source;
        if (bitmap == null)
        {
            return Task.CompletedTask;
        }

        var dialog = new SaveFileDialog
        {
            Title = "Сохранить изображение",
            FileName = FileName,
            Filter = "Изображение PNG|*.png",
            DefaultExt = ".png"
        };
        if (dialog.ShowDialog(Window.GetWindow(this)) != true)
        {
            return Task.CompletedTask;
        }

        var snapshot = bitmap.IsFrozen ? bitmap : (BitmapSource)bitmap.GetAsFrozen();
        var path = dialog.FileName;
        return Task.Run(() => ImageFileService.SavePng(snapshot, path));
    }
}
