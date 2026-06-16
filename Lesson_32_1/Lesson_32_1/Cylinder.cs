namespace Lesson_32_1
{
    public struct Cylinder : ICalculatable
    {
        public string Name { get; set; }
        public double Radius;
        public double Height;
        public Cylinder(string name, double radius, double height)
        {
            Name = name;
            Radius = radius;
            Height = height;
        }
        public double CalculateVolume()
        {
            return Math.PI * Math.Pow(Radius, 2) * Height;
        }
        public double CalculateSquare()
        {
            return 2 * Math.PI * Radius * (Radius + Height);
        }
    }
}
