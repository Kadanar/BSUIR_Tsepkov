namespace BSUIR_Tsepkov.PigGame.Game
{
    /// <summary>
    /// Игральная кость
    /// </summary>
    public interface IDice
    {
        /// <summary>
        /// Бросок кости: значение от 1 до 6
        /// </summary>
        int Roll();
    }

    public class Dice : IDice
    {
        public int Roll() => Random.Shared.Next(1, 7);
    }
}
