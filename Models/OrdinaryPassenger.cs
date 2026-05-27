using System;

namespace BusStop.Models
{
    /// <summary>
    /// Обычный пассажир без особых категорий.
    /// </summary>
    public class OrdinaryPassenger : IPassenger
    {
        /// <summary>
        /// Имя пассажира.
        /// </summary>
        public string Name { get; }

        /// <summary>
        /// Тип пассажира.
        /// </summary>
        public string Type => "Обычный";

        /// <summary>
        /// Создаёт нового обычного пассажира.
        /// </summary>
        /// <param name="name">Имя пассажира.</param>
        public OrdinaryPassenger(string name)
        {
            Name = name ?? throw new ArgumentNullException(nameof(name));
        }
    }
}