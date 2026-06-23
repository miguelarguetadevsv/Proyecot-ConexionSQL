using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SystemInventario
{
    internal class ClassMarca
    {
        public int MarcaID { get; set; }
        public string Nombre { get; set; }

        public ClassMarca() { }

        public ClassMarca(int marcaID, string nombre)
        {
            MarcaID = marcaID;
            Nombre = nombre;
        }
    }
}
