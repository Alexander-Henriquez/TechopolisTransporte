using System;
using System.Collections.Generic;
using System.Linq;
using TechopolisTransporte.Models;

namespace TechopolisTransporte.Services
{
    public class GrafoTransporte
    {
        private readonly Dictionary<string, List<Ruta>> adyacencias;

        public GrafoTransporte()
        {
            adyacencias = new Dictionary<string, List<Ruta>>(StringComparer.OrdinalIgnoreCase);
        }

        public void AgregarEstacion(string nombre)
        {
            if (!adyacencias.ContainsKey(nombre))
            {
                adyacencias[nombre] = new List<Ruta>();
            }
        }

        public void AgregarRuta(string origen, string destino, int tiempo)
        {
            AgregarEstacion(origen);
            AgregarEstacion(destino);

            adyacencias[origen].Add(new Ruta(origen, destino, tiempo));
            adyacencias[destino].Add(new Ruta(destino, origen, tiempo));
        }

        public List<string> ObtenerEstaciones()
        {
            return adyacencias.Keys.OrderBy(e => e).ToList();
        }

        public List<Ruta> ObtenerRutas()
        {
            List<Ruta> rutas = new List<Ruta>();
            HashSet<string> rutasAgregadas = new HashSet<string>();

            foreach (var origen in adyacencias.Keys)
            {
                foreach (var ruta in adyacencias[origen])
                {
                    string clave;

                    if (string.Compare(origen, ruta.Destino, StringComparison.OrdinalIgnoreCase) < 0)
                    {
                        clave = origen + "|" + ruta.Destino;
                    }
                    else
                    {
                        clave = ruta.Destino + "|" + origen;
                    }

                    if (!rutasAgregadas.Contains(clave))
                    {
                        rutasAgregadas.Add(clave);
                        rutas.Add(new Ruta(origen, ruta.Destino, ruta.Tiempo));
                    }
                }
            }

            return rutas;
        }

        public bool ActualizarPesoRuta(string origen, string destino, int nuevoTiempo)
        {
            bool actualizado = false;

            if (adyacencias.ContainsKey(origen))
            {
                foreach (var ruta in adyacencias[origen])
                {
                    if (ruta.Destino.Equals(destino, StringComparison.OrdinalIgnoreCase))
                    {
                        ruta.Tiempo = nuevoTiempo;
                        actualizado = true;
                    }
                }
            }

            if (adyacencias.ContainsKey(destino))
            {
                foreach (var ruta in adyacencias[destino])
                {
                    if (ruta.Destino.Equals(origen, StringComparison.OrdinalIgnoreCase))
                    {
                        ruta.Tiempo = nuevoTiempo;
                        actualizado = true;
                    }
                }
            }

            return actualizado;
        }

        public List<string> BFS(string origen)
        {
            List<string> resultado = new List<string>();

            if (!adyacencias.ContainsKey(origen))
            {
                return resultado;
            }

            HashSet<string> visitados = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            Queue<string> cola = new Queue<string>();

            visitados.Add(origen);
            cola.Enqueue(origen);

            while (cola.Count > 0)
            {
                string actual = cola.Dequeue();
                resultado.Add(actual);

                var vecinos = adyacencias[actual]
                    .Select(r => r.Destino)
                    .OrderBy(nombre => nombre)
                    .ToList();

                foreach (var vecino in vecinos)
                {
                    if (!visitados.Contains(vecino))
                    {
                        visitados.Add(vecino);
                        cola.Enqueue(vecino);
                    }
                }
            }

            return resultado;
        }

        public List<string> DFS(string origen)
        {
            List<string> resultado = new List<string>();

            if (!adyacencias.ContainsKey(origen))
            {
                return resultado;
            }

            HashSet<string> visitados = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            Stack<string> pila = new Stack<string>();

            pila.Push(origen);

            while (pila.Count > 0)
            {
                string actual = pila.Pop();

                if (visitados.Contains(actual))
                {
                    continue;
                }

                visitados.Add(actual);
                resultado.Add(actual);

                var vecinos = adyacencias[actual]
                    .Select(r => r.Destino)
                    .OrderByDescending(nombre => nombre)
                    .ToList();

                foreach (var vecino in vecinos)
                {
                    if (!visitados.Contains(vecino))
                    {
                        pila.Push(vecino);
                    }
                }
            }

            return resultado;
        }

        public ResultadoRuta RutaMasCorta(string origen, string destino)
        {
            ResultadoRuta resultado = new ResultadoRuta();

            if (!adyacencias.ContainsKey(origen) || !adyacencias.ContainsKey(destino))
            {
                resultado.Encontrado = false;
                return resultado;
            }

            Dictionary<string, int> distancias = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            Dictionary<string, string?> anteriores = new Dictionary<string, string?>(StringComparer.OrdinalIgnoreCase);
            HashSet<string> pendientes = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            foreach (var estacion in ObtenerEstaciones())
            {
                distancias[estacion] = int.MaxValue;
                anteriores[estacion] = null;
                pendientes.Add(estacion);
            }

            distancias[origen] = 0;

            while (pendientes.Count > 0)
            {
                string? actual = null;
                int menorDistancia = int.MaxValue;

                foreach (var estacion in pendientes)
                {
                    if (distancias[estacion] < menorDistancia)
                    {
                        menorDistancia = distancias[estacion];
                        actual = estacion;
                    }
                }

                if (actual == null)
                {
                    break;
                }

                pendientes.Remove(actual);

                if (actual.Equals(destino, StringComparison.OrdinalIgnoreCase))
                {
                    break;
                }

                foreach (var ruta in adyacencias[actual])
                {
                    if (!pendientes.Contains(ruta.Destino))
                    {
                        continue;
                    }

                    if (distancias[actual] == int.MaxValue)
                    {
                        continue;
                    }

                    int nuevaDistancia = distancias[actual] + ruta.Tiempo;

                    if (nuevaDistancia < distancias[ruta.Destino])
                    {
                        distancias[ruta.Destino] = nuevaDistancia;
                        anteriores[ruta.Destino] = actual;
                    }
                }
            }

            if (distancias[destino] == int.MaxValue)
            {
                resultado.Encontrado = false;
                return resultado;
            }

            List<string> camino = new List<string>();
            string? paso = destino;

            while (paso != null)
            {
                camino.Insert(0, paso);
                paso = anteriores[paso];
            }

            resultado.Encontrado = true;
            resultado.Camino = camino;
            resultado.TiempoTotal = distancias[destino];

            return resultado;
        }
    }
}