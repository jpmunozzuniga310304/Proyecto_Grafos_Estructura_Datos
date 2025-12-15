using System;
using System.ComponentModel;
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
    /// Clase parcial del formulario principal que define y configura los componentes de la interfaz de usuario.
    /// Gestiona la disposición de controles, sus propiedades visuales y eventos asociados.
    /// </summary>
    partial class Form1
    {
        /// <summary>Contenedor de componentes administrados por el formulario.</summary>
        private IContainer components = null;

        /// <summary>ComboBox para seleccionar el nodo de origen de la ruta.</summary>
        private ComboBox comboOrigen;

        /// <summary>ComboBox para seleccionar el nodo de destino de la ruta.</summary>
        private ComboBox comboDestino;

        /// <summary>Botón que ejecuta el cálculo de la ruta más corta usando Dijkstra.</summary>
        private Button btnDijkstra;

        /// <summary>Botón que ejecuta el algoritmo de Floyd-Warshall para mostrar todas las rutas.</summary>
        private Button btnFloyd;

        /// <summary>Botón que ejecuta el algoritmo de Warshall para calcular la matriz de alcance.</summary>
        private Button btnWarshall;

        /// <summary>TextBox que despliega resultados de rutas y matrices con barra de desplazamiento vertical.</summary>
        private TextBox textoResultados;

        /// <summary>PictureBox que muestra el mapa de la ciudad y la visualización del grafo.</summary>
        private PictureBox mapaRuta;

        /// <summary>
        /// Libera los recursos utilizados por el formulario, incluyendo componentes administrados.
        /// </summary>
        /// <param name="disposing">Indica si se deben liberar recursos administrados.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        /// <summary>
        /// Inicializa y configura todos los controles visuales del formulario.
        /// Define propiedades de apariencia, tamaño, posición y enlaza los eventos
        /// específicos de cada control, garantizando una interfaz consistente y responsiva.
        /// </summary>
        private void InitializeComponent()
        {
            // Inicialización de controles
            this.comboOrigen = new ComboBox();
            this.comboDestino = new ComboBox();
            this.btnDijkstra = new Button();
            this.btnFloyd = new Button();
            this.btnWarshall = new Button();
            this.textoResultados = new TextBox();
            this.mapaRuta = new PictureBox();

            ((System.ComponentModel.ISupportInitialize)(this.mapaRuta)).BeginInit();
            this.SuspendLayout();

            // Configuración de comboOrigen
            this.comboOrigen.BackColor = System.Drawing.Color.FromArgb(255, 224, 192);
            this.comboOrigen.DropDownStyle = ComboBoxStyle.DropDownList;
            this.comboOrigen.Location = new System.Drawing.Point(12, 19);
            this.comboOrigen.Name = "comboOrigen";
            this.comboOrigen.Size = new System.Drawing.Size(200, 21);
            this.comboOrigen.TabIndex = 0;

            // Configuración de comboDestino
            this.comboDestino.BackColor = System.Drawing.Color.FromArgb(255, 224, 192);
            this.comboDestino.DropDownStyle = ComboBoxStyle.DropDownList;
            this.comboDestino.Location = new System.Drawing.Point(230, 19);
            this.comboDestino.Name = "comboDestino";
            this.comboDestino.Size = new System.Drawing.Size(200, 21);
            this.comboDestino.TabIndex = 1;

            // Configuración de btnDijkstra
            this.btnDijkstra.BackColor = System.Drawing.Color.FromArgb(255, 224, 192);
            this.btnDijkstra.Location = new System.Drawing.Point(518, 13);
            this.btnDijkstra.Name = "btnDijkstra";
            this.btnDijkstra.Size = new System.Drawing.Size(137, 39);
            this.btnDijkstra.TabIndex = 2;
            this.btnDijkstra.Text = "Dijkstra";
            this.btnDijkstra.UseVisualStyleBackColor = false;
            this.btnDijkstra.Click += new System.EventHandler(this.btnDijkstra_Click);

            // Configuración de btnFloyd
            this.btnFloyd.BackColor = System.Drawing.Color.FromArgb(255, 224, 192);
            this.btnFloyd.Location = new System.Drawing.Point(664, 13);
            this.btnFloyd.Name = "btnFloyd";
            this.btnFloyd.Size = new System.Drawing.Size(137, 39);
            this.btnFloyd.TabIndex = 3;
            this.btnFloyd.Text = "Floyd";
            this.btnFloyd.UseVisualStyleBackColor = false;
            this.btnFloyd.Click += new System.EventHandler(this.btnFloyd_Click);

            // Configuración de btnWarshall
            this.btnWarshall.BackColor = System.Drawing.Color.FromArgb(255, 224, 192);
            this.btnWarshall.Location = new System.Drawing.Point(810, 13);
            this.btnWarshall.Name = "btnWarshall";
            this.btnWarshall.Size = new System.Drawing.Size(137, 39);
            this.btnWarshall.TabIndex = 4;
            this.btnWarshall.Text = "Warshall";
            this.btnWarshall.UseVisualStyleBackColor = false;
            this.btnWarshall.Click += new System.EventHandler(this.btnWarshall_Click);

            // Configuración de textoResultados
            this.textoResultados.BackColor = System.Drawing.SystemColors.HighlightText;
            this.textoResultados.Location = new System.Drawing.Point(1013, 58);
            this.textoResultados.Multiline = true;
            this.textoResultados.Name = "textoResultados";
            this.textoResultados.ScrollBars = ScrollBars.Vertical;
            this.textoResultados.Size = new System.Drawing.Size(461, 839);
            this.textoResultados.TabIndex = 5;

            // Configuración de mapaRuta
            this.mapaRuta.BackColor = System.Drawing.SystemColors.HighlightText;
            this.mapaRuta.Location = new System.Drawing.Point(12, 58);
            this.mapaRuta.Name = "mapaRuta";
            this.mapaRuta.Size = new System.Drawing.Size(935, 839);
            this.mapaRuta.TabIndex = 6;
            this.mapaRuta.TabStop = false;
            this.mapaRuta.MouseClick += new MouseEventHandler(this.mapaRuta_MouseClick);

            // Configuración del Form1
            this.BackColor = System.Drawing.SystemColors.Info;
            this.ClientSize = new System.Drawing.Size(1500, 931);
            this.Controls.Add(this.comboOrigen);
            this.Controls.Add(this.comboDestino);
            this.Controls.Add(this.btnDijkstra);
            this.Controls.Add(this.btnFloyd);
            this.Controls.Add(this.btnWarshall);
            this.Controls.Add(this.textoResultados);
            this.Controls.Add(this.mapaRuta);
            this.Name = "Form1";
            this.Text = "Sistema de Rutas Inteligentes";

            ((System.ComponentModel.ISupportInitialize)(this.mapaRuta)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
