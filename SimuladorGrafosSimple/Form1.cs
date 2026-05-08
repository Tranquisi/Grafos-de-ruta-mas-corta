
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace SimuladorGrafosSimple
{
    public partial class Form1 : Form
    {
        private CanvasPanel canvas;
        private Panel panelOpciones;

        private TextBox txtNombreNodo;
        private TextBox txtPeso;

        private Button btnAgregarNodo;
        private Button btnAgregarArista;
        private Button btnCalcularRuta;
        private Button btnLimpiar;
        private Button btnEjemplo;

        private ComboBox cbNodoA;
        private ComboBox cbNodoB;
        private ComboBox cbInicio;
        private ComboBox cbFin;

        private Label lblEstado;
        private Label lblDistancia;

        private List<NodoGrafo> nodos = new List<NodoGrafo>();
        private List<AristaGrafo> aristas = new List<AristaGrafo>();
        private List<NodoGrafo> rutaActual = new List<NodoGrafo>();

        private bool esperandoUbicacionNodo = false;
        private string nombreNodoPendiente = "";

        public Form1()
        {
            CrearInterfaz();
        }

        private void CrearInterfaz()
        {
            this.Text = "Simulador simple de grafos";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Size = new Size(1050, 650);
            this.BackColor = Color.FromArgb(235, 239, 245);

            panelOpciones = new Panel();
            panelOpciones.Location = new Point(10, 10);
            panelOpciones.Size = new Size(250, 590);
            panelOpciones.BackColor = Color.FromArgb(45, 52, 70);
            panelOpciones.BorderStyle = BorderStyle.FixedSingle;
            this.Controls.Add(panelOpciones);

            canvas = new CanvasPanel();
            canvas.Location = new Point(270, 10);
            canvas.Size = new Size(750, 590);
            canvas.BackColor = Color.White;
            canvas.BorderStyle = BorderStyle.FixedSingle;
            canvas.Paint += Canvas_Paint;
            canvas.MouseClick += Canvas_MouseClick;
            this.Controls.Add(canvas);

            Label titulo = CrearLabel("SIMULADOR DE GRAFOS", 15, 15, 220, 25, true);
            panelOpciones.Controls.Add(titulo);

            Label lblNombre = CrearLabel("Nombre del nodo:", 15, 60, 200, 20, false);
            panelOpciones.Controls.Add(lblNombre);

            txtNombreNodo = new TextBox();
            txtNombreNodo.Location = new Point(15, 85);
            txtNombreNodo.Size = new Size(210, 25);
            txtNombreNodo.Font = new Font("Segoe UI", 10);
            panelOpciones.Controls.Add(txtNombreNodo);

            btnAgregarNodo = CrearBoton("Agregar nodo", 15, 120);
            btnAgregarNodo.Click += BtnAgregarNodo_Click;
            panelOpciones.Controls.Add(btnAgregarNodo);

            Label lblAristas = CrearLabel("Agregar arista:", 15, 170, 200, 20, true);
            panelOpciones.Controls.Add(lblAristas);

            cbNodoA = CrearComboBox(15, 200);
            panelOpciones.Controls.Add(cbNodoA);

            cbNodoB = CrearComboBox(15, 235);
            panelOpciones.Controls.Add(cbNodoB);

            Label lblPeso = CrearLabel("Peso:", 15, 270, 50, 20, false);
            panelOpciones.Controls.Add(lblPeso);

            txtPeso = new TextBox();
            txtPeso.Location = new Point(70, 268);
            txtPeso.Size = new Size(155, 28);
            txtPeso.Text = "1";
            txtPeso.TextAlign = HorizontalAlignment.Center;
            txtPeso.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            txtPeso.BackColor = Color.White;
            txtPeso.ForeColor = Color.Black;
            txtPeso.BorderStyle = BorderStyle.FixedSingle;
            panelOpciones.Controls.Add(txtPeso);

            btnAgregarArista = CrearBoton("Agregar arista", 15, 305);
            btnAgregarArista.Click += BtnAgregarArista_Click;
            panelOpciones.Controls.Add(btnAgregarArista);

            Label lblRuta = CrearLabel("Ruta más corta:", 15, 360, 200, 20, true);
            panelOpciones.Controls.Add(lblRuta);

            cbInicio = CrearComboBox(15, 390);
            panelOpciones.Controls.Add(cbInicio);

            cbFin = CrearComboBox(15, 425);
            panelOpciones.Controls.Add(cbFin);

            btnCalcularRuta = CrearBoton("Calcular ruta", 15, 460);
            btnCalcularRuta.Click += BtnCalcularRuta_Click;
            panelOpciones.Controls.Add(btnCalcularRuta);

            btnLimpiar = CrearBoton("Limpiar todo", 15, 540);
            btnLimpiar.BackColor = Color.FromArgb(180, 60, 60);
            btnLimpiar.Click += BtnLimpiar_Click;
            panelOpciones.Controls.Add(btnLimpiar);

            lblEstado = CrearLabel("Estado: listo", 275, 610, 400, 25, false);
            lblEstado.ForeColor = Color.Black;
            this.Controls.Add(lblEstado);

            lblDistancia = CrearLabel("Distancia: -", 700, 610, 250, 25, true);
            lblDistancia.ForeColor = Color.Black;
            this.Controls.Add(lblDistancia);
        }

        private Label CrearLabel(string texto, int x, int y, int ancho, int alto, bool negrita)
        {
            Label lbl = new Label();
            lbl.Text = texto;
            lbl.Location = new Point(x, y);
            lbl.Size = new Size(ancho, alto);
            lbl.ForeColor = Color.White;
            lbl.Font = new Font("Segoe UI", 9, negrita ? FontStyle.Bold : FontStyle.Regular);
            return lbl;
        }

        private Button CrearBoton(string texto, int x, int y)
        {
            Button btn = new Button();
            btn.Text = texto;
            btn.Location = new Point(x, y);
            btn.Size = new Size(210, 30);
            btn.FlatStyle = FlatStyle.Flat;
            btn.BackColor = Color.FromArgb(70, 130, 180);
            btn.ForeColor = Color.White;
            btn.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            return btn;
        }

        private ComboBox CrearComboBox(int x, int y)
        {
            ComboBox cb = new ComboBox();
            cb.Location = new Point(x, y);
            cb.Size = new Size(210, 25);
            cb.DropDownStyle = ComboBoxStyle.DropDownList;
            cb.Font = new Font("Segoe UI", 10);
            return cb;
        }

        private void BtnAgregarNodo_Click(object sender, EventArgs e)
        {
            string nombre = txtNombreNodo.Text.Trim();

            if (nombre == "")
            {
                MessageBox.Show("Escribí el nombre del nodo primero.");
                return;
            }

            if (ExisteNodo(nombre))
            {
                MessageBox.Show("Ya existe un nodo con ese nombre.");
                return;
            }

            nombreNodoPendiente = nombre;
            esperandoUbicacionNodo = true;

            lblEstado.Text = "Estado: hacé clic en el área blanca para colocar el nodo.";
        }

        private void Canvas_MouseClick(object sender, MouseEventArgs e)
        {
            if (esperandoUbicacionNodo)
            {
                NodoGrafo nuevo = new NodoGrafo(nombreNodoPendiente, e.Location);

                nodos.Add(nuevo);

                esperandoUbicacionNodo = false;
                nombreNodoPendiente = "";
                txtNombreNodo.Clear();

                ActualizarCombos();
                rutaActual.Clear();

                lblEstado.Text = "Estado: nodo agregado.";
                lblDistancia.Text = "Distancia: -";

                canvas.Invalidate();
            }
        }

        private void BtnAgregarArista_Click(object sender, EventArgs e)
        {
            if (cbNodoA.SelectedItem == null || cbNodoB.SelectedItem == null)
            {
                MessageBox.Show("Seleccioná dos nodos.");
                return;
            }

            NodoGrafo nodoA = (NodoGrafo)cbNodoA.SelectedItem;
            NodoGrafo nodoB = (NodoGrafo)cbNodoB.SelectedItem;

            if (nodoA == nodoB)
            {
                MessageBox.Show("No podés unir un nodo consigo mismo.");
                return;
            }

            int peso;

            if (!int.TryParse(txtPeso.Text, out peso))
            {
                MessageBox.Show("El peso debe ser un número entero.");
                return;
            }

            if (peso <= 0)
            {
                MessageBox.Show("El peso debe ser mayor que cero.");
                return;
            }

            AristaGrafo existente = BuscarArista(nodoA, nodoB);

            if (existente != null)
            {
                existente.Peso = peso;
                lblEstado.Text = "Estado: peso actualizado.";
            }
            else
            {
                aristas.Add(new AristaGrafo(nodoA, nodoB, peso));
                lblEstado.Text = "Estado: arista agregada.";
            }

            rutaActual.Clear();
            lblDistancia.Text = "Distancia: -";
            canvas.Invalidate();
        }

        private void BtnCalcularRuta_Click(object sender, EventArgs e)
        {
            if (cbInicio.SelectedItem == null || cbFin.SelectedItem == null)
            {
                MessageBox.Show("Seleccioná inicio y final.");
                return;
            }

            NodoGrafo inicio = (NodoGrafo)cbInicio.SelectedItem;
            NodoGrafo fin = (NodoGrafo)cbFin.SelectedItem;

            if (inicio == fin)
            {
                MessageBox.Show("El nodo inicial y final no pueden ser el mismo.");
                return;
            }

            int distancia;
            rutaActual = CalcularDijkstra(inicio, fin, out distancia);

            if (rutaActual.Count == 0)
            {
                lblEstado.Text = "Estado: no hay camino.";
                lblDistancia.Text = "Distancia: sin ruta";
            }
            else
            {
                lblEstado.Text = "Estado: ruta encontrada.";
                lblDistancia.Text = "Distancia: " + distancia;
            }

            canvas.Invalidate();
        }

        private void BtnLimpiar_Click(object sender, EventArgs e)
        {
            nodos.Clear();
            aristas.Clear();
            rutaActual.Clear();

            ActualizarCombos();

            lblEstado.Text = "Estado: todo limpio.";
            lblDistancia.Text = "Distancia: -";

            canvas.Invalidate();
        }

       

        private void ActualizarCombos()
        {
            cbNodoA.Items.Clear();
            cbNodoB.Items.Clear();
            cbInicio.Items.Clear();
            cbFin.Items.Clear();

            foreach (NodoGrafo nodo in nodos)
            {
                cbNodoA.Items.Add(nodo);
                cbNodoB.Items.Add(nodo);
                cbInicio.Items.Add(nodo);
                cbFin.Items.Add(nodo);
            }

            if (nodos.Count > 0)
            {
                cbNodoA.SelectedIndex = 0;
                cbInicio.SelectedIndex = 0;
            }

            if (nodos.Count > 1)
            {
                cbNodoB.SelectedIndex = 1;
                cbFin.SelectedIndex = 1;
            }
        }

        // TODO 1
        // falta revisar que el nodo ya existe o no
        private bool ExisteNodo(string nombre)
        {
            foreach (NodoGrafo nodo in nodos)
            {
                // Aquí falta comparar el nombre recibido con el nombre del nodo.
               
            }

            return false;
        }

        // TODO 2
        // falta revisar si existe ya la arista
        private AristaGrafo BuscarArista(NodoGrafo a, NodoGrafo b)
        {
            foreach (AristaGrafo arista in aristas)
            {
               
            }

            return null;
        }

        private List<NodoGrafo> CalcularDijkstra(NodoGrafo inicio, NodoGrafo fin, out int distanciaTotal)
        {
            Dictionary<NodoGrafo, int> distancia = new Dictionary<NodoGrafo, int>();
            Dictionary<NodoGrafo, NodoGrafo> anterior = new Dictionary<NodoGrafo, NodoGrafo>();
            List<NodoGrafo> pendientes = new List<NodoGrafo>();

            foreach (NodoGrafo nodo in nodos)
            {
                distancia[nodo] = int.MaxValue;
                anterior[nodo] = null;
                pendientes.Add(nodo);
            }

            distancia[inicio] = 0;

            while (pendientes.Count > 0)
            {
                NodoGrafo actual = ObtenerNodoMenorDistancia(pendientes, distancia);

                if (actual == null)
                {
                    break;
                }

                if (distancia[actual] == int.MaxValue)
                {
                    break;
                }

                pendientes.Remove(actual);

                if (actual == fin)
                {
                    break;
                }

                foreach (AristaGrafo arista in aristas)
                {
                    NodoGrafo vecino = null;

                    if (arista.Desde == actual)
                    {
                        vecino = arista.Hasta;
                    }
                    else if (arista.Hasta == actual)
                    {
                        vecino = arista.Desde;
                    }

                    if (vecino != null && pendientes.Contains(vecino))
                    {
                        int nuevaDistancia = distancia[actual] + arista.Peso;

                        // TODO 3:
                        // Aquí falta actualizar la distancia del vecino.

                    }
                }
            }

            distanciaTotal = distancia[fin];

            if (distanciaTotal == int.MaxValue)
            {
                distanciaTotal = 0;
                return new List<NodoGrafo>();
            }

            List<NodoGrafo> camino = new List<NodoGrafo>();

            // TODO 4:
            // Aquí falta reconstruir el camino.

            return camino;
        }

        // TODO 5:
        // Debe buscar cuál nodo pendiente tiene la menor distancia.
        private NodoGrafo ObtenerNodoMenorDistancia(List<NodoGrafo> pendientes, Dictionary<NodoGrafo, int> distancia)
        {
            NodoGrafo menor = null;
           

            return menor;
        }

        private void Canvas_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            DibujarAristas(g);
            DibujarNodos(g);
        }

        private void DibujarAristas(Graphics g)
        {
            foreach (AristaGrafo arista in aristas)
            {
                bool estaEnRuta = AristaEstaEnRuta(arista);

                Pen lapiz;

                if (estaEnRuta)
                {
                    lapiz = new Pen(Color.Red, 5);
                }
                else
                {
                    lapiz = new Pen(Color.Gray, 2);
                }

                g.DrawLine(lapiz, arista.Desde.Posicion, arista.Hasta.Posicion);

                Point medio = new Point(
                    (arista.Desde.Posicion.X + arista.Hasta.Posicion.X) / 2,
                    (arista.Desde.Posicion.Y + arista.Hasta.Posicion.Y) / 2
                );

                Rectangle rectPeso = new Rectangle(medio.X - 15, medio.Y - 15, 30, 25);

                g.FillEllipse(Brushes.White, rectPeso);
                g.DrawEllipse(Pens.Black, rectPeso);

                StringFormat formato = new StringFormat();
                formato.Alignment = StringAlignment.Center;
                formato.LineAlignment = StringAlignment.Center;

                g.DrawString(
                    arista.Peso.ToString(),
                    new Font("Segoe UI", 9, FontStyle.Bold),
                    Brushes.Black,
                    rectPeso,
                    formato
                );

                lapiz.Dispose();
            }
        }

        private void DibujarNodos(Graphics g)
        {
            foreach (NodoGrafo nodo in nodos)
            {
                bool estaEnRuta = rutaActual.Contains(nodo);

                Brush relleno;

                if (estaEnRuta)
                {
                    relleno = Brushes.Gold;
                }
                else
                {
                    relleno = Brushes.LightSkyBlue;
                }

                Pen borde;

                if (estaEnRuta)
                {
                    borde = new Pen(Color.Red, 3);
                }
                else
                {
                    borde = new Pen(Color.DarkBlue, 2);
                }

                int radio = 40;

                Rectangle rect = new Rectangle(
                    nodo.Posicion.X - radio / 2,
                    nodo.Posicion.Y - radio / 2,
                    radio,
                    radio
                );

                g.FillEllipse(relleno, rect);
                g.DrawEllipse(borde, rect);

                StringFormat formato = new StringFormat();
                formato.Alignment = StringAlignment.Center;
                formato.LineAlignment = StringAlignment.Center;

                g.DrawString(
                    nodo.Nombre,
                    new Font("Segoe UI", 10, FontStyle.Bold),
                    Brushes.Black,
                    rect,
                    formato
                );

                borde.Dispose();
            }
        }

        // TODO 6:
        // Debe decir si una arista forma parte de la rutaActual.
        private bool AristaEstaEnRuta(AristaGrafo arista)
        {

            return false;
        }
    }

    public class NodoGrafo
    {
        public string Nombre { get; set; }
        public Point Posicion { get; set; }

        public NodoGrafo(string nombre, Point posicion)
        {
            Nombre = nombre;
            Posicion = posicion;
        }

        public override string ToString()
        {
            return Nombre;
        }
    }

    public class AristaGrafo
    {
        public NodoGrafo Desde { get; set; }
        public NodoGrafo Hasta { get; set; }
        public int Peso { get; set; }

        public AristaGrafo(NodoGrafo desde, NodoGrafo hasta, int peso)
        {
            Desde = desde;
            Hasta = hasta;
            Peso = peso;
        }
    }

    public class CanvasPanel : Panel
    {
        public CanvasPanel()
        {
            this.DoubleBuffered = true;
            this.ResizeRedraw = true;
        }
    }
}