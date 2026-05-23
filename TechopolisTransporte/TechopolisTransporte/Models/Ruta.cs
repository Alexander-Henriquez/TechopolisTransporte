using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TechopolisTransporte.Models
{
    public class Ruta
    {
        public string Origen { get; set; }
        public string Destino { get; set; }
        public int Tiempo { get; set; }

        public Ruta(string origen, string destino, int tiempo)
        {
            Origen = origen;
            Destino = destino;
            Tiempo = tiempo;
        }
    }
}