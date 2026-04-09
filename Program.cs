namespace Kalkulator
{
    class Program
    {
        static void Main(string[] args)
        {
            Calculator kalk = new Calculator();

            Console.WriteLine("Podaj pierwsza liczbe: ");
            double a = double.Parse(Console.ReadLine());

            Console.WriteLine("Podaj druga liczbe: ");
            double b = double.Parse(Console.ReadLine());

            Console.WriteLine("Wybierz operacje:");
            Console.WriteLine("1. Dodawanie");
            Console.WriteLine("2. Odejmowanie");
            Console.WriteLine("3. Mnozenie");
            Console.WriteLine("4. Dzielenie");

            int wybor = int.Parse(Console.ReadLine());

            Operation op;

            if (wybor == 1)
                op = new Add();
            else if (wybor == 2)
                op = new Subtract();
            else if (wybor == 3)
                op = new Multiply();
            else if (wybor == 4)
                op = new Divide();
            else
            {
                Console.WriteLine("zly wybor");
                return;
            }

            kalk.UstawOperacje(op);

            try
            {
                double wynik = kalk.Oblicz(a, b);
                Console.WriteLine("Wynik: " + wynik);
            }
            catch (DivideByZeroException e)
            {
                Console.WriteLine("Blad: " + e.Message);
            }
            catch (Exception e)
            {
                Console.WriteLine("Cos poszlo nie tak: " + e.Message);
            }
        }
    }
}
