using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SystemInventario
{
    internal class ClassMantenimiento
    {
        public int MantenimientoID { get; set; }
        public int VehiculoID { get; set; }
        public DateTime FechaMantenimiento { get; set; }
        public string Descripcion { get; set; }
        public int UsuarioID { get; set; }

        public ClassMantenimiento() { }

        public ClassMantenimiento(int mantenimientoID, int vehiculoID, DateTime fechaMantenimiento, string descripcion, int usuarioID)
        {
            this.MantenimientoID = mantenimientoID;
            this.VehiculoID = vehiculoID;
            this.FechaMantenimiento = fechaMantenimiento;
            this.Descripcion = descripcion;
            this.UsuarioID = usuarioID;
        }
    }
}
