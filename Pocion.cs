using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MarketCraft
{
    public class Pocion : ItemMercado
    {
        public Pocion(string nombre, decimal precioBase, int stock)
            : base(nombre, precioBase, stock)
        {
        }

        public override string CotizarVenta(int cantidad)
        {
            int cantidadVendida = cantidad;

            if (cantidad > Stock)
            {
                cantidadVendida = Stock;
            }

            decimal total = cantidadVendida * PrecioBase;

            Stock -= cantidadVendida;

            if (cantidadVendida < cantidad)
            {
                return $"Stock insuficiente de {Nombre}. Solo hay {cantidadVendida} unidades disponibles. Total: ${total}.";
            }

            return $"Venta realizada: {cantidadVendida} unidades de {Nombre}. Total: ${total}. Stock restante: {Stock}.";
        }
    }
}