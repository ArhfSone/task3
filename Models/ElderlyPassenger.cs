using System;

namespace BusStop.Models
{
    /// <summary>
    /// Пассажир пожилого возраста.
    /// </summary>
    public class ElderlyPassenger : IPassenger
    {
        /// <summary>
        /// Имя пассажира.
        /// </summary>
        public string Name { get; }

        /// <summary>
        /// Тип пассажира.
        /// </summary>
        public string Type => "Пожилой";

        /// <summary>
        /// Создаёт новый экземпляр пожилого пассажира.
        /// </summary>
        /// <param name="name">Имя пассажира.</param>
        public ElderlyPassenger(string name)
        {
            Name = name ?? throw new ArgumentNullException(nameof(name));
        }
    }
}