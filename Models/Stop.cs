using System;
using System.Collections.Generic;

namespace BusStop.Models
{
    /// <summary>
    /// Остановка общественного транспорта.
    /// Хранит ожидающих пассажиров и своё местоположение.
    /// </summary>
    public class Stop
    {
        private readonly List<IPassenger> _waiting = new();

        /// <summary>
        /// Название остановки.
        /// </summary>
        public string Name { get; }

        /// <summary>
        /// Список пассажиров, ожидающих на остановке (только для чтения).
        /// </summary>
        public IReadOnlyList<IPassenger> WaitingPassengers => _waiting.AsReadOnly();

        /// <summary>
        /// Координата X положения остановки на поле.
        /// </summary>
        public double X { get; set; }

        /// <summary>
        /// Координата Y положения остановки на поле.
        /// </summary>
        public double Y { get; set; }

        /// <summary>
        /// Создаёт новую остановку с указанными параметрами.
        /// </summary>
        /// <param name="name">Название остановки.</param>
        /// <param name="x">Координата X.</param>
        /// <param name="y">Координата Y.</param>
        public Stop(string name, double x, double y)
        {
            Name = name ?? throw new ArgumentNullException(nameof(name));
            X = x;
            Y = y;
        }

        /// <summary>
        /// Добавляет пассажира в очередь ожидания.
        /// </summary>
        /// <param name="passenger">Пассажир для добавления.</param>
        public void AddPassenger(IPassenger passenger)
        {
            if (passenger is null) throw new ArgumentNullException(nameof(passenger));
            _waiting.Add(passenger);
        }

        /// <summary>
        /// Производит посадку ожидающих пассажиров в автобус.
        /// Пассажиры пересаживаются в порядке очереди (с конца списка для эффективности удаления).
        /// Посадка прекращается, если автобус заполнен.
        /// </summary>
        /// <param name="bus">Автобус, в который производится посадка.</param>
        public void BoardPassengers(Bus bus)
        {
            if (bus is null) throw new ArgumentNullException(nameof(bus));

            for (int i = _waiting.Count - 1; i >= 0; i--)
            {
                if (bus.IsFull) break;

                if (bus.AddPassenger(_waiting[i]))
                {
                    _waiting.RemoveAt(i);
                }
            }
        }
    }
}