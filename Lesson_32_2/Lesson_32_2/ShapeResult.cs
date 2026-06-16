namespace Lesson_32_2
{
    public struct ShapeResult
    {
        public string Name { get; set; }
        public double Volume { get; set; }
        public double Square { get; set; }
        public ShapeResult(string name, double volume, double square)
        {
            Name = name;
            Volume = volume;
            Square = square;
        }
    }
}