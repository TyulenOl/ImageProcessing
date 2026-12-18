using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using SIOVI.Models;

namespace SIOVI.Controls;

public partial class AlgorithmSelectorControl : UserControl
{
    public event EventHandler? SettingsChanged;

    public object Header
    {
        get => AlgorithmGroup.Header;
        set => AlgorithmGroup.Header = value;
    }

    public AlgorithmDefinition? SelectedOption => AlgorithmList.SelectedItem as AlgorithmDefinition;

    public AlgorithmSelectorControl()
    {
        InitializeComponent();
    }

    public void SetAlgorithms(IReadOnlyList<AlgorithmDefinition> algorithms)
    {
        AlgorithmList.ItemsSource = algorithms;
        AlgorithmList.SelectedIndex = algorithms.Count > 0 ? 0 : -1;
    }

    private void AlgorithmList_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        SelectedOption?.Reset();
        UpdateParameters();
        SettingsChanged?.Invoke(this, EventArgs.Empty);
    }

    private void ParameterInput_SourceUpdated(object sender, DataTransferEventArgs e)
    {
        if (e.TargetObject is ComboBox)
        {
            UpdateParameters();
        }

        SettingsChanged?.Invoke(this, EventArgs.Empty);
    }

    private void UpdateParameters()
    {
        var parameters = SelectedOption?.Parameters ?? Array.Empty<AlgorithmParameter>();
        var visible = parameters.Where(p => p.VisibleWhen?.Invoke() ?? true).ToArray();
        if (!ParametersList.Items.Cast<AlgorithmParameter>().SequenceEqual(visible))
        {
            ParametersList.ItemsSource = visible;
        }

        NoParametersText.Visibility = visible.Length == 0 ? Visibility.Visible : Visibility.Collapsed;
    }
}
