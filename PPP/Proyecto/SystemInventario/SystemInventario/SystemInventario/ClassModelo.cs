using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SystemInventario
{
    internal class ClassModelo
    {
        public int ModeloID { get; set; }
        public int MarcaID { get; set; }
        public string Nombre { get; set; }

        public ClassModelo() { }

        public ClassModelo(int modeloID, int marcaID, string nombre)
        {
            ModeloID = modeloID;
            MarcaID = marcaID;
            Nombre = nombre;
        }
    }
}
