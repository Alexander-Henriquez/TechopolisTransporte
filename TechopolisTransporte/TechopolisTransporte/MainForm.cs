using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;
using TechopolisTransporte.Data;
using TechopolisTransporte.Services;

namespace TechopolisTransporte
{
    public class MainForm : Form
    {
        private GrafoTransporte grafo;

        private ComboBox cboOrigen;
        private ComboBox cboDestino;

        private Button btnExplorar;
        private Button btnRutaMasCorta;
        private Button btnGuardarPesos;
        private Button btnLimpiar;

        private ListBox lstBfs;
        private ListBox lstDfs;

        private TextBox txtResultadoRuta;

        private DataGridView dgvRutas;

        private Panel pnlMapa;

        private Dictionary<string, Point> posicionesEstaciones;

        private List<string> rutaResaltada;

        public MainForm()
        {
            grafo = DatosIniciales.CrearGrafo();
            posicionesEstaciones = CrearPosicionesEstaciones();
            rutaResaltada = new List<string>();

            ConfigurarVentana();
            CrearControles();
            CargarDatosEnPantalla();
        }

        private void ConfigurarVentana()
        {
            Text = "Sistema de Transporte Público - Techópolis";
            Size = new Size(1120, 760);
            StartPosition = FormStartPosition.CenterScreen;
            Font = new Font("Segoe UI", 10);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
        }

        private Dictionary<string, Point> CrearPosicionesEstaciones()
        {
            Dictionary<string, Point> posiciones = new Dictionary<string, Point>(StringComparer.OrdinalIgnoreCase);

            posiciones["Terminal Central"] = new Point(80, 250);
            posiciones["Mercado Norte"] = new Point(190, 140);
            posiciones["Universidad"] = new Point(210, 330);
            posiciones["Hospital General"] = new Point(340, 120);
            posiciones["Biblioteca Municipal"] = new Point(370, 300);
            posiciones["Centro Comercial"] = new Point(520, 330);
            posiciones["Estadio Municipal"] = new Point(590, 220);
            posiciones["Parque Industrial"] = new Point(570, 90);
            posiciones["Aeropuerto"] = new Point(100, 70);
            posiciones["Zona Residencial"] = new Point(430, 420);

            return posiciones;
        }

        private void CrearControles()
        {
            Label lblTitulo = new Label();
            lblTitulo.Text = "Planificador de Viajes - Red de Transporte de Techópolis";
            lblTitulo.Location = new Point(20, 10);
            lblTitulo.Size = new Size(900, 30);
            lblTitulo.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            Controls.Add(lblTitulo);

            CrearPanelConsulta();
            CrearPanelRecorridos();
            CrearPanelMapa();
            CrearTablaRutas();
        }

        private void CrearPanelConsulta()
        {
            GroupBox gbConsulta = new GroupBox();
            gbConsulta.Text = "Consulta de viaje";
            gbConsulta.Location = new Point(20, 50);
            gbConsulta.Size = new Size(330, 260);
            Controls.Add(gbConsulta);

            Label lblOrigen = new Label();
            lblOrigen.Text = "Estación de origen:";
            lblOrigen.Location = new Point(15, 30);
            lblOrigen.Size = new Size(280, 25);
            gbConsulta.Controls.Add(lblOrigen);

            cboOrigen = new ComboBox();
            cboOrigen.Location = new Point(15, 58);
            cboOrigen.Size = new Size(295, 30);
            cboOrigen.DropDownStyle = ComboBoxStyle.DropDownList;
            gbConsulta.Controls.Add(cboOrigen);

            Label lblDestino = new Label();
            lblDestino.Text = "Estación de destino:";
            lblDestino.Location = new Point(15, 95);
            lblDestino.Size = new Size(280, 25);
            gbConsulta.Controls.Add(lblDestino);

            cboDestino = new ComboBox();
            cboDestino.Location = new Point(15, 123);
            cboDestino.Size = new Size(295, 30);
            cboDestino.DropDownStyle = ComboBoxStyle.DropDownList;
            gbConsulta.Controls.Add(cboDestino);

            btnExplorar = new Button();
            btnExplorar.Text = "Mostrar BFS y DFS";
            btnExplorar.Location = new Point(15, 165);
            btnExplorar.Size = new Size(140, 35);
            btnExplorar.Click += BtnExplorar_Click;
            gbConsulta.Controls.Add(btnExplorar);

            btnRutaMasCorta = new Button();
            btnRutaMasCorta.Text = "Ruta más corta";
            btnRutaMasCorta.Location = new Point(170, 165);
            btnRutaMasCorta.Size = new Size(140, 35);
            btnRutaMasCorta.Click += BtnRutaMasCorta_Click;
            gbConsulta.Controls.Add(btnRutaMasCorta);

            btnLimpiar = new Button();
            btnLimpiar.Text = "Limpiar resultados";
            btnLimpiar.Location = new Point(15, 210);
            btnLimpiar.Size = new Size(295, 35);
            btnLimpiar.Click += BtnLimpiar_Click;
            gbConsulta.Controls.Add(btnLimpiar);
        }

        private void CrearPanelRecorridos()
        {
            GroupBox gbRecorridos = new GroupBox();
            gbRecorridos.Text = "Estaciones accesibles desde el origen";
            gbRecorridos.Location = new Point(20, 320);
            gbRecorridos.Size = new Size(330, 250);
            Controls.Add(gbRecorridos);

            Label lblBfs = new Label();
            lblBfs.Text = "BFS";
            lblBfs.Location = new Point(15, 30);
            lblBfs.Size = new Size(120, 25);
            lblBfs.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            gbRecorridos.Controls.Add(lblBfs);

            lstBfs = new ListBox();
            lstBfs.Location = new Point(15, 58);
            lstBfs.Size = new Size(145, 175);
            gbRecorridos.Controls.Add(lstBfs);

            Label lblDfs = new Label();
            lblDfs.Text = "DFS";
            lblDfs.Location = new Point(175, 30);
            lblDfs.Size = new Size(120, 25);
            lblDfs.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            gbRecorridos.Controls.Add(lblDfs);

            lstDfs = new ListBox();
            lstDfs.Location = new Point(175, 58);
            lstDfs.Size = new Size(140, 175);
            gbRecorridos.Controls.Add(lstDfs);
        }

        private void CrearPanelMapa()
        {
            GroupBox gbMapa = new GroupBox();
            gbMapa.Text = "Mapa visual del grafo de transporte";
            gbMapa.Location = new Point(370, 50);
            gbMapa.Size = new Size(720, 520);
            Controls.Add(gbMapa);

            pnlMapa = new Panel();
            pnlMapa.Location = new Point(15, 25);
            pnlMapa.Size = new Size(690, 480);
            pnlMapa.BackColor = Color.White;
            pnlMapa.BorderStyle = BorderStyle.FixedSingle;
            pnlMapa.Paint += PnlMapa_Paint;
            gbMapa.Controls.Add(pnlMapa);
        }

        private void CrearTablaRutas()
        {
            Label lblRutas = new Label();
            lblRutas.Text = "Rutas disponibles y tiempo de viaje en minutos:";
            lblRutas.Location = new Point(20, 585);
            lblRutas.Size = new Size(500, 25);
            Controls.Add(lblRutas);

            dgvRutas = new DataGridView();
            dgvRutas.Location = new Point(20, 615);
            dgvRutas.Size = new Size(820, 80);
            dgvRutas.AllowUserToAddRows = false;
            dgvRutas.AllowUserToDeleteRows = false;
            dgvRutas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvRutas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRutas.MultiSelect = false;
            dgvRutas.RowHeadersVisible = false;

            dgvRutas.Columns.Add("Origen", "Origen");
            dgvRutas.Columns.Add("Destino", "Destino");
            dgvRutas.Columns.Add("Tiempo", "Tiempo en minutos");

            dgvRutas.Columns["Origen"].ReadOnly = true;
            dgvRutas.Columns["Destino"].ReadOnly = true;
            dgvRutas.Columns["Tiempo"].ReadOnly = false;

            Controls.Add(dgvRutas);

            btnGuardarPesos = new Button();
            btnGuardarPesos.Text = "Guardar cambios de tiempos";
            btnGuardarPesos.Location = new Point(860, 615);
            btnGuardarPesos.Size = new Size(230, 35);
            btnGuardarPesos.Click += BtnGuardarPesos_Click;
            Controls.Add(btnGuardarPesos);

            txtResultadoRuta = new TextBox();
            txtResultadoRuta.Location = new Point(860, 660);
            txtResultadoRuta.Size = new Size(230, 70);
            txtResultadoRuta.Multiline = true;
            txtResultadoRuta.ReadOnly = true;
            txtResultadoRuta.ScrollBars = ScrollBars.Vertical;
            Controls.Add(txtResultadoRuta);
        }

        private void CargarDatosEnPantalla()
        {
            List<string> estaciones = grafo.ObtenerEstaciones();

            cboOrigen.Items.Clear();
            cboDestino.Items.Clear();

            foreach (string estacion in estaciones)
            {
                cboOrigen.Items.Add(estacion);
                cboDestino.Items.Add(estacion);
            }

            if (cboOrigen.Items.Count > 0)
            {
                cboOrigen.SelectedIndex = 0;
            }

            if (cboDestino.Items.Count > 1)
            {
                cboDestino.SelectedIndex = 1;
            }

            CargarRutasEnTabla();
        }

        private void CargarRutasEnTabla()
        {
            dgvRutas.Rows.Clear();

            var rutas = grafo.ObtenerRutas()
                .OrderBy(r => r.Origen)
                .ThenBy(r => r.Destino)
                .ToList();

            foreach (var ruta in rutas)
            {
                dgvRutas.Rows.Add(ruta.Origen, ruta.Destino, ruta.Tiempo);
            }
        }

        private void BtnExplorar_Click(object? sender, EventArgs e)
        {
            string? origen = ObtenerSeleccion(cboOrigen);

            if (string.IsNullOrWhiteSpace(origen))
            {
                MessageBox.Show("Debe seleccionar una estación de origen.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            lstBfs.Items.Clear();
            lstDfs.Items.Clear();

            List<string> recorridoBfs = grafo.BFS(origen);
            List<string> recorridoDfs = grafo.DFS(origen);

            foreach (string estacion in recorridoBfs)
            {
                lstBfs.Items.Add(estacion);
            }

            foreach (string estacion in recorridoDfs)
            {
                lstDfs.Items.Add(estacion);
            }
        }

        private void BtnRutaMasCorta_Click(object? sender, EventArgs e)
        {
            string? origen = ObtenerSeleccion(cboOrigen);
            string? destino = ObtenerSeleccion(cboDestino);

            if (string.IsNullOrWhiteSpace(origen))
            {
                MessageBox.Show("Debe seleccionar una estación de origen.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(destino))
            {
                MessageBox.Show("Debe seleccionar una estación de destino.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (origen.Equals(destino, StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("La estación de origen y destino no pueden ser la misma.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var resultado = grafo.RutaMasCorta(origen, destino);

            if (!resultado.Encontrado)
            {
                rutaResaltada.Clear();
                pnlMapa.Invalidate();

                txtResultadoRuta.Text = "No existe una ruta disponible entre las estaciones seleccionadas.";
                return;
            }

            rutaResaltada = resultado.Camino.ToList();

            txtResultadoRuta.Text =
                "Ruta encontrada:" + Environment.NewLine +
                string.Join(" -> ", resultado.Camino) + Environment.NewLine +
                Environment.NewLine +
                "Tiempo total: " + resultado.TiempoTotal + " minutos";

            pnlMapa.Invalidate();
        }

        private void BtnGuardarPesos_Click(object? sender, EventArgs e)
        {
            dgvRutas.EndEdit();

            for (int i = 0; i < dgvRutas.Rows.Count; i++)
            {
                string origen = dgvRutas.Rows[i].Cells["Origen"].Value?.ToString() ?? "";
                string destino = dgvRutas.Rows[i].Cells["Destino"].Value?.ToString() ?? "";
                string tiempoTexto = dgvRutas.Rows[i].Cells["Tiempo"].Value?.ToString() ?? "";

                if (!int.TryParse(tiempoTexto, out int nuevoTiempo))
                {
                    MessageBox.Show("El tiempo de la ruta debe ser un número entero.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (nuevoTiempo <= 0)
                {
                    MessageBox.Show("El tiempo de la ruta debe ser mayor que cero.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                grafo.ActualizarPesoRuta(origen, destino, nuevoTiempo);
            }

            rutaResaltada.Clear();
            txtResultadoRuta.Text = "Tiempos actualizados. Calcule nuevamente la ruta más corta.";
            pnlMapa.Invalidate();

            MessageBox.Show("Los tiempos de las rutas fueron actualizados correctamente.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnLimpiar_Click(object? sender, EventArgs e)
        {
            lstBfs.Items.Clear();
            lstDfs.Items.Clear();
            txtResultadoRuta.Clear();
            rutaResaltada.Clear();
            pnlMapa.Invalidate();
        }

        private string? ObtenerSeleccion(ComboBox comboBox)
        {
            if (comboBox.SelectedItem == null)
            {
                return null;
            }

            return comboBox.SelectedItem.ToString();
        }

        private void PnlMapa_Paint(object? sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Color.White);

            DibujarRutas(g);
            DibujarRutaResaltada(g);
            DibujarEstaciones(g);
            DibujarLeyenda(g);
        }

        private void DibujarRutas(Graphics g)
        {
            using Pen lapizRuta = new Pen(Color.LightGray, 2);
            using Font fuenteTiempo = new Font("Segoe UI", 8, FontStyle.Bold);
            using Brush brochaTexto = new SolidBrush(Color.FromArgb(70, 70, 70));
            using Brush brochaFondo = new SolidBrush(Color.White);

            var rutas = grafo.ObtenerRutas();

            foreach (var ruta in rutas)
            {
                if (!posicionesEstaciones.ContainsKey(ruta.Origen) || !posicionesEstaciones.ContainsKey(ruta.Destino))
                {
                    continue;
                }

                Point puntoOrigen = posicionesEstaciones[ruta.Origen];
                Point puntoDestino = posicionesEstaciones[ruta.Destino];

                g.DrawLine(lapizRuta, puntoOrigen, puntoDestino);

                int medioX = (puntoOrigen.X + puntoDestino.X) / 2;
                int medioY = (puntoOrigen.Y + puntoDestino.Y) / 2;

                string textoTiempo = ruta.Tiempo + " min";

                SizeF tamañoTexto = g.MeasureString(textoTiempo, fuenteTiempo);

                RectangleF fondoTexto = new RectangleF(
                    medioX - tamañoTexto.Width / 2 - 4,
                    medioY - tamañoTexto.Height / 2 - 2,
                    tamañoTexto.Width + 8,
                    tamañoTexto.Height + 4
                );

                g.FillRectangle(brochaFondo, fondoTexto);
                g.DrawRectangle(Pens.LightGray, Rectangle.Round(fondoTexto));

                g.DrawString(
                    textoTiempo,
                    fuenteTiempo,
                    brochaTexto,
                    medioX - tamañoTexto.Width / 2,
                    medioY - tamañoTexto.Height / 2
                );
            }
        }

        private void DibujarRutaResaltada(Graphics g)
        {
            if (rutaResaltada.Count < 2)
            {
                return;
            }

            using Pen lapizResaltado = new Pen(Color.Red, 5);

            for (int i = 0; i < rutaResaltada.Count - 1; i++)
            {
                string estacionActual = rutaResaltada[i];
                string estacionSiguiente = rutaResaltada[i + 1];

                if (!posicionesEstaciones.ContainsKey(estacionActual) || !posicionesEstaciones.ContainsKey(estacionSiguiente))
                {
                    continue;
                }

                Point puntoActual = posicionesEstaciones[estacionActual];
                Point puntoSiguiente = posicionesEstaciones[estacionSiguiente];

                g.DrawLine(lapizResaltado, puntoActual, puntoSiguiente);
            }
        }

        private void DibujarEstaciones(Graphics g)
        {
            using Font fuenteEstacion = new Font("Segoe UI", 8, FontStyle.Bold);
            using StringFormat formato = new StringFormat();

            formato.Alignment = StringAlignment.Center;
            formato.LineAlignment = StringAlignment.Near;

            List<string> estaciones = grafo.ObtenerEstaciones();

            foreach (string estacion in estaciones)
            {
                if (!posicionesEstaciones.ContainsKey(estacion))
                {
                    continue;
                }

                Point punto = posicionesEstaciones[estacion];

                bool perteneceRuta = rutaResaltada.Contains(estacion, StringComparer.OrdinalIgnoreCase);
                bool esOrigenRuta = rutaResaltada.Count > 0 && estacion.Equals(rutaResaltada.First(), StringComparison.OrdinalIgnoreCase);
                bool esDestinoRuta = rutaResaltada.Count > 0 && estacion.Equals(rutaResaltada.Last(), StringComparison.OrdinalIgnoreCase);

                Brush brochaNodo;

                if (esOrigenRuta)
                {
                    brochaNodo = Brushes.LightGreen;
                }
                else if (esDestinoRuta)
                {
                    brochaNodo = Brushes.Gold;
                }
                else if (perteneceRuta)
                {
                    brochaNodo = Brushes.Orange;
                }
                else
                {
                    brochaNodo = Brushes.LightSkyBlue;
                }

                g.FillEllipse(brochaNodo, punto.X - 11, punto.Y - 11, 22, 22);
                g.DrawEllipse(Pens.Black, punto.X - 11, punto.Y - 11, 22, 22);

                RectangleF rectTexto = new RectangleF(
                    punto.X - 65,
                    punto.Y + 14,
                    130,
                    35
                );

                using Brush fondoTexto = new SolidBrush(Color.FromArgb(240, 255, 255, 255));
                g.FillRectangle(fondoTexto, rectTexto);

                g.DrawString(estacion, fuenteEstacion, Brushes.Black, rectTexto, formato);
            }
        }

        private void DibujarLeyenda(Graphics g)
        {
            using Font fuente = new Font("Segoe UI", 8);
            using Brush brocha = new SolidBrush(Color.FromArgb(80, 80, 80));

            string texto =
                "Azul: estación | Verde: origen | Amarillo: destino | Rojo: ruta más corta";

            g.DrawString(texto, fuente, brocha, 15, 450);
        }
    }
}