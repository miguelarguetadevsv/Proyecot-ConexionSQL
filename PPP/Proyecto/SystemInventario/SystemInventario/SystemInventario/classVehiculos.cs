using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SystemInventario
{
    internal class classVehiculos
    {
        public int VehiculoID { get; set; }
        public int MarcaID { get; set; }
        public int Modelo { get; set; }
        public int Año { get; set; }
        public string Estado { get; set; }
        public string Trasmision { get; set; }
        public decimal Precio { get; set; }
        public string Color { get; set; }
        public string Caracteristicas_Adicionales { get; set; }


        public classVehiculos() { }

        public classVehiculos(int productoId, int MarcaID, int Modelo, int Año, string Estado,
            string Trasmision, decimal Precio, string Color, string Caracteristicas_Adicionales)
        {
            this.VehiculoID = VehiculoID;
            this.MarcaID = MarcaID;
            this.Modelo = Modelo;
            this.Año = Año;
            this.Estado = Estado;
            this.Trasmision = Trasmision;
            this.Precio = Precio;
            this.Color = Color;
            this.Caracteristicas_Adicionales = Caracteristicas_Adicionales;

        }


    }
}
