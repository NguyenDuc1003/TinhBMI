public class Program
{
    public static void Main(string[] args)
    {
        Console.WriteLine("Nhập vào cân nặng");
        double weight = Convert.ToDouble(Console.ReadLine());
        Console.WriteLine("Nhập vào chiều cao (m)");
        double height = Convert.ToDouble(Console.ReadLine());
        double bmi = weight / (height * height);
        bmi = Math.Round(bmi, 2);
        Console.WriteLine("Chỉ số BMI của bạn là: " + bmi);

        if (bmi < 18.5)
        {
            Console.WriteLine("Bạn bị thiếu cân");
        }
        else if (bmi >= 18.5 && bmi < 24.9)
        {
            Console.WriteLine("Bạn có cân nặng bình thường");
        }
        else if (bmi >= 25 && bmi < 29.9)
        {
            Console.WriteLine("Bạn bị thừa cân");
        }
        else
        {
            Console.WriteLine("Bạn bị béo phì");
        }

    }
}