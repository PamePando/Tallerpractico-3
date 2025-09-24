using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TallerPractico_3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Elaborar un algoritmo que que pida las notas de n
            // alumnos y muestre cuántos de ellos obtuvieron menos
            //de 12 y que muestre el mayor y el menor puntaje
            //obtenido 

            int N, contadorMenor12 = 0;
            int nota, mayor, menor;

            Console.Write("Ingrese la cantidad de alumnos: ");
            N = int.Parse(Console.ReadLine());

            // Leer la primera nota para inicializar mayor y menor
            Console.Write("Ingrese la nota del alumno 1: ");
            nota = int.Parse(Console.ReadLine());

            mayor = nota;
            menor = nota;
            if (nota < 12)
            {
                contadorMenor12++;
            }
            // Leer las notas restantes
            for (int i = 2; i <= N; i++)
            {
                Console.Write("Ingrese la nota del alumno " + i + ": ");
                nota = int.Parse(Console.ReadLine());
                if (nota < 12)
                {
                    contadorMenor12++;
                }
                if (nota > mayor)
                {
                    mayor = nota;
                }
                if (nota < menor)
                {
                    menor = nota;
                }

            } //Resultados
            Console.WriteLine("\nRESULTADOS:");
            Console.WriteLine("Cantidad de alumnos con nota menor a 12: " + contadorMenor12);
            Console.WriteLine("La nota mayor es: " + mayor);
            Console.WriteLine("La nota menor es: " + menor);
            Console.ReadKey();
        }
    }
}
