using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Calculadora_Basic
{
    class Program
    {
        static void Main()
        {
            int opcion;

            do
            {
                Console.WriteLine("--- CALCULADORA BÁSICA ---");
                Console.WriteLine("1. Sumar");
                Console.WriteLine("2. Restar");
                Console.WriteLine("3. Multiplicar");
                Console.WriteLine("4. Dividir");
                Console.WriteLine("5. Salir");
                Console.Write("Elija una opción: ");
                opcion = Convert.ToInt32(Console.ReadLine());

                switch (opcion)
                {
                    case 1:
                        Sumar();
                        break;
                    case 2:
                        Restar();
                        break;
                    case 3:
                        Multiplicar();
                        break;
                    case 4:
                        Dividir();
                        break;
                    case 5:
                        Console.WriteLine("Gracias por usar la calculadora. ¡Hata Luego!");
                        break;
                    default:
                        Console.WriteLine("Opcion no válida. Intente de nuevo. ");
                        break;
                }
            } while (opcion != 5);

            Console.ReadKey();
        }
        static void Sumar()
        {
            Console.Write("Ingrese el primer número: ");
            double num1 = Convert.ToDouble(Console.ReadLine());
            Console.Write("Ingrese el segundo número: ");
            double num2 = Convert.ToDouble(Console.ReadLine());
            double resultado = num1 + num2;
            Console.WriteLine("El resultado de la suma es: " + resultado);
        }
        static void Restar()
        {
            Console.Write("Ingrese el primer número: ");
            double num1 = Convert.ToDouble(Console.ReadLine());
            Console.Write("Ingrese el segundo número: ");
            double num2 = Convert.ToDouble(Console.ReadLine());
            double resultado = num1 - num2;
            Console.WriteLine("El resultado de la resta es: " + resultado);
        }
        static void Multiplicar()
        {
            Console.Write("Ingrese el primer número: ");
            double num1 = Convert.ToDouble(Console.ReadLine());
            Console.Write("Ingrese el segundo número: ");
            double num2 = Convert.ToDouble(Console.ReadLine());
            double resultado = num1 * num2;
            Console.WriteLine("El resultado de la multiplicación es: " + resultado);
        }
        static void Dividir()
        {
            Console.Write("Ingrese el primer número: ");
            double num1 = Convert.ToDouble(Console.ReadLine());
            Console.Write("Ingrese el segundo número: ");
            double num2 = Convert.ToDouble(Console.ReadLine());
            if (num2 != 0)
            {
                double resultado = num1 / num2;
                Console.WriteLine("El resultado de la división es: " + resultado);
            }
            else
            {
                Console.WriteLine("Error: No se puede dividir por cero.");
            }
        }
    }
}