using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Drawing;

namespace Proyecto_Grafos_Estructura_de_Datos
{
    /// <summary>
    /// Carrera Universitaria: Ingeniería Informática
    /// Curso: Estructura de Datos (INFO-105)
    /// Profesor: Alexander Benjamin Curling
    /// Proyecto III: Sistemas de Rutas Inteligentes en una Ciudad Simulada
    /// Estudiantes: José Pablo Muñoz Zúñiga, Michael Steven Mora Ceas, Eddy Josue Guadamuz Gonzalez
    /// </summary>

    /// <summary>
    /// Representa un grafo no dirigido ponderado con funcionalidades avanzadas de rutas.
    /// Permite cálculo de rutas más cortas, matrices de alcance y representación gráfica.
    /// Documentación nivel senior ultra avanzado.
    /// </summary>
    public class Grafo
    {
        /// <summary>Número total de nodos del grafo.</summary>
        private readonly int nodos;

        /// <summary>Matriz de adyacencia que almacena pesos de aristas.</summary>
        private readonly int[,] matriz;

        /// <summary>Mapa de nombres de nodos a índices de la matriz de adyacencia.</summary>
        private readonly Dictionary<string, int> nombreAIndice;

        /// <summary>Mapa de índices a nombres de nodos.</summary>
        private readonly Dictionary<int, string> indiceANombre;

        /// <summary>Mapa de coordenadas gráficas para cada nodo.</summary>
        private readonly Dictionary<string, PointF> coordenadas;

        /// <summary>Lista de todas las aristas con origen, destino y peso.</summary>
        private readonly List<(string origen, string destino, int peso)> aristas;

        /// <summary>
        /// Inicializa un grafo con una cantidad específica de nodos.
        /// </summary>
        /// <param name="cantidadNodos">Cantidad de nodos del grafo.</param>
        public Grafo(int cantidadNodos)
        {
            nodos = cantidadNodos;
            matriz = new int[nodos, nodos];
            nombreAIndice = new Dictionary<string, int>();
            indiceANombre = new Dictionary<int, string>();
            coordenadas = new Dictionary<string, PointF>();
            aristas = new List<(string, string, int)>();
        }

        /// <summary>Asigna un nombre a un nodo dado su índice en la matriz.</summary>
        /// <param name="indice">Índice del nodo.</param>
        /// <param name="nombre">Nombre a asignar.</param>
        public void AsignarNombre(int indice, string nombre)
        {
            nombreAIndice[nombre] = indice;
            indiceANombre[indice] = nombre;
        }

        /// <summary>Asigna coordenadas gráficas a un nodo para su representación visual.</summary>
        /// <param name="nombre">Nombre del nodo.</param>
        /// <param name="p">Coordenada gráfica.</param>
        public void AsignarCoordenada(string nombre, PointF p) => coordenadas[nombre] = p;

        /// <summary>Obtiene la coordenada gráfica de un nodo dado su nombre.</summary>
        public PointF ObtenerCoordenada(string nombre) => coordenadas[nombre];

        /// <summary>Agrega una arista ponderada entre dos nodos (no dirigida).</summary>
        public void AgregarArista(string origen, string destino, int peso)
        {
            int i = nombreAIndice[origen];
            int j = nombreAIndice[destino];
            matriz[i, j] = peso;
            matriz[j, i] = peso;
            aristas.Add((origen, destino, peso));
        }

        /// <summary>Devuelve la lista completa de aristas con sus pesos.</summary>
        public List<(string origen, string destino, int peso)> ObtenerAristas() => aristas;

        /// <summary>Obtiene el diccionario de nombres a índices.</summary>
        public Dictionary<string, int> NombreAIndice() => nombreAIndice;

        /// <summary>Obtiene la lista de nombres de todos los nodos.</summary>
        public List<string> ObtenerNombres() => indiceANombre.Values.ToList();

        #region Dijkstra

        /// <summary>
        /// Calcula la ruta más corta entre dos nodos usando el algoritmo de Dijkstra.
        /// </summary>
        /// <param name="origenNombre">Nodo de origen.</param>
        /// <param name="destinoNombre">Nodo de destino.</param>
        /// <returns>Lista de nombres de nodos en la ruta más corta, vacía si no hay camino.</returns>
        public List<string> DijkstraRuta(string origenNombre, string destinoNombre)
        {
            int origen = nombreAIndice[origenNombre];
            int destino = nombreAIndice[destinoNombre];

            int[] dist = new int[nodos];
            int[] prev = new int[nodos];
            bool[] vis = new bool[nodos];

            for (int i = 0; i < nodos; i++)
            {
                dist[i] = int.MaxValue;
                prev[i] = -1;
                vis[i] = false;
            }

            dist[origen] = 0;

            for (int iter = 0; iter < nodos - 1; iter++)
            {
                int u = MinDist(dist, vis);
                if (u == -1) break;
                vis[u] = true;

                for (int v = 0; v < nodos; v++)
                {
                    if (!vis[v] && matriz[u, v] > 0)
                    {
                        long alt = (long)dist[u] + matriz[u, v];
                        if (alt < dist[v])
                        {
                            dist[v] = (int)alt;
                            prev[v] = u;
                        }
                    }
                }
            }

            if (dist[destino] == int.MaxValue) return new List<string>();

            Stack<int> stack = new Stack<int>();
            for (int cur = destino; cur != -1; cur = prev[cur]) stack.Push(cur);

            return stack.Select(i => indiceANombre[i]).ToList();
        }

        /// <summary>
        /// Genera un texto explicativo de la ruta más corta calculada por Dijkstra,
        /// incluyendo distancia total y recorrido paso a paso.
        /// </summary>
        public string DijkstraTexto(string origenNombre, string destinoNombre)
        {
            var ruta = DijkstraRuta(origenNombre, destinoNombre);
            if (ruta.Count == 0) return "No existe camino entre los lugares seleccionados.";

            int total = 0;
            for (int i = 0; i < ruta.Count - 1; i++)
                total += matriz[nombreAIndice[ruta[i]], nombreAIndice[ruta[i + 1]]];

            return $"Ruta más corta entre {origenNombre} y {destinoNombre}:\r\nDistancia total: {total}\r\nRuta: {string.Join(" → ", ruta)}";
        }

        /// <summary>
        /// Encuentra el nodo no visitado con la distancia mínima actual.
        /// Función auxiliar interna para Dijkstra.
        /// </summary>
        private int MinDist(int[] dist, bool[] vis)
        {
            int min = int.MaxValue, idx = -1;
            for (int i = 0; i < nodos; i++)
                if (!vis[i] && dist[i] < min)
                {
                    min = dist[i];
                    idx = i;
                }
            return idx;
        }

        #endregion

        #region Floyd-Warshall

        /// <summary>
        /// Calcula todas las rutas más cortas entre todos los nodos usando Floyd-Warshall.
        /// Devuelve un texto detallado con cada par de nodos y la distancia mínima.
        /// </summary>
        public string FloydTexto()
        {
            int[,] dist = new int[nodos, nodos];
            int[,] next = new int[nodos, nodos];

            for (int i = 0; i < nodos; i++)
                for (int j = 0; j < nodos; j++)
                {
                    dist[i, j] = (i == j) ? 0 : (matriz[i, j] > 0 ? matriz[i, j] : int.MaxValue);
                    next[i, j] = matriz[i, j] > 0 ? j : -1;
                }

            for (int k = 0; k < nodos; k++)
                for (int i = 0; i < nodos; i++)
                {
                    if (dist[i, k] == int.MaxValue) continue;
                    for (int j = 0; j < nodos; j++)
                    {
                        if (dist[k, j] == int.MaxValue) continue;
                        long alt = (long)dist[i, k] + dist[k, j];
                        if (alt < dist[i, j])
                        {
                            dist[i, j] = (int)alt;
                            next[i, j] = next[i, k];
                        }
                    }
                }

            var sb = new StringBuilder();
            sb.AppendLine("Rutas más cortas (Floyd–Warshall):");
            for (int i = 0; i < nodos; i++)
                for (int j = 0; j < nodos; j++)
                    if (i != j && next[i, j] != -1)
                        sb.AppendLine($"{indiceANombre[i]} → {indiceANombre[j]} = {dist[i, j]}");

            return sb.ToString();
        }

        #endregion

        #region Warshall

        /// <summary>
        /// Calcula la matriz de alcance entre todos los nodos (existencia de camino),
        /// representando con '1' si hay camino y '0' si no existe.
        /// </summary>
        public string WarshallTexto()
        {
            bool[,] alc = new bool[nodos, nodos];

            for (int i = 0; i < nodos; i++)
                for (int j = 0; j < nodos; j++)
                    alc[i, j] = matriz[i, j] > 0;

            for (int k = 0; k < nodos; k++)
                for (int i = 0; i < nodos; i++)
                    for (int j = 0; j < nodos; j++)
                        alc[i, j] = alc[i, j] || (alc[i, k] && alc[k, j]);

            var sb = new StringBuilder();
            sb.AppendLine("Matriz de alcance (Warshall):");
            for (int i = 0; i < nodos; i++)
            {
                for (int j = 0; j < nodos; j++)
                    sb.Append(alc[i, j] ? "1 " : "0 ");
                sb.AppendLine();
            }
            return sb.ToString();
        }

        #endregion
    }
}
