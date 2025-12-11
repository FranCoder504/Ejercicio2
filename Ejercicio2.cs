using System;
using System.Collections.Generic;


namespace Ejercicio2
{
    public class Program
    {
        public static void Main(string[] args)
        {
            List<string> names = new List<string>();
            string inputName;

            //Ingreso de nombres
            Console.WriteLine("Ingresa un nombre (Para finalizar escribe 'fin'):  ");
            while ((inputName = Console.ReadLine()) != "fin")
            {
                if (!string.IsNullOrWhiteSpace(inputName))
                    names.Add(inputName);
            }

            //BUSQUEDA DE NOMBRE
            Console.Write("Ingresa un nombre para buscar: ");
            string nombreBuscado = Console.ReadLine();

            if (names.Contains(nombreBuscado))
                Console.WriteLine($"El nombre '{nombreBuscado}' existe en la lista.");
            else
                Console.WriteLine($"El nombre '{nombreBuscado}' no se encuentra en la lista.");
        }
    }
}
