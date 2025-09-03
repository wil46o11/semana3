using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace semana._3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //crear un algoritmo para solicitar el
            //nombre , edad ,y que lo muestre
            //ENTRADA (declarar variables)

            int edad;  //edad   = 18 
            string nombre;  //nombre= julio florezs dias 
            int anionacimiento;
            //PROCESO (logica)
            Console.WriteLine("ingrese sus nombres: ");//mostrar psint, imprimir mensaje 
            nombre = Console.ReadLine();//leer la consola 
            Console.WriteLine("ingrese su edad; ");
            edad= int.Parse(Console.ReadLine());
            anionacimiento = 2025 - edad;//2000 = 2025 - 25

            //SALIDA (mostrar el resultado)
            Console.WriteLine("Bienvenido!");
            Console.WriteLine(nombre + " c0n edad: " + edad + "años");//concatencion (+)
            Console.WriteLine(anionacimiento);

            
        }
    }
}
