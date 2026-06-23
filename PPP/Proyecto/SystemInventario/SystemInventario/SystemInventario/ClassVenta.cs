using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SystemInventario
{
    internal class ClassVenta
    {
        public int VentaID { get; set; }
        public int VehiculoID { get; set; }
        public int ClienteID { get; set; }
        public DateTime FechaVenta { get; set; }
        public decimal PrecioVenta { get; set; }
        public int UsuarioID { get; set; }

        public ClassVenta() { }

        public ClassVenta(int ventaID, int vehiculoID, int clienteID, DateTime fechaVenta, decimal precioVenta, int usuarioID)
        {
            this.VentaID = ventaID;
            this.VehiculoID = vehiculoID;
            this.ClienteID = clienteID;
            this.FechaVenta = fechaVenta;
            this.PrecioVenta = precioVenta;
            this.UsuarioID = usuarioID;
        }
    }
}
