using System;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Win32;

namespace SIOVI.Controls;

public partial class ImageSelectorControl : UserControl
{
    public event EventHandler<string>? FileSelected;

    private string fileName = string.Empty;

    public bool ShowFullPath { get; set; }

    public string FileName
    {
        get => fileName;
        set
        {
            fileName = value;
            FileNameText.Text = ShowFullPath ? value : Path.GetFileName(value);
            FileNameText.TextWrapping = ShowFullPath ? TextWrapping.Wrap : TextWrapping.NoWrap;
            FileNameText.ToolTip = value;
        }
    }

    public ImageSelectorControl()
    {
        InitializeComponent();
    }

    public void SetImageSize(int width, int height)
    {
        ImageSizeText.Text = $"{width} x {height} пикс.";
        ImageSizeText.Visibility = Visibility.Visible;
    }

    private void OpenImage_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new OpenFileDialog
        {
            Title = "Выберите изображение",
            Filter = "Изображения|*.png;*.jpg;*.jpeg|Все файлы|*.*",
            CheckFileExists = true,
            Multiselect = false
        };

        if (dialog.ShowDialog(Window.GetWindow(this)) == true)
        {
            FileSelected?.Invoke(this, dialog.FileName);
        }
    }
}
