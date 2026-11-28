using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace Actividad3_CRUD
{
    // Base común: catálogo + CheckBoxes de tallas 21 a 27 (con medias tallas)
    public class FormCalzado : Form
    {
        DataGridView grid = new DataGridView();
        List<CheckBox> tallas = new List<CheckBox>();

        protected FormCalzado(string titulo, DataTable catalogo)
        {
            this.Text = titulo;
            this.Size = new Size(820, 590);
            this.StartPosition = FormStartPosition.CenterScreen;
            if (Application.OpenForms.Count > 0) this.Icon = Application.OpenForms[0].Icon;

            Label lblCat = new Label { Text = "Catálogo de productos:", Location = new Point(20, 15), AutoSize = true };
            this.Controls.Add(lblCat);

            grid.Location = new Point(20, 40);
            grid.Size = new Size(765, 210);
            grid.ReadOnly = true;
            grid.AllowUserToAddRows = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.MultiSelect = false;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.DataBindingComplete += (s, e) =>
            {
                if (grid.Columns.Contains("Precio"))
                    grid.Columns["Precio"].DefaultCellStyle.Format = "C2";
            };
            grid.DataSource = catalogo;
            this.Controls.Add(grid);

            GroupBox grupo = new GroupBox
            {
                Text = "Tallas disponibles (selecciona una o varias)",
                Location = new Point(20, 265),
                Size = new Size(765, 140)
            };
            FlowLayoutPanel panel = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(10, 5, 5, 5)
            };
            for (double t = 21; t <= 27; t += 0.5)
            {
                CheckBox cb = new CheckBox
                {
                    Text = t.ToString("0.#", CultureInfo.InvariantCulture),
                    AutoSize = true,
                    Margin = new Padding(8, 8, 18, 8)
                };
                tallas.Add(cb);
                panel.Controls.Add(cb);
            }
            grupo.Controls.Add(panel);
            this.Controls.Add(grupo);

            Boton("Confirmar selección", 20, 430, 170, (s, e) => Confirmar());
            Boton("Seleccionar todas", 205, 430, 150, (s, e) => MarcarTodas(true));
            Boton("Limpiar", 370, 430, 110, (s, e) => MarcarTodas(false));
            Boton("Regresar", 495, 430, 110, (s, e) => this.Close());
        }

        void Boton(string texto, int x, int y, int ancho, EventHandler accion)
        {
            Button b = new Button { Text = texto, Location = new Point(x, y), Size = new Size(ancho, 34) };
            b.Click += accion;
            this.Controls.Add(b);
        }

        void MarcarTodas(bool valor)
        {
            foreach (CheckBox cb in tallas) cb.Checked = valor;
        }

        void Confirmar()
        {
            if (grid.CurrentRow == null)
            {
                MessageBox.Show("Selecciona un producto del catálogo.", "Aviso");
                return;
            }
            List<string> elegidas = new List<string>();
            foreach (CheckBox cb in tallas)
                if (cb.Checked) elegidas.Add(cb.Text);

            if (elegidas.Count == 0)
            {
                MessageBox.Show("Selecciona al menos una talla.", "Aviso");
                return;
            }

            string modelo = grid.CurrentRow.Cells["Modelo"].Value.ToString();
            decimal precio = Convert.ToDecimal(grid.CurrentRow.Cells["Precio"].Value);
            MessageBox.Show(
                "Producto: " + modelo + "\n" +
                "Precio: " + precio.ToString("C2") + "\n" +
                "Tallas: " + string.Join(", ", elegidas),
                "Selección confirmada");
        }

        protected static DataTable NuevoCatalogo()
        {
            DataTable t = new DataTable();
            t.Columns.Add("Modelo", typeof(string));
            t.Columns.Add("Descripción", typeof(string));
            t.Columns.Add("Precio", typeof(decimal));
            return t;
        }
    }

    // Formulario de DAMAS
    public class FormDamas : FormCalzado
    {
        public FormDamas() : base("Productos - Damas", Catalogo()) { }

        static DataTable Catalogo()
        {
            DataTable t = NuevoCatalogo();
            t.Rows.Add("Zapatilla clásica", "Tacón medio, piel sintética", 699.00m);
            t.Rows.Add("Sandalia casual", "Plataforma baja, suela ligera", 449.00m);
            t.Rows.Add("Bota corta", "Casual, cierre lateral", 899.00m);
            t.Rows.Add("Tenis urbano", "Suela acojinada, uso diario", 799.00m);
            t.Rows.Add("Flat confort", "Ballerina, interior acolchado", 549.00m);
            t.Rows.Add("Mocasín", "Piel sintética, estilo casual", 599.00m);
            return t;
        }
    }

    // Formulario de CABALLEROS
    public class FormCaballeros : FormCalzado
    {
        public FormCaballeros() : base("Productos - Caballeros", Catalogo()) { }

        static DataTable Catalogo()
        {
            DataTable t = NuevoCatalogo();
            t.Rows.Add("Zapato de vestir", "Piel, suela antiderrapante", 899.00m);
            t.Rows.Add("Bota de trabajo", "Casquillo reforzado, resistente", 1099.00m);
            t.Rows.Add("Tenis deportivo", "Ligero, ideal para correr", 849.00m);
            t.Rows.Add("Mocasín casual", "Piel sintética, cómodo", 649.00m);
            t.Rows.Add("Sandalia", "Ajustable, uso diario", 399.00m);
            t.Rows.Add("Choclo formal", "Estilo oxford, acabado brillante", 949.00m);
            return t;
        }
    }
}