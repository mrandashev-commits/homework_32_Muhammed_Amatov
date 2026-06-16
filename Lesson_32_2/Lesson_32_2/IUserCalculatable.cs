namespace Lesson_32_2
{
    public interface IUserCalculatable
    {
        string Name { get; }
        bool HasNullParameters { get; }
        double CalculateVolume();
        double CalculateSquare();
    }
}