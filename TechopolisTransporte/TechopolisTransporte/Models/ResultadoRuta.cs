using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace TechopolisTransporte.Models
{
    public class ResultadoRuta
    {
        public bool Encontrado { get; set; }
        public List<string> Camino { get; set; }
        public int TiempoTotal { get; set; }

        public ResultadoRuta()
        {
            Camino = new List<string>();
        }
    }
}
