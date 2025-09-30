using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Importar_datos.Clases
{
    internal class Afiliados
    {
        public int ID { get; set; }
        public string Estado { get; set; }
        public string Municipio { get; set; }
        public string Nombre { get; set; }
        public DateTime FechaAfiliacion { get; set; }
        public string Estatus { get; set; }
    }
}
