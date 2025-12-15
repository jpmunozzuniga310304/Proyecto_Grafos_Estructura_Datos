using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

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
    /// Formulario principal del Sistema de Rutas Inteligentes.
    /// Gestiona la interacción con el usuario, selección de nodos,
    /// cálculo de rutas mediante algoritmos Dijkstra, Floyd-Warshall y Warshall,
    /// y la visualización animada del grafo sobre un mapa de la ciudad.
    /// </summary>
    public partial class Form1 : Form
    {
        /// <summary>Instancia central del grafo que contiene nodos, aristas y sus posiciones.</summary>
        private Grafo grafo;

        /// <summary>Bitmap base del mapa de la ciudad utilizado como fondo.</summary>
        private Bitmap mapaOriginal;

        /// <summary>Diccionario de coordenadas gráficas para cada nodo del grafo.</summary>
        private Dictionary<string, PointF> posiciones;

        /// <summary>Timer que controla la animación de la ruta seleccionada.</summary>
        private Timer animTimer;

        /// <summary>Lista de puntos escalados representando la ruta animada sobre el PictureBox.</summary>
        private List<PointF> rutaAnimada;

        /// <summary>Índice del punto actual en la animación de la ruta.</summary>
        private int animIndex;

        /// <summary>Nombre del nodo actualmente seleccionado como origen.</summary>
        private string origenSel;

        /// <summary>Nombre del nodo actualmente seleccionado como destino.</summary>
        private string destinoSel;

        /// <summary>
        /// Constructor principal que inicializa componentes, grafo, posiciones, combos y mapa.
        /// Configura el timer para animaciones de rutas.
        /// </summary>
        public Form1()
        {
            InitializeComponent();

            grafo = new Grafo(20);
            InicializarNombres();
            InicializarAristas();
            InicializarPosiciones();
            CargarComboLugares();
            CargarMapa();

            animTimer = new Timer { Interval = 500 };
            animTimer.Tick += AnimTimer_Tick;

            DibujarGrafo();
        }

        #region Inicialización del Grafo y Posiciones
        /// <summary>Asigna nombres representativos a cada nodo del grafo.</summary>
        private void InicializarNombres()
        {
            string[] nombres = {
                "Rodriguez", "Pérez", "Morales", "Herrera", "López1", "López2", "López3", "Jiménez",
                "Parque Norte", "Parque Sur", "Parque Central", "Parque Este",
                "UPI", "UNA",
                "Clínica1", "Clínica2",
                "Iglesia",
                "Centro Comercial Este", "Centro Comercial Sur", "Centro Comercial Oeste"
            };

            for (int i = 0; i < nombres.Length; i++)
                grafo.AsignarNombre(i, nombres[i]);
        }

        /// <summary>Define las aristas y sus pesos entre nodos del grafo.</summary>
        private void InicializarAristas()
        {
            grafo.AgregarArista("Rodriguez", "Parque Norte", 5);
            grafo.AgregarArista("Rodriguez", "UPI", 4);
            grafo.AgregarArista("Pérez", "Parque Norte", 3);
            grafo.AgregarArista("Morales", "Parque Central", 6);
            grafo.AgregarArista("Herrera", "Clínica1", 5);
            grafo.AgregarArista("López1", "Centro Comercial Este", 4);
            grafo.AgregarArista("López2", "Centro Comercial Sur", 5);
            grafo.AgregarArista("López3", "Centro Comercial Oeste", 6);
            grafo.AgregarArista("Jiménez", "Parque Sur", 4);
            grafo.AgregarArista("Parque Norte", "Parque Central", 3);
            grafo.AgregarArista("Parque Sur", "Parque Central", 4);
            grafo.AgregarArista("UPI", "UNA", 2);
            grafo.AgregarArista("Clínica1", "Clínica2", 5);
            grafo.AgregarArista("Iglesia", "Parque Este", 6);
        }

        /// <summary>Asigna coordenadas gráficas para cada nodo y las registra en el grafo.</summary>
        private void InicializarPosiciones()
        {
            posiciones = new Dictionary<string, PointF>
            {
                ["Rodriguez"] = new PointF(50, 50),
                ["Pérez"] = new PointF(200, 80),
                ["Morales"] = new PointF(350, 50),
                ["Herrera"] = new PointF(500, 100),
                ["López1"] = new PointF(650, 50),
                ["López2"] = new PointF(750, 150),
                ["López3"] = new PointF(850, 50),
                ["Jiménez"] = new PointF(1000, 100),
                ["Parque Norte"] = new PointF(100, 200),
                ["Parque Sur"] = new PointF(100, 600),
                ["Parque Central"] = new PointF(500, 350),
                ["Parque Este"] = new PointF(800, 250),
                ["UPI"] = new PointF(250, 150),
                ["UNA"] = new PointF(350, 200),
                ["Clínica1"] = new PointF(600, 400),
                ["Clínica2"] = new PointF(700, 500),
                ["Iglesia"] = new PointF(900, 150),
                ["Centro Comercial Este"] = new PointF(650, 300),
                ["Centro Comercial Sur"] = new PointF(800, 500),
                ["Centro Comercial Oeste"] = new PointF(950, 600)
            };

            foreach (var kv in posiciones)
                grafo.AsignarCoordenada(kv.Key, kv.Value);
        }

        /// <summary>Carga los nombres de los nodos en los ComboBox de origen y destino.</summary>
        private void CargarComboLugares()
        {
            var lugares = posiciones.Keys.ToArray();
            comboOrigen.Items.AddRange(lugares);
            comboDestino.Items.AddRange(lugares);
            comboOrigen.SelectedIndex = 0;
            comboDestino.SelectedIndex = 1;
        }

        /// <summary>Carga la imagen de fondo del mapa o genera un bitmap blanco si no existe.</summary>
        private void CargarMapa()
        {
            string ruta = System.IO.Path.Combine(Application.StartupPath, "mapa.png");
            if (System.IO.File.Exists(ruta))
                mapaOriginal = new Bitmap(ruta);
            else
            {
                mapaOriginal = new Bitmap(1097, 745);
                using (Graphics g = Graphics.FromImage(mapaOriginal))
                    g.Clear(Color.White);
            }
        }
        #endregion

        #region Botones de Cálculo de Rutas
        /// <summary>Calcula y muestra la ruta más corta usando el algoritmo de Dijkstra.</summary>
        private void btnDijkstra_Click(object sender, EventArgs e)
        {
            origenSel = comboOrigen.SelectedItem?.ToString();
            destinoSel = comboDestino.SelectedItem?.ToString();
            if (string.IsNullOrWhiteSpace(origenSel) || string.IsNullOrWhiteSpace(destinoSel))
            {
                MessageBox.Show("Seleccione origen y destino.");
                return;
            }

            string res = grafo.DijkstraTexto(origenSel, destinoSel);
            textoResultados.Text = res;

            var ruta = ObtenerRutaDesdeTexto(res);
            IniciarAnimacion(ruta);
        }

        /// <summary>Muestra todas las rutas posibles usando el algoritmo de Floyd-Warshall.</summary>
        private void btnFloyd_Click(object sender, EventArgs e)
        {
            textoResultados.Text = grafo.FloydTexto();
            DibujarGrafo();
        }

        /// <summary>Muestra la matriz de alcance usando el algoritmo de Warshall.</summary>
        private void btnWarshall_Click(object sender, EventArgs e)
        {
            textoResultados.Text = grafo.WarshallTexto();
            DibujarGrafo();
        }
        #endregion

        #region Animación de Rutas
        /// <summary>Inicia la animación de la ruta seleccionada convirtiendo nodos a puntos escalados.</summary>
        private void IniciarAnimacion(List<string> ruta)
        {
            if (ruta == null || ruta.Count < 2) return;
            rutaAnimada = ruta.Select(n => Escalar(posiciones[n])).ToList();
            animIndex = 0;
            animTimer.Start();
        }

        /// <summary>Manejador de evento Tick del Timer para avanzar la animación de la ruta.</summary>
        private void AnimTimer_Tick(object sender, EventArgs e)
        {
            if (rutaAnimada == null || animIndex >= rutaAnimada.Count - 1) { animTimer.Stop(); return; }
            DibujarGrafo(rutaAnimada.Take(animIndex + 2).ToList());
            animIndex++;
        }
        #endregion

        #region Utilidades de Visualización
        /// <summary>Escala un punto de coordenadas del mapa al tamaño del PictureBox de visualización.</summary>
        private PointF Escalar(PointF p)
        {
            if (mapaOriginal == null) return p;
            float sx = (float)mapaRuta.Width / mapaOriginal.Width;
            float sy = (float)mapaRuta.Height / mapaOriginal.Height;
            return new PointF(p.X * sx, p.Y * sy);
        }

        /// <summary>Extrae una lista de nombres de nodos a partir de la cadena de texto generada por Dijkstra.</summary>
        private List<string> ObtenerRutaDesdeTexto(string t)
        {
            string linea = t.Split('\n').FirstOrDefault(l => l.Contains("Ruta:"));
            if (linea == null) return new List<string>();
            return linea.Replace("Ruta:", "").Trim().Split('→').Select(x => x.Trim()).ToList();
        }

        /// <summary>Permite seleccionar nodos de origen o destino haciendo clic sobre el mapa.</summary>
        private void mapaRuta_MouseClick(object sender, MouseEventArgs e)
        {
            foreach (var nodo in posiciones)
            {
                var puntoEsc = Escalar(nodo.Value);
                double dx = e.Location.X - puntoEsc.X;
                double dy = e.Location.Y - puntoEsc.Y;
                double dist = Math.Sqrt(dx * dx + dy * dy);
                if (dist < 15)
                {
                    if (string.IsNullOrEmpty(origenSel))
                    {
                        origenSel = nodo.Key;
                        comboOrigen.SelectedItem = nodo.Key;
                    }
                    else
                    {
                        destinoSel = nodo.Key;
                        comboDestino.SelectedItem = nodo.Key;
                    }
                    DibujarGrafo();
                    break;
                }
            }
        }

        /// <summary>Dibuja el grafo completo y opcionalmente resalta una ruta específica.</summary>
        private void DibujarGrafo(List<PointF> ruta = null)
        {
            Bitmap bmp = new Bitmap(mapaRuta.Width, mapaRuta.Height);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                g.Clear(Color.White);
                if (mapaOriginal != null) g.DrawImage(mapaOriginal, 0, 0, mapaRuta.Width, mapaRuta.Height);

                using (Pen p = new Pen(Color.LightGray, 2))
                    foreach (var a in grafo.ObtenerAristas())
                        g.DrawLine(p, Escalar(posiciones[a.origen]), Escalar(posiciones[a.destino]));

                if (ruta != null && ruta.Count > 1)
                {
                    using (Pen pr = new Pen(Color.Blue, 4))
                        for (int i = 0; i < ruta.Count - 1; i++)
                            g.DrawLine(pr, ruta[i], ruta[i + 1]);
                }

                foreach (var n in posiciones)
                {
                    PointF c = Escalar(n.Value);
                    float r = 10f;
                    g.FillEllipse(Brushes.White, c.X - r, c.Y - r, r * 2, r * 2);
                    g.DrawEllipse(Pens.Black, c.X - r, c.Y - r, r * 2, r * 2);
                    g.DrawString(n.Key, this.Font, Brushes.Black, c.X + 12, c.Y - 8);
                }
            }

            var prev = mapaRuta.Image;
            mapaRuta.Image = bmp;
            prev?.Dispose();
        }
        #endregion
    }
}
