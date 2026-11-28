using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace Actividad3_CRUD
{
    public class FormCompra : Form
    {
        ComboBox cboCliente = new ComboBox();
        ComboBox cboProducto = new ComboBox();
        NumericUpDown numCantidad = new NumericUpDown();
        DateTimePicker dtpFecha = new DateTimePicker();
        DataGridView grid = new DataGridView();
        int idSel = 0;

        public FormCompra()
        {
            this.Text = "Registro de Compras";
            this.Size = new Size(900, 540);
            this.StartPosition = FormStartPosition.CenterScreen;
            if (Application.OpenForms.Count > 0) this.Icon = Application.OpenForms[0].Icon;

            Campo("Cliente:", cboCliente, 20);
            Campo("Producto:", cboProducto, 55);
            Campo("Cantidad:", numCantidad, 90);
            Campo("Fecha:", dtpFecha, 125);
            cboCliente.DropDownStyle = ComboBoxStyle.DropDownList;
            cboProducto.DropDownStyle = ComboBoxStyle.DropDownList;
            numCantidad.Minimum = 1;
            numCantidad.Maximum = 1000;
            numCantidad.Value = 1;
            dtpFecha.Format = DateTimePickerFormat.Short;

            Boton("Guardar", 460, 20, (s, e) => Guardar());
            Boton("Actualizar", 460, 60, (s, e) => Actualizar());
            Boton("Eliminar", 460, 100, (s, e) => Eliminar());
            Boton("Limpiar", 460, 140, (s, e) => Limpiar());
            Boton("Regresar", 600, 20, (s, e) => this.Close());

            grid.Location = new Point(20, 200);
            grid.Size = new Size(845, 290);
            grid.ReadOnly = true;
            grid.AllowUserToAddRows = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.CellClick += Grid_CellClick;
            this.Controls.Add(grid);

            CargarCombos();
            Cargar();
        }

        void Campo(string texto, Control c, int y)
        {
            Label l = new Label { Text = texto, Location = new Point(20, y + 3), AutoSize = true };
            c.Location = new Point(110, y);
            c.Width = 300;
            this.Controls.Add(l);
            this.Controls.Add(c);
        }

        void Boton(string texto, int x, int y, EventHandler accion)
        {
            Button b = new Button { Text = texto, Location = new Point(x, y), Size = new Size(110, 30) };
            b.Click += accion;
            this.Controls.Add(b);
        }

        void CargarCombos()
        {
            cboCliente.DataSource = Db.Consultar(
                "SELECT IdCliente, Nombre + ' ' + Apellidos AS NombreCompleto FROM Cliente ORDER BY Nombre");
            cboCliente.DisplayMember = "NombreCompleto";
            cboCliente.ValueMember = "IdCliente";

            cboProducto.DataSource = Db.Consultar("SELECT IdProducto, Nombre FROM Producto ORDER BY Nombre");
            cboProducto.DisplayMember = "Nombre";
            cboProducto.ValueMember = "IdProducto";
        }

        void Cargar()
        {
            grid.DataSource = Db.Consultar(
                "SELECT c.IdCompra, c.IdCliente, c.IdProducto, " +
                "cl.Nombre + ' ' + cl.Apellidos AS Cliente, p.Nombre AS Producto, " +
                "p.Precio, c.Cantidad, p.Precio * c.Cantidad AS Total, c.Fecha " +
                "FROM Compra c " +
                "INNER JOIN Cliente cl ON cl.IdCliente = c.IdCliente " +
                "INNER JOIN Producto p ON p.IdProducto = c.IdProducto " +
                "ORDER BY c.IdCompra");
            grid.Columns["IdCliente"].Visible = false;
            grid.Columns["IdProducto"].Visible = false;
        }

        void Limpiar()
        {
            idSel = 0;
            numCantidad.Value = 1;
            dtpFecha.Value = DateTime.Today;
            if (cboCliente.Items.Count > 0) cboCliente.SelectedIndex = 0;
            if (cboProducto.Items.Count > 0) cboProducto.SelectedIndex = 0;
        }

        bool Validar()
        {
            if (cboCliente.SelectedValue == null || cboProducto.SelectedValue == null)
            {
                MessageBox.Show("Primero registra al menos un cliente y un producto.", "Aviso");
                return false;
            }
            return true;
        }

        SqlParameter[] Parametros()
        {
            return new SqlParameter[]
            {
                new SqlParameter("@cli", cboCliente.SelectedValue),
                new SqlParameter("@pro", cboProducto.SelectedValue),
                new SqlParameter("@fec", dtpFecha.Value.Date),
                new SqlParameter("@can", (int)numCantidad.Value),
                new SqlParameter("@id", idSel)
            };
        }

        void Guardar()
        {
            if (!Validar()) return;
            try
            {
                Db.Ejecutar("INSERT INTO Compra (IdCliente, IdProducto, Fecha, Cantidad) VALUES (@cli, @pro, @fec, @can)", Parametros());
                MessageBox.Show("Compra guardada correctamente.", "Éxito");
                Limpiar(); Cargar();
            }
            catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
        }

        void Actualizar()
        {
            if (idSel == 0) { MessageBox.Show("Selecciona una compra de la tabla."); return; }
            if (!Validar()) return;
            try
            {
                Db.Ejecutar("UPDATE Compra SET IdCliente=@cli, IdProducto=@pro, Fecha=@fec, Cantidad=@can WHERE IdCompra=@id", Parametros());
                MessageBox.Show("Compra actualizada correctamente.", "Éxito");
                Limpiar(); Cargar();
            }
            catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
        }

        void Eliminar()
        {
            if (idSel == 0) { MessageBox.Show("Selecciona una compra de la tabla."); return; }
            if (MessageBox.Show("¿Eliminar esta compra?", "Confirmar", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            try
            {
                Db.Ejecutar("DELETE FROM Compra WHERE IdCompra=@id", new SqlParameter("@id", idSel));
                MessageBox.Show("Compra eliminada correctamente.", "Éxito");
                Limpiar(); Cargar();
            }
            catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
        }

        void Grid_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow f = grid.Rows[e.RowIndex];
            idSel = Convert.ToInt32(f.Cells["IdCompra"].Value);
            cboCliente.SelectedValue = Convert.ToInt32(f.Cells["IdCliente"].Value);
            cboProducto.SelectedValue = Convert.ToInt32(f.Cells["IdProducto"].Value);
            numCantidad.Value = Convert.ToInt32(f.Cells["Cantidad"].Value);
            dtpFecha.Value = Convert.ToDateTime(f.Cells["Fecha"].Value);
        }
    }
}