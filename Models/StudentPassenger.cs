using System;

namespace BusStop.Models
{
    /// <summary>
    /// Пассажир-студент.
    /// </summary>
    public class StudentPassenger : IPassenger
    {
        /// <summary>
        /// Имя пассажира.
        /// </summary>
        public string Name { get; }

        /// <summary>
        /// Тип пассажира.
        /// </summary>
        public string Type => "Студент";

        /// <summary>
        /// Создаёт нового пассажира-студента.
        /// </summary>
        /// <param name="name">Имя пассажира.</param>
        public StudentPassenger(string name)
        {
            Name = name ?? throw new ArgumentNullException(nameof(name));
        }
    }
}