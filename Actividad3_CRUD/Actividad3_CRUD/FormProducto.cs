using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace Actividad3_CRUD
{
    public class FormProducto : Form
    {
        TextBox txtNombre = new TextBox();
        TextBox txtPrecio = new TextBox();
        ComboBox cboProveedor = new ComboBox();
        DataGridView grid = new DataGridView();
        int idSel = 0;

        public FormProducto()
        {
            this.Text = "Registro de Productos";
            this.Size = new Size(820, 520);
            this.StartPosition = FormStartPosition.CenterScreen;
            if (Application.OpenForms.Count > 0) this.Icon = Application.OpenForms[0].Icon;

            Campo("Nombre:", txtNombre, 20);
            Campo("Precio:", txtPrecio, 55);
            Campo("Proveedor:", cboProveedor, 90);
            cboProveedor.DropDownStyle = ComboBoxStyle.DropDownList;

            Boton("Guardar", 420, 20, (s, e) => Guardar());
            Boton("Actualizar", 420, 60, (s, e) => Actualizar());
            Boton("Eliminar", 420, 100, (s, e) => Eliminar());
            Boton("Limpiar", 420, 140, (s, e) => Limpiar());
            Boton("Regresar", 560, 20, (s, e) => this.Close());

            grid.Location = new Point(20, 200);
            grid.Size = new Size(765, 270);
            grid.ReadOnly = true;
            grid.AllowUserToAddRows = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.CellClick += Grid_CellClick;
            this.Controls.Add(grid);

            CargarProveedores();
            Cargar();
        }

        void Campo(string texto, Control c, int y)
        {
            Label l = new Label { Text = texto, Location = new Point(20, y + 3), AutoSize = true };
            c.Location = new Point(110, y);
            c.Width = 250;
            this.Controls.Add(l);
            this.Controls.Add(c);
        }

        void Boton(string texto, int x, int y, EventHandler accion)
        {
            Button b = new Button { Text = texto, Location = new Point(x, y), Size = new Size(110, 30) };
            b.Click += accion;
            this.Controls.Add(b);
        }

        void CargarProveedores()
        {
            cboProveedor.DataSource = Db.Consultar("SELECT IdProveedor, Nombre FROM Proveedor ORDER BY Nombre");
            cboProveedor.DisplayMember = "Nombre";
            cboProveedor.ValueMember = "IdProveedor";
        }

        void Cargar()
        {
            grid.DataSource = Db.Consultar(
                "SELECT p.IdProducto, p.Nombre, p.Precio, p.IdProveedor, pr.Nombre AS Proveedor " +
                "FROM Producto p INNER JOIN Proveedor pr ON pr.IdProveedor = p.IdProveedor " +
                "ORDER BY p.IdProducto");
            grid.Columns["IdProveedor"].Visible = false;
        }

        void Limpiar()
        {
            idSel = 0;
            txtNombre.Clear(); txtPrecio.Clear();
            if (cboProveedor.Items.Count > 0) cboProveedor.SelectedIndex = 0;
            txtNombre.Focus();
        }

        bool Validar(out decimal precio)
        {
            precio = 0;
            if (txtNombre.Text.Trim() == "")
            {
                MessageBox.Show("El nombre es obligatorio.", "Aviso");
                return false;
            }
            if (!decimal.TryParse(txtPrecio.Text, out precio) || precio < 0)
            {
                MessageBox.Show("Escribe un precio válido.", "Aviso");
                return false;
            }
            if (cboProveedor.SelectedValue == null)
            {
                MessageBox.Show("Primero registra un proveedor.", "Aviso");
                return false;
            }
            return true;
        }

        void Guardar()
        {
            decimal precio;
            if (!Validar(out precio)) return;
            try
            {
                Db.Ejecutar("INSERT INTO Producto (Nombre, Precio, IdProveedor) VALUES (@nom, @pre, @prov)",
                    new SqlParameter("@nom", txtNombre.Text.Trim()),
                    new SqlParameter("@pre", precio),
                    new SqlParameter("@prov", cboProveedor.SelectedValue));
                MessageBox.Show("Producto guardado correctamente.", "Éxito");
                Limpiar(); Cargar();
            }
            catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
        }

        void Actualizar()
        {
            if (idSel == 0) { MessageBox.Show("Selecciona un producto de la tabla."); return; }
            decimal precio;
            if (!Validar(out precio)) return;
            try
            {
                Db.Ejecutar("UPDATE Producto SET Nombre=@nom, Precio=@pre, IdProveedor=@prov WHERE IdProducto=@id",
                    new SqlParameter("@nom", txtNombre.Text.Trim()),
                    new SqlParameter("@pre", precio),
                    new SqlParameter("@prov", cboProveedor.SelectedValue),
                    new SqlParameter("@id", idSel));
                MessageBox.Show("Producto actualizado correctamente.", "Éxito");
                Limpiar(); Cargar();
            }
            catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
        }

        void Eliminar()
        {
            if (idSel == 0) { MessageBox.Show("Selecciona un producto de la tabla."); return; }
            if (MessageBox.Show("¿Eliminar este producto?", "Confirmar", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            try
            {
                Db.Ejecutar("DELETE FROM Producto WHERE IdProducto=@id", new SqlParameter("@id", idSel));
                MessageBox.Show("Producto eliminado correctamente.", "Éxito");
                Limpiar(); Cargar();
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo eliminar (¿tiene compras registradas?): " + ex.Message);
            }
        }

        void Grid_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow f = grid.Rows[e.RowIndex];
            idSel = Convert.ToInt32(f.Cells["IdProducto"].Value);
            txtNombre.Text = f.Cells["Nombre"].Value.ToString();
            txtPrecio.Text = f.Cells["Precio"].Value.ToString();
            cboProveedor.SelectedValue = Convert.ToInt32(f.Cells["IdProveedor"].Value);
        }
    }
}