using System;
using System.Collections.Generic;
using System.Linq;

namespace BusStop.Models
{
    public class BusFullEventArgs : EventArgs
    {
        public Bus Bus { get; }
        public BusFullEventArgs(Bus bus) => Bus = bus ?? throw new ArgumentNullException(nameof(bus));
    }

    public class StopEventArgs : EventArgs
    {
        public Stop Stop { get; }
        public StopEventArgs(Stop stop) => Stop = stop ?? throw new ArgumentNullException(nameof(stop));
    }

    public class Bus
    {
        private readonly List<IPassenger> _passengers = new();
        private static readonly Random _rnd = new();

        public string RouteNumber { get; }
        public int Capacity { get; }
        public IReadOnlyList<IPassenger> Passengers => _passengers.AsReadOnly();
        public bool IsFull => _passengers.Count >= Capacity;
        public double X { get; set; }
        public double Y { get; set; }
        public List<Stop> Route { get; set; } = new();

        public event EventHandler<StopEventArgs>? StoppedAtStop;
        public event EventHandler<BusFullEventArgs>? BusFull;

        public Bus(string routeNumber, int capacity)
        {
            RouteNumber = routeNumber ?? throw new ArgumentNullException(nameof(routeNumber));
            Capacity = capacity > 0 ? capacity : throw new ArgumentOutOfRangeException(nameof(capacity));
        }

        public bool AddPassenger(IPassenger passenger)
        {
            if (passenger is null) throw new ArgumentNullException(nameof(passenger));
            if (IsFull) return false;
            _passengers.Add(passenger);
            return true;
        }

        // Новый метод высадки пассажиров
        private int UnboardPassengers(int count)
        {
            if (count <= 0 || _passengers.Count == 0) return 0;
            int toRemove = Math.Min(count, _passengers.Count);
            var indices = Enumerable.Range(0, _passengers.Count)
                                    .OrderBy(_ => _rnd.Next())
                                    .Take(toRemove)
                                    .OrderByDescending(i => i)
                                    .ToList();
            foreach (int i in indices)
                _passengers.RemoveAt(i);
            return toRemove;
        }

        /// <summary>
        /// Прибытие на остановку.
        /// Возвращает (boarded - сколько село, unboarded - сколько вышло).
        /// При переполнении boarded = -1.
        /// </summary>
        public (int boarded, int unboarded) ArriveAtStop(Stop stop,
            double overloadProbability = 0.2,
            double unboardProbability = 0.3)
        {
            if (stop is null) throw new ArgumentNullException(nameof(stop));
            StoppedAtStop?.Invoke(this, new StopEventArgs(stop));

            // переполнение?
            if (_rnd.NextDouble() < overloadProbability)
            {
                BusFull?.Invoke(this, new BusFullEventArgs(this));
                return (-1, 0);
            }

            // высадка
            int unboarded = 0;
            if (_rnd.NextDouble() < unboardProbability && _passengers.Count > 0)
            {
                int maxUnboard = Math.Max(1, _passengers.Count / 2); // не больше половины
                int count = _rnd.Next(1, maxUnboard + 1);
                unboarded = UnboardPassengers(count);
            }

            // посадка
            int before = _passengers.Count;
            stop.BoardPassengers(this);
            int boarded = _passengers.Count - before;

            return (boarded, unboarded);
        }

        public override string ToString() => $"Автобус {RouteNumber}";
    }
}