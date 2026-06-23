using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SystemInventario
{
    internal class ClassCliente
    {
        public int ClienteID { get; set; }
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public string Email { get; set; }
        public string Telefono { get; set; }

        public ClassCliente() { }

        public ClassCliente(int clienteID, string nombre, string apellido, string email, string telefono)
        {
            this.ClienteID = clienteID;
            this.Nombre = nombre;
            this.Apellido = apellido;
            this.Email = email;
            this.Telefono = telefono;
        }
    }
}
