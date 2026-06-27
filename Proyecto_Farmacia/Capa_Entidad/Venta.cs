using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto_Farmacia.Capa_Entidad
{
   
        public class Venta
        {
            public int IdVenta { get; set; }

            public int IdCliente { get; set; }

            public DateTime Fecha { get; set; }

            public decimal Total { get; set; }
        }
    
}
