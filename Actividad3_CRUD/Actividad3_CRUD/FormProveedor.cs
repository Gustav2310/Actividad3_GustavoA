using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace Actividad3_CRUD
{
    public class FormProveedor : Form
    {
        TextBox txtNif = new TextBox();
        TextBox txtNombre = new TextBox();
        TextBox txtDireccion = new TextBox();
        DataGridView grid = new DataGridView();
        int idSel = 0;

        public FormProveedor()
        {
            this.Text = "Registro de Proveedores";
            this.Size = new Size(820, 520);
            this.StartPosition = FormStartPosition.CenterScreen;
            if (Application.OpenForms.Count > 0) this.Icon = Application.OpenForms[0].Icon;

            Campo("NIF:", txtNif, 20);
            Campo("Nombre:", txtNombre, 55);
            Campo("Dirección:", txtDireccion, 90);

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

        void Cargar()
        {
            grid.DataSource = Db.Consultar(
                "SELECT IdProveedor, Nif, Nombre, Direccion FROM Proveedor ORDER BY IdProveedor");
        }

        void Limpiar()
        {
            idSel = 0;
            txtNif.Clear(); txtNombre.Clear(); txtDireccion.Clear();
            txtNif.Focus();
        }

        bool Validar()
        {
            if (txtNif.Text.Trim() == "" || txtNombre.Text.Trim() == "")
            {
                MessageBox.Show("NIF y Nombre son obligatorios.", "Aviso");
                return false;
            }
            return true;
        }

        SqlParameter[] Parametros()
        {
            return new SqlParameter[]
            {
                new SqlParameter("@nif", txtNif.Text.Trim()),
                new SqlParameter("@nom", txtNombre.Text.Trim()),
                new SqlParameter("@dir", txtDireccion.Text.Trim()),
                new SqlParameter("@id", idSel)
            };
        }

        void Guardar()
        {
            if (!Validar()) return;
            try
            {
                Db.Ejecutar("INSERT INTO Proveedor (Nif, Nombre, Direccion) VALUES (@nif, @nom, @dir)", Parametros());
                MessageBox.Show("Proveedor guardado correctamente.", "Éxito");
                Limpiar(); Cargar();
            }
            catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
        }

        void Actualizar()
        {
            if (idSel == 0) { MessageBox.Show("Selecciona un proveedor de la tabla."); return; }
            if (!Validar()) return;
            try
            {
                Db.Ejecutar("UPDATE Proveedor SET Nif=@nif, Nombre=@nom, Direccion=@dir WHERE IdProveedor=@id", Parametros());
                MessageBox.Show("Proveedor actualizado correctamente.", "Éxito");
                Limpiar(); Cargar();
            }
            catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
        }

        void Eliminar()
        {
            if (idSel == 0) { MessageBox.Show("Selecciona un proveedor de la tabla."); return; }
            if (MessageBox.Show("¿Eliminar este proveedor?", "Confirmar", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            try
            {
                Db.Ejecutar("DELETE FROM Proveedor WHERE IdProveedor=@id", new SqlParameter("@id", idSel));
                MessageBox.Show("Proveedor eliminado correctamente.", "Éxito");
                Limpiar(); Cargar();
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo eliminar (¿tiene productos asociados?): " + ex.Message);
            }
        }

        void Grid_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow f = grid.Rows[e.RowIndex];
            idSel = Convert.ToInt32(f.Cells["IdProveedor"].Value);
            txtNif.Text = f.Cells["Nif"].Value.ToString();
            txtNombre.Text = f.Cells["Nombre"].Value.ToString();
            txtDireccion.Text = f.Cells["Direccion"].Value.ToString();
        }
    }
}