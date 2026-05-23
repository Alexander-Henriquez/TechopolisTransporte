using TechopolisTransporte.Services;

namespace TechopolisTransporte.Data
{
    public static class DatosIniciales
    {
        public static GrafoTransporte CrearGrafo()
        {
            GrafoTransporte grafo = new GrafoTransporte();

            grafo.AgregarRuta("Terminal Central", "Universidad", 8);
            grafo.AgregarRuta("Terminal Central", "Mercado Norte", 6);
            grafo.AgregarRuta("Mercado Norte", "Hospital General", 7);
            grafo.AgregarRuta("Hospital General", "Parque Industrial", 12);
            grafo.AgregarRuta("Universidad", "Biblioteca Municipal", 5);
            grafo.AgregarRuta("Biblioteca Municipal", "Centro Comercial", 9);
            grafo.AgregarRuta("Centro Comercial", "Estadio Municipal", 4);
            grafo.AgregarRuta("Estadio Municipal", "Parque Industrial", 10);
            grafo.AgregarRuta("Universidad", "Estadio Municipal", 15);
            grafo.AgregarRuta("Mercado Norte", "Aeropuerto", 20);
            grafo.AgregarRuta("Aeropuerto", "Zona Residencial", 14);
            grafo.AgregarRuta("Zona Residencial", "Centro Comercial", 11);
            grafo.AgregarRuta("Biblioteca Municipal", "Hospital General", 13);

            return grafo;
        }
    }
}