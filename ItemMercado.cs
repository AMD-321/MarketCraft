using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MarketCraft
{
    public class ItemMercado
    {
        private string _nombre;

        public string Nombre
        {
            get { return _nombre; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    _nombre = "Item sin nombre";
                }
                else
                {
                    _nombre = value;
                }
            }
        }

        public decimal PrecioBase { get; set; }

        public int Stock { get; set; }

        public ItemMercado(string nombre, decimal precioBase, int stock)
        {
            Nombre = nombre;
            PrecioBase = precioBase;
            Stock = stock;
        }

        public virtual string CotizarVenta(int cantidad)
        {
            decimal total = PrecioBase * cantidad;

            return $"La compra de {cantidad} unidades de {Nombre} cuesta ${total}.";
        }
    }
}