using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using BusStop.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace BusStop.App.ViewModels
{
    public partial class MainViewModel : ObservableObject
    {
        private readonly Random _rnd = new();
        private readonly ConcurrentDictionary<BusViewModel, Task> _busTasks = new();
        private readonly ConcurrentDictionary<BusViewModel, int> _busRouteIndex = new();
        private CancellationTokenSource? _cts;

        public ObservableCollection<BusViewModel> Buses { get; } = new();
        public ObservableCollection<StopViewModel> Stops { get; } = new();

        [ObservableProperty]
        private bool _isRunning;

        public MainViewModel()
        {
            Stop[] initialStops =
            {
                new Stop("Центр",          _rnd.Next(30, 600), _rnd.Next(30, 600)),
                new Stop("Вокзал",         _rnd.Next(30, 600), _rnd.Next(30, 600)),
                new Stop("Стадион",        _rnd.Next(30, 600), _rnd.Next(30, 600)),
                new Stop("Цирк",           _rnd.Next(30, 600), _rnd.Next(30, 600)),
                new Stop("Администрация",  _rnd.Next(30, 600), _rnd.Next(30, 600)),
                new Stop("Институт",       _rnd.Next(30, 600), _rnd.Next(30, 600)),
                new Stop("Театр",          _rnd.Next(30, 600), _rnd.Next(30, 600))
            };

            initialStops[0].AddPassenger(new OrdinaryPassenger("Иван"));
            initialStops[0].AddPassenger(new StudentPassenger("Мария"));
            initialStops[1].AddPassenger(new ElderlyPassenger("Пётр"));

            foreach (Stop stop in initialStops)
                Stops.Add(new StopViewModel(stop));
        }

        [RelayCommand]
        private void AddBus()
        {
            List<Stop> allStops = Stops.Select(s => s.Model).ToList();
            List<Stop> route = GenerateRoute(allStops);
            if (route.Count == 0) return;

            var bus = new Bus($"M{_rnd.Next(1, 100)}", capacity: 5)
            {
                Route = route,
                X = 50,
                Y = _rnd.Next(100, 400)
            };

            var busVM = new BusViewModel(bus);
            Buses.Add(busVM);

            if (IsRunning && _cts is not null)
            {
                CancellationToken token = _cts.Token;
                Task task = Task.Run(() => SimulateBus(busVM, token), token);
                _busTasks.TryAdd(busVM, task);
                _busRouteIndex.TryAdd(busVM, 0);
            }
        }

        [RelayCommand]
        private async Task StartSimulationAsync()
        {
            if (IsRunning) return;
            IsRunning = true;
            _cts = new CancellationTokenSource();
            CancellationToken token = _cts.Token;

            Task passengerGenerator = GeneratePassengers(token);
            List<Task> tasks = new() { passengerGenerator };

            foreach (BusViewModel busVM in Buses)
            {
                Task task = Task.Run(() => SimulateBus(busVM, token), token);
                _busTasks.TryAdd(busVM, task);
                _busRouteIndex.TryAdd(busVM, 0);
                tasks.Add(task);
            }

            try
            {
                await Task.WhenAll(tasks);
            }
            catch (OperationCanceledException) { }
            finally
            {
                IsRunning = false;
            }
        }

        [RelayCommand]
        private void StopSimulation()
        {
            _cts?.Cancel();
            IsRunning = false;
            _busTasks.Clear();
            _busRouteIndex.Clear();
        }

        private async Task GeneratePassengers(CancellationToken token)
        {
            while (!token.IsCancellationRequested)
            {
                await Task.Delay(_rnd.Next(2000, 5000), token);
                Application.Current.Dispatcher.Invoke(() =>
                {
                    if (Stops.Count == 0) return;
                    StopViewModel targetStopVM = Stops[_rnd.Next(Stops.Count)];
                    IPassenger passenger = _rnd.Next(3) switch
                    {
                        0 => new OrdinaryPassenger("Пассажир " + _rnd.Next(1000)),
                        1 => new StudentPassenger("Студент " + _rnd.Next(1000)),
                        _ => new ElderlyPassenger("Пожилой " + _rnd.Next(1000))
                    };
                    targetStopVM.Model.AddPassenger(passenger);
                    targetStopVM.RefreshWaiting();
                });
            }
        }

        private async Task SimulateBus(BusViewModel busVM, CancellationToken token)
        {
            List<Stop> route = busVM.Model.Route;
            if (route.Count == 0) return;

            int routeIndex = _busRouteIndex.GetValueOrDefault(busVM, 0);
            while (!token.IsCancellationRequested)
            {
                Stop targetStop = route[routeIndex % route.Count];

                bool arrived = false;
                while (!token.IsCancellationRequested && !arrived)
                {
                    await Task.Delay(50, token);
                    Application.Current.Dispatcher.Invoke(() =>
                    {
                        arrived = busVM.MoveTowards(targetStop.X, targetStop.Y, step: 2.0);
                    });
                }
                if (token.IsCancellationRequested) break;

                StopViewModel? targetStopVM = null;
                int boarded = -1;
                int unboarded = 0;
                Application.Current.Dispatcher.Invoke(() =>
                {
                    targetStopVM = Stops.FirstOrDefault(s => s.Model == targetStop);
                    (boarded, unboarded) = busVM.Model.ArriveAtStop(targetStop);
                    if (targetStopVM is not null)
                        targetStopVM.RefreshWaiting();
                });

                string message;
                if (boarded == -1)
                {
                    message = "Автобус переполнен!";
                }
                else
                {
                    if (unboarded > 0 && boarded > 0)
                        message = $"Высажено {unboarded}. Забрано {boarded} пассажиров.";
                    else if (unboarded > 0)
                        message = $"Высажено {unboarded} пассажиров.";
                    else if (boarded > 0)
                        message = $"Посадка завершена. Забрано {boarded} пассажиров.";
                    else
                        message = "Остановка пуста";
                }

                if (targetStopVM is not null)
                    _ = targetStopVM.ShowTemporaryMessage(message);

                await Task.Delay(1000, token);

                routeIndex++;
                _busRouteIndex[busVM] = routeIndex;
            }
        }

        private List<Stop> GenerateRoute(List<Stop> allStops)
        {
            if (allStops.Count == 0) return new List<Stop>();
            List<Stop> remaining = new(allStops);
            List<Stop> route = new();

            Stop current = remaining[_rnd.Next(remaining.Count)];
            route.Add(current);
            remaining.Remove(current);

            while (remaining.Count > 0)
            {
                List<Stop> orderedByDistance = remaining.OrderBy(s => Distance(current, s)).ToList();
                int takeCount = Math.Min(3, orderedByDistance.Count);
                List<Stop> candidates = orderedByDistance.Take(takeCount).ToList();
                Stop next = candidates[_rnd.Next(candidates.Count)];
                route.Add(next);
                remaining.Remove(next);
                current = next;
            }
            return route;
        }

        private static double Distance(Stop a, Stop b)
        {
            double dx = a.X - b.X;
            double dy = a.Y - b.Y;
            return Math.Sqrt(dx * dx + dy * dy);
        }
    }
}