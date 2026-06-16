namespace Lesson_32_1
{
    public struct Pyramid : ICalculatable
    {
        public string Name { get; set; }
        public double Length;
        public double Width;
        public double Height;

        public Pyramid(string name, double length, double width, double height)
        {
            Name = name;
            Length = length;
            Width = width;
            Height = height;
        }
        public double CalculateVolume()
        {
            return (Length * Width * Height) / 3.0;
        }
        public double CalculateSquare()
        {
            double sBase = Length * Width;
            double ap1 = Math.Sqrt(Math.Pow(Width / 2.0, 2) + Math.Pow(Height, 2));
            double ap2 = Math.Sqrt(Math.Pow(Length / 2.0, 2) + Math.Pow(Height, 2));
            return sBase + (Length * ap1 + Width * ap2);
        }
    }
}