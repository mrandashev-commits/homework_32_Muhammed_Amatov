using System.Text.Json;

namespace Lesson_32_2
{
    class Program
    {
        static void Main(string[] args)
        {
            List<ShapeResult> results = new List<ShapeResult>();

            if (File.Exists("shapes.json"))
            {
                try
                {
                    string text = File.ReadAllText("shapes.json");
                    results = JsonSerializer.Deserialize<List<ShapeResult>>(text);
                }
                catch
                {
                    results = new List<ShapeResult>();
                }
            }

            Console.WriteLine("Список фигур: параллелепипед, пирамида, сфера, цилиндр, конус");

            while (true)
            {
                try
                {
                    Console.WriteLine();
                    Console.Write("Укажите фигуру: ");
                    string choice = Console.ReadLine();

                    if (string.IsNullOrEmpty(choice))
                    {
                        continue;
                    }

                    choice = choice.Trim().ToLower();

                    if (choice == "выход")
                    {
                        break;
                    }

                    IUserCalculatable shape = null;

                    if (choice == "параллелепипед")
                    {
                        shape = new UserParallelepiped(GetParam("длину"), GetParam("ширину"), GetParam("высоту"));
                    }
                    else if (choice == "пирамида")
                    {
                        shape = new UserPyramid(GetParam("длину основания"), GetParam("ширину основания"), GetParam("высоту"));
                    }
                    else if (choice == "сфера")
                    {
                        shape = new UserSphere(GetParam("радиус"));
                    }
                    else if (choice == "цилиндр")
                    {
                        shape = new UserCylinder(GetParam("радиус"), GetParam("высоту"));
                    }
                    else if (choice == "конус")
                    {
                        shape = new UserCone(GetParam("радиус"), GetParam("высоту"));
                    }
                    else
                    {
                        Console.WriteLine("Неизвестная фигура.");
                        continue;
                    }

                    if (shape.HasNullParameters)
                    {
                        Console.WriteLine("Записан параметр null. Произвести расчет невозможно.");
                    }
                    else
                    {
                        double v = Math.Round(shape.CalculateVolume(), 2);
                        double s = Math.Round(shape.CalculateSquare(), 2);

                        Console.WriteLine();
                        Console.WriteLine("Фигура | Объем | Площадь");
                        Console.WriteLine("-------|-------|--------");
                        Console.WriteLine(shape.Name + " | " + v + " | " + s);

                        results.Add(new ShapeResult(shape.Name, v, s));

                        var opt = new JsonSerializerOptions { WriteIndented = true };
                        string outJson = JsonSerializer.Serialize(results, opt);
                        File.WriteAllText("shapes.json", outJson);
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Ошибка: " + ex.Message);
                }
            }
        }

        static double? GetParam(string message)
        {
            Console.Write("Введите " + message + ": ");
            string input = Console.ReadLine();
            double val;
            if (double.TryParse(input, out val))
            {
                return val;
            }
            return null;
        }
    }
}