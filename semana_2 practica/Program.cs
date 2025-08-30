using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace semana_2_practica
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("VENTA DE JUGOS ");
            Console.WriteLine("1. Naranja ");
            Console.WriteLine("2. Fresas ");
            Console.WriteLine("3. Lucuma ");
            Console.WriteLine("4. Papaya ");
            Console.WriteLine("5. Surtido ");
            Console.WriteLine("6. Piña ");
            Console.Write("Eliga el # que sea adquirir: ");
            int opcion = int.Parse(Console.ReadLine());

            Console.WriteLine("1. Large ");
            Console.WriteLine("2. Medium ");
            Console.WriteLine("3. Small ");
            Console.Write("Eliga el # que sea adquirir: ");

            int tamaño = int.Parse(Console.ReadLine());
            double precio = 0.0;

            switch (opcion)
            {
                case 1:
                    if (tamaño == 1) precio = 15;
                    else if (tamaño == 2) precio = 12;
                    else precio = 10.50;
                    break;
                case 2:
                    if (tamaño == 1) precio = 17;
                    else if (tamaño == 2) precio = 13.70;
                    else precio = 11.50;
                    break;
                case 3:
                    if (tamaño == 1) precio = 14.20;
                    else if (tamaño == 2) precio = 11.50;
                    else precio = 9.70;
                    break;
                case 4:
                    if (tamaño == 1) precio = 10;
                    else if (tamaño == 2) precio = 8.50;
                    else precio = 6.50;
                    break;
                case 5:
                    if (tamaño == 1) precio = 20;
                    else if (tamaño == 2) precio = 17;
                    else precio = 15;
                    break;
                default:
                case 6:
                    if (tamaño == 1) precio = 11.50;
                    else if (tamaño == 2) precio = 9.40;
                    else precio = 7.20;
                    break;

            }
            Console.WriteLine("Elige el metodo de pago: ");
            Console.WriteLine("1. Efectivo ");
            Console.WriteLine("2. tarjeta ");
            int pago = int.Parse(Console.ReadLine());
            double TotalaPagar = 0.0;
            if (pago == 1) TotalaPagar = 0.92 * precio;
            else TotalaPagar = 1.07 * precio;
            Console.WriteLine("Ud Pagara: " + TotalaPagar);
            Console.ReadKey(); 


        }
    }
}
