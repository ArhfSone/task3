namespace BusStop.Models
{
    /// <summary>
    /// Представляет пассажира, ожидающего транспорт на остановке.
    /// </summary>
    public interface IPassenger
    {
        /// <summary>
        /// Имя пассажира.
        /// </summary>
        string Name { get; }

        /// <summary>
        /// Тип (категория) пассажира (например, "Обычный", "Студент", "Пожилой").
        /// </summary>
        string Type { get; }
    }
}