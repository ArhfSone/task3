using System;
using System.Windows;
using BusStop.Models;
using CommunityToolkit.Mvvm.ComponentModel;

namespace BusStop.App.ViewModels;

public partial class BusViewModel : ObservableObject
{
    private readonly Bus _model;

    [ObservableProperty]
    private double _x;

    [ObservableProperty]
    private double _y;

    [ObservableProperty]
    private int _passengerCount;

    [ObservableProperty]
    private bool _isOverloaded;

    public Bus Model => _model;

    public string Route => _model.RouteNumber;

    public int Capacity => _model.Capacity;

    public BusViewModel(Bus bus)
    {
        _model = bus ?? throw new ArgumentNullException(nameof(bus));
        X = bus.X;
        Y = bus.Y;
        PassengerCount = 0;

        _model.StoppedAtStop += OnStopped;
        _model.BusFull += OnBusFull;
    }

    /// <summary>
    /// Устанавливает новую позицию автобуса (должно вызываться в UI‑потоке).
    /// </summary>
    public void UpdatePosition(double newX, double newY)
    {
        X = newX;
        Y = newY;
        _model.X = newX;
        _model.Y = newY;
    }

    /// <summary>
    /// Перемещает автобус на один шаг в сторону цели.
    /// Возвращает <c>true</c>, если автобус достиг целевой точки.
    /// </summary>
    public bool MoveTowards(double targetX, double targetY, double step)
    {
        double dx = targetX - X;
        double dy = targetY - Y;
        double distance = Math.Sqrt(dx * dx + dy * dy);

        if (distance <= step)
        {
            UpdatePosition(targetX, targetY);
            return true;
        }

        double ratio = step / distance;
        UpdatePosition(X + dx * ratio, Y + dy * ratio);
        return false;
    }

    private void OnStopped(object? sender, StopEventArgs e)
    {
        Application.Current.Dispatcher.Invoke(() =>
        {
            PassengerCount = _model.Passengers.Count;
            IsOverloaded = false;
        });
    }

    private void OnBusFull(object? sender, BusFullEventArgs e)
    {
        Application.Current.Dispatcher.Invoke(() =>
        {
            IsOverloaded = true;
        });
    }
}