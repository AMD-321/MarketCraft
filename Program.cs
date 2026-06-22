using System;
using System.Collections.Generic;

namespace MarketCraft
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<ItemMercado> items = new List<ItemMercado>();

            items.Add(new Pocion("Poción de Vida", 150m, 6));

            items.Add(new MineralRaro(
                "Cristal de Éter",
                500m,
                3,
                1.5m));

            Console.WriteLine("Mercado MarketCraft");
            Console.WriteLine("");

            foreach (ItemMercado item in items)
            {
                Console.WriteLine(item.CotizarVenta(10));
            }

            Console.WriteLine("");
            Console.WriteLine("Fin de la simulación");

            Console.ReadKey();
        }
    }
}