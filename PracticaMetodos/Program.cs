using System;
using System.Runtime.CompilerServices;

namespace Practica_Metodos
{
    class Program
    {
        static void Main(string[] args)
        {
            Random numero = new Random();
            int numeroAleatorio = numero.Next(1, 100);
            int intentos = 0;
            bool adivinado = false;
            Console.WriteLine("¡Bienvenido al juego de adivinanza de números!");
            while (!adivinado)
            {
                Console.WriteLine("ingresa un numero del 1 al 100");
                int entrada = Convert.ToInt32(Console.ReadLine());
                intentos++;
                if (entrada < numeroAleatorio)
                {
                    Console.WriteLine("El numero es mayor");
                }
                else if (entrada > numeroAleatorio)     
                {
                    Console.WriteLine("El numero es menor");

                }
                else { 
                    adivinado = true;
                    Console.WriteLine($"¡Felicidades! Has adivinado el número {numeroAleatorio} en {intentos} intentos.");
                }
            }





        }
    }
}


