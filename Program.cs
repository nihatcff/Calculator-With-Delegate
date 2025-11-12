using System.Security.Cryptography.X509Certificates;

namespace ConsoleApp31
{

    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Birinci ededi daxil et: ");
            double num1 = Convert.ToDouble(Console.ReadLine());

            Console.WriteLine("Ikinci ededi daxil et: ");
            double num2 = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("======================================");

            Console.WriteLine("Etmek istediyiniz emeliyyati secin: \n+ \n- \n* \n/");
            string secimim = Console.ReadLine();

            switch (secimim)
            {
                case "+":
                    Console.WriteLine("Toplama: " + Hesafla(num1, num2, Toplama));

                    break;

                case "-":
                    Console.WriteLine("Cixma: " + Hesafla(num1, num2, Cixma));

                    break;

                case "*":
                    Console.WriteLine("Vurma: " + Hesafla(num1, num2, Vurma));

                    break;


                case "/":
                    Console.WriteLine("Bolme: " + Hesafla(num1, num2, Bolme));

                    break;

            }

        }

        delegate double MathOperation(double a, double b);

        static double Toplama(double a, double b)
        {
            return a + b;
        }

        static double Cixma(double a, double b)
        {
            return a - b;
        }

        static double Vurma(double a, double b)
        {
            return a * b;
        }

        static double Bolme(double a, double b)
        {
            if (b == 0)
            {
                Console.WriteLine("0 a bolmek olmur!");
                return 0;
            }
            else
            {
                return a / b;
            }
        }

        static double Hesafla(double x, double y, MathOperation emeliyyat)
        {
            return emeliyyat(x, y);
        }


    }

}
