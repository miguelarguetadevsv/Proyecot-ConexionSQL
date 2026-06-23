using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SystemInventario
{
    internal class ClassProveedor
    {
        public int ProveedorID { get; set; }
        public string Nombre { get; set; }
        public string Contacto { get; set; }

        public ClassProveedor() { }

        public ClassProveedor(int proveedorID, string nombre, string contacto)
        {
            ProveedorID = proveedorID;
            Nombre = nombre;
            Contacto = contacto;
        }
    }
}
