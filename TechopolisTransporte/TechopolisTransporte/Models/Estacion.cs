using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TechopolisTransporte.Models
{
    public class Estacion
    {
        public string Nombre { get; set; }

        public Estacion(string nombre)
        {
            Nombre = nombre;
        }

        public override string ToString()
        {
            return Nombre;
        }
    }
}