using System;
using System.Windows.Forms;

namespace Actividad3_CRUD
{
    public partial class Menu : Form
    {
        public Menu()
        {
            InitializeComponent();
            this.Text = "Actividad 3: CRUD";
            ConstruirMenu();
        }

        // Método vacío que el diseñador espera (evita el error de 'Menu_Load')
        private void Menu_Load(object sender, EventArgs e)
        {
        }

        private bool PedirClave()
        {
            using (FormClave f = new FormClave())
            {
                return f.ShowDialog(this) == DialogResult.OK;
            }
        }

        private void ConstruirMenu()
        {
            MenuStrip barra = new MenuStrip();

            // Bienvenida
            ToolStripMenuItem itemBienvenida = new ToolStripMenuItem("Bienvenida");
            ToolStripMenuItem itemMensaje = new ToolStripMenuItem("Mensaje de bienvenida");
            ToolStripMenuItem itemQuienes = new ToolStripMenuItem("¿Quiénes somos?");
            ToolStripMenuItem itemMision = new ToolStripMenuItem("Misión");
            ToolStripMenuItem itemVision = new ToolStripMenuItem("Visión");
            itemBienvenida.DropDownItems.AddRange(new ToolStripItem[] { itemMensaje, itemQuienes, itemMision, itemVision });

            itemMensaje.Click += (s, e) => MessageBox.Show(
                "¡Bienvenido a nuestra zapatería! Aquí encontrarás calzado para toda la familia.",
                "Bienvenida");
            itemQuienes.Click += (s, e) => MessageBox.Show(
                "Somos una zapatería comprometida con ofrecer calzado de calidad para damas y caballeros.",
                "¿Quiénes somos?");
            itemMision.Click += (s, e) => MessageBox.Show(
                "Ofrecer calzado cómodo y duradero a precios accesibles, con un servicio cercano a nuestros clientes.",
                "Misión");
            itemVision.Click += (s, e) => MessageBox.Show(
                "Ser la zapatería preferida de la región por nuestra calidad, variedad y atención.",
                "Visión");

            // Productos
            ToolStripMenuItem itemProductos = new ToolStripMenuItem("Productos");
            ToolStripMenuItem itemDamas = new ToolStripMenuItem("Damas");
            ToolStripMenuItem itemCaballeros = new ToolStripMenuItem("Caballeros");
            itemProductos.DropDownItems.AddRange(new ToolStripItem[] { itemDamas, itemCaballeros });
            itemDamas.Click += (s, e) => new FormDamas().ShowDialog();
            itemCaballeros.Click += (s, e) => new FormCaballeros().ShowDialog();

            // Registro (con contraseña)
            ToolStripMenuItem itemRegistro = new ToolStripMenuItem("Registro");
            ToolStripMenuItem itemCliente = new ToolStripMenuItem("Cliente");
            ToolStripMenuItem itemProveedor = new ToolStripMenuItem("Proveedor");
            ToolStripMenuItem itemProducto = new ToolStripMenuItem("Producto");
            itemRegistro.DropDownItems.AddRange(new ToolStripItem[] { itemCliente, itemProveedor, itemProducto });
            itemCliente.Click += (s, e) => { if (PedirClave()) new FormCliente().ShowDialog(); };
            itemProveedor.Click += (s, e) => { if (PedirClave()) new FormProveedor().ShowDialog(); };
            itemProducto.Click += (s, e) => { if (PedirClave()) new FormProducto().ShowDialog(); };

            // Compras
            ToolStripMenuItem itemCompras = new ToolStripMenuItem("Compras");
            itemCompras.Click += (s, e) => new FormCompra().ShowDialog();

            // Salir
            ToolStripMenuItem itemSalir = new ToolStripMenuItem("Salir");
            itemSalir.Click += (s, e) => Application.Exit();

            barra.Items.AddRange(new ToolStripItem[] { itemBienvenida, itemProductos, itemRegistro, itemCompras, itemSalir });
            this.MainMenuStrip = barra;
            this.Controls.Add(barra);
        }
    }
}