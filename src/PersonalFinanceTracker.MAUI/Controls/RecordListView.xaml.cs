using System.ComponentModel;
using PersonalFinanceTracker.MAUI.ViewModels;

namespace PersonalFinanceTracker.MAUI.Controls;

public partial class RecordListView : ContentView
{
    private INotifyPropertyChanged? _viewModel;

    public RecordListView()
    {
        InitializeComponent();

        BindingContextChanged += OnBindingContextChanged;
    }

    private void OnBindingContextChanged(object? sender, EventArgs e)
    {
        if (_viewModel != null)
            _viewModel.PropertyChanged -= OnViewModelPropertyChanged;

        _viewModel = BindingContext as INotifyPropertyChanged;

        if (_viewModel != null)
            _viewModel.PropertyChanged += OnViewModelPropertyChanged;
    }

    private void OnViewModelPropertyChanged(
        object? sender,
        PropertyChangedEventArgs e)
    {
        if (e.PropertyName != "IsFormOpen")
            return;

        MainThread.BeginInvokeOnMainThread(async () =>
        {
            if (BindingContext is not RecordListViewModelBase vm)
                return;

            if (vm.IsFormOpen)
                await ShowFormAsync();
            else
                await HideFormAsync();
        });
    }

    private async Task ShowFormAsync()
    {
        FormOverlay.IsVisible = true;
        FormOverlay.Opacity = 0;

        var height = FormSheet.Height > 0
            ? FormSheet.Height
            : 500;

        FormSheet.TranslationY = height;

        await Task.WhenAll(
            FormSheet.TranslateTo(0, 0, 280, Easing.CubicOut),
            FormOverlay.FadeTo(1, 200, Easing.CubicOut)
        );
    }

    private async Task HideFormAsync()
    {
        var height = FormSheet.Height > 0
            ? FormSheet.Height
            : 500;

        await Task.WhenAll(
            FormSheet.TranslateTo(0, height, 220, Easing.CubicIn),
            FormOverlay.FadeTo(0, 180, Easing.CubicIn)
        );

        FormOverlay.IsVisible = false;
    }
}