namespace Kalkulator
{
    class Calculator
    {
        private Operation op;

        public void UstawOperacje(Operation o)
        {
            op = o;
        }

        public double Oblicz(double a, double b)
        {
            return op.Execute(a, b);
        }
    }
}
