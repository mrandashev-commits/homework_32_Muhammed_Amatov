namespace Lesson_32_2
{
    public struct UserParallelepiped : IUserCalculatable
    {
        public string Name { get; set; }
        public double? Length;
        public double? Width;
        public double? Height;
        public bool HasNullParameters
        {
            get { return !Length.HasValue || !Width.HasValue || !Height.HasValue; }
        }
        public UserParallelepiped(double? length, double? width, double? height)
        {
            Name = "параллелепипед";
            Length = length;
            Width = width;
            Height = height;
        }
        public double CalculateVolume()
        {
            return Length.Value * Width.Value * Height.Value;
        }
        public double CalculateSquare()
        {
            return 2 * (Length.Value * Width.Value + Length.Value * Height.Value + Width.Value * Height.Value);
        }
    }
    public struct UserPyramid : IUserCalculatable
    {
        public string Name { get; set; }
        public double? Length;
        public double? Width;
        public double? Height;
        public bool HasNullParameters
        {
            get { return !Length.HasValue || !Width.HasValue || !Height.HasValue; }
        }
        public UserPyramid(double? length, double? width, double? height)
        {
            Name = "пирамида";
            Length = length;
            Width = width;
            Height = height;
        }
        public double CalculateVolume()
        {
            return (Length.Value * Width.Value * Height.Value) / 3.0;
        }
        public double CalculateSquare()
        {
            double sBase = Length.Value * Width.Value;
            double ap1 = Math.Sqrt(Math.Pow(Width.Value / 2.0, 2) + Math.Pow(Height.Value, 2));
            double ap2 = Math.Sqrt(Math.Pow(Length.Value / 2.0, 2) + Math.Pow(Height.Value, 2));
            return sBase + (Length.Value * ap1 + Width.Value * ap2);
        }
    }
    public struct UserSphere : IUserCalculatable
    {
        public string Name { get; set; }
        public double? Radius;
        public bool HasNullParameters
        {
            get { return !Radius.HasValue; }
        }
        public UserSphere(double? radius)
        {
            Name = "сфера";
            Radius = radius;
        }
        public double CalculateVolume()
        {
            return (4.0 / 3.0) * Math.PI * Math.Pow(Radius.Value, 3);
        }
        public double CalculateSquare()
        {
            return 4 * Math.PI * Math.Pow(Radius.Value, 2);
        }
    }
    public struct UserCylinder : IUserCalculatable
    {
        public string Name { get; set; }
        public double? Radius;
        public double? Height;

        public bool HasNullParameters
        {
            get { return !Radius.HasValue || !Height.HasValue; }
        }
        public UserCylinder(double? radius, double? height)
        {
            Name = "цилиндр";
            Radius = radius;
            Height = height;
        }
        public double CalculateVolume()
        {
            return Math.PI * Math.Pow(Radius.Value, 2) * Height.Value;
        }
        public double CalculateSquare()
        {
            return 2 * Math.PI * Radius.Value * (Radius.Value + Height.Value);
        }
    }
    public struct UserCone : IUserCalculatable
    {
        public string Name { get; set; }
        public double? Radius;
        public double? Height;
        public bool HasNullParameters
        {
            get { return !Radius.HasValue || !Height.HasValue; }
        }
        public UserCone(double? radius, double? height)
        {
            Name = "конус";
            Radius = radius;
            Height = height;
        }
        public double CalculateVolume()
        {
            return (Math.PI * Math.Pow(Radius.Value, 2) * Height.Value) / 3.0;
        }
        public double CalculateSquare()
        {
            double l = Math.Sqrt(Math.Pow(Radius.Value, 2) + Math.Pow(Height.Value, 2));
            return Math.PI * Radius.Value * (Radius.Value + l);
        }
    }
}