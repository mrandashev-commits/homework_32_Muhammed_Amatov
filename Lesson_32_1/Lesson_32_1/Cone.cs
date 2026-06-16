namespace Lesson_32_1
{
    public struct Cone : ICalculatable
    {
        public string Name { get; set; }
        public double Radius;
        public double Height;
        public Cone(string name, double radius, double height)
        {
            Name = name;
            Radius = radius;
            Height = height;
        }
        public double CalculateVolume()
        {
            return (Math.PI * Math.Pow(Radius, 2) * Height) / 3.0;
        }
        public double CalculateSquare()
        {
            double l = Math.Sqrt(Math.Pow(Radius, 2) + Math.Pow(Height, 2));
            return Math.PI * Radius * (Radius + l);
        }
    }
}