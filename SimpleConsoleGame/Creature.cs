namespace SimpleConsoleGame
{
    internal class Creature : IDrawable
    {
        public string Symbol { get; }
        public ConsoleColor Color { get; protected set; } = ConsoleColor.Green;
        public Cell Cell { get; }

        public Creature(Cell cell, string symbol)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(symbol);
            Cell = cell;
            Symbol = symbol;
        }
    }
}