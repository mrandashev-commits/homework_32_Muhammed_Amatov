namespace Lesson_32_1
{
    class Program
    {
        static void Main(string[] args)
        {
            ICalculatable[] shapes = new ICalculatable[]
            {
                new Parallelepiped("Параллелепипед 1", 3, 4, 5),
                new Pyramid("Пирамида 1", 3, 4, 6),
                new Sphere("Шар 1", 3),
                new Cylinder("Цилиндр 1", 2, 5),
                new Cone("Конус 1", 3, 4)
            };
            FindBestShape(shapes);
            Console.ReadLine();
        }
        static void FindBestShape(ICalculatable[] shapes)
        {
            if (shapes == null || shapes.Length == 0)
            {
                return;
            }
            ICalculatable maxVol = shapes[0];
            ICalculatable maxSq = shapes[0];
            for (int i = 1; i < shapes.Length; i++)
            {
                if (shapes[i].CalculateVolume() > maxVol.CalculateVolume())
                {
                    maxVol = shapes[i];
                }
                if (shapes[i].CalculateSquare() > maxSq.CalculateSquare())
                {
                    maxSq = shapes[i];
                }
            }
            Console.WriteLine("Наибольший объем: " + maxVol.Name + " (" + Math.Round(maxVol.CalculateVolume(), 2) + ")");
            Console.WriteLine("Наибольшая площадь: " + maxSq.Name + " (" + Math.Round(maxSq.CalculateSquare(), 2) + ")");
        }
    }
}
