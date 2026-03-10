namespace Calculadora_basica
{
    class Program
    {
        static int Sumar(int a, int b)
        {
            return a + b;
        }

        static int Restar(int a, int b)
        {
            return a - b;
        }

        static void MostrarResultado(string operacion, int resultado)
        {
            Console.WriteLine($" Resultado de {operacion}:  {resultado}  ");
        }
        static double Dividir(double a, double b)
        {
            if (b == 0)
            {
                Console.WriteLine("Error: no se puede dividir entre cero.");
                return 0;
            }

            return a / b;
        }
        static void Main()
        {
            Console.Write(" Introduce el primer número: ");
            int num1 = int.Parse(Console.ReadLine());

            Console.Write(" Introduce el segundo número:");
            int num2 = int.Parse(Console.ReadLine());

            int resultadoSuma = Sumar(num1, num2);

            MostrarResultado(" la suma", resultadoSuma);

            int resultadoResta = Restar(num1, num2);

            MostrarResultado(" la resta", resultadoResta);
        }
    }
}
