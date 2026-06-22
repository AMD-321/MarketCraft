using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MarketCraft
{
    public class MineralRaro : ItemMercado
    {
        public decimal FactorEscasez { get; set; }

        public MineralRaro(string nombre, decimal precioBase, int stock, decimal factorEscasez)
            : base(nombre, precioBase, stock)
        {
            FactorEscasez = factorEscasez;
        }

        public override string CotizarVenta(int cantidad)
        {
            int cantidadVendida = cantidad;

            if (cantidad > Stock)
            {
                cantidadVendida = Stock;
            }

            decimal precioUnitario = PrecioBase;

            bool precioInflado = false;

            if (Stock < 5)
            {
                precioUnitario *= FactorEscasez;
                precioInflado = true;
            }

            decimal total = precioUnitario * cantidadVendida;

            Stock -= cantidadVendida;

            string mensaje = $"Venta realizada: {cantidadVendida} unidades de {Nombre}. Total: ${total}. Stock restante: {Stock}.";

            if (precioInflado)
            {
                mensaje += " ¡Precio inflado por alta demanda!";
            }

            return mensaje;
        }
    }
}