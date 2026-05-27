using System;
using System.Threading.Tasks;
using BusStop.Models;
using CommunityToolkit.Mvvm.ComponentModel;

namespace BusStop.App.ViewModels;

public partial class StopViewModel : ObservableObject
{
    [ObservableProperty]
    private double _x;

    [ObservableProperty]
    private double _y;

    [ObservableProperty]
    private int _waitingCount;

    [ObservableProperty]
    private string _statusMessage = string.Empty;

    [ObservableProperty]
    private bool _showStatus;

    public Stop Model { get; }

    public string Name => Model.Name;

    public StopViewModel(Stop stop)
    {
        Model = stop ?? throw new ArgumentNullException(nameof(stop));
        X = stop.X;
        Y = stop.Y;
        WaitingCount = stop.WaitingPassengers.Count;
    }

    /// <summary>
    /// Обновляет количество ожидающих пассажиров из модели.
    /// </summary>
    public void RefreshWaiting()
    {
        WaitingCount = Model.WaitingPassengers.Count;
    }

    /// <summary>
    /// Отображает временное сообщение на остановке в течение одной секунды.
    /// </summary>
    /// <param name="message">Текст сообщения.</param>
    public async Task ShowTemporaryMessage(string message)
    {
        StatusMessage = message;
        ShowStatus = true;

        await Task.Delay(1000);

        ShowStatus = false;
    }
}