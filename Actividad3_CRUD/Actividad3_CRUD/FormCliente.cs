using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace Actividad3_CRUD
{
    public class FormCliente : Form
    {
        TextBox txtDni = new TextBox();
        TextBox txtNombre = new TextBox();
        TextBox txtApellidos = new TextBox();
        TextBox txtTelefono = new TextBox();
        TextBox txtEmail = new TextBox();
        DateTimePicker dtpNac = new DateTimePicker();
        DataGridView grid = new DataGridView();
        int idSel = 0;

        public FormCliente()
        {
            this.Text = "Registro de Clientes";
            this.Size = new Size(820, 580);
            this.StartPosition = FormStartPosition.CenterScreen;
            if (Application.OpenForms.Count > 0) this.Icon = Application.OpenForms[0].Icon;

            Campo("DNI:", txtDni, 20);
            Campo("Nombre:", txtNombre, 55);
            Campo("Apellidos:", txtApellidos, 90);
            Campo("Nacimiento:", dtpNac, 125);
            Campo("Teléfono:", txtTelefono, 160);
            Campo("Email:", txtEmail, 195);
            dtpNac.Format = DateTimePickerFormat.Short;
            dtpNac.ShowCheckBox = true;
            dtpNac.Checked = false;

            Boton("Guardar", 420, 20, (s, e) => Guardar());
            Boton("Actualizar", 420, 60, (s, e) => Actualizar());
            Boton("Eliminar", 420, 100, (s, e) => Eliminar());
            Boton("Limpiar", 420, 140, (s, e) => Limpiar());
            Boton("Regresar", 420, 180, (s, e) => this.Close());

            grid.Location = new Point(20, 240);
            grid.Size = new Size(765, 290);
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
                "SELECT IdCliente, Dni, Nombre, Apellidos, FechaNacimiento, Telefono, Email FROM Cliente ORDER BY IdCliente");
        }

        void Limpiar()
        {
            idSel = 0;
            txtDni.Clear(); txtNombre.Clear(); txtApellidos.Clear();
            txtTelefono.Clear(); txtEmail.Clear();
            dtpNac.Checked = false;
            txtDni.Focus();
        }

        bool Validar()
        {
            if (txtDni.Text.Trim() == "" || txtNombre.Text.Trim() == "" || txtApellidos.Text.Trim() == "")
            {
                MessageBox.Show("DNI, Nombre y Apellidos son obligatorios.", "Aviso");
                return false;
            }
            return true;
        }

        SqlParameter[] Parametros()
        {
            return new SqlParameter[]
            {
                new SqlParameter("@dni", txtDni.Text.Trim()),
                new SqlParameter("@nom", txtNombre.Text.Trim()),
                new SqlParameter("@ape", txtApellidos.Text.Trim()),
                new SqlParameter("@fec", dtpNac.Checked ? (object)dtpNac.Value.Date : DBNull.Value),
                new SqlParameter("@tel", txtTelefono.Text.Trim()),
                new SqlParameter("@mail", txtEmail.Text.Trim()),
                new SqlParameter("@id", idSel)
            };
        }

        void Guardar()
        {
            if (!Validar()) return;
            try
            {
                Db.Ejecutar(
                    "INSERT INTO Cliente (Dni, Nombre, Apellidos, FechaNacimiento, Telefono, Email) " +
                    "VALUES (@dni, @nom, @ape, @fec, @tel, @mail)", Parametros());
                MessageBox.Show("Cliente guardado correctamente.", "Éxito");
                Limpiar(); Cargar();
            }
            catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
        }

        void Actualizar()
        {
            if (idSel == 0) { MessageBox.Show("Selecciona un cliente de la tabla."); return; }
            if (!Validar()) return;
            try
            {
                Db.Ejecutar(
                    "UPDATE Cliente SET Dni=@dni, Nombre=@nom, Apellidos=@ape, FechaNacimiento=@fec, " +
                    "Telefono=@tel, Email=@mail WHERE IdCliente=@id", Parametros());
                MessageBox.Show("Cliente actualizado correctamente.", "Éxito");
                Limpiar(); Cargar();
            }
            catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
        }

        void Eliminar()
        {
            if (idSel == 0) { MessageBox.Show("Selecciona un cliente de la tabla."); return; }
            if (MessageBox.Show("¿Eliminar este cliente?", "Confirmar", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            try
            {
                Db.Ejecutar("DELETE FROM Cliente WHERE IdCliente=@id", new SqlParameter("@id", idSel));
                MessageBox.Show("Cliente eliminado correctamente.", "Éxito");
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
            idSel = Convert.ToInt32(f.Cells["IdCliente"].Value);
            txtDni.Text = f.Cells["Dni"].Value.ToString();
            txtNombre.Text = f.Cells["Nombre"].Value.ToString();
            txtApellidos.Text = f.Cells["Apellidos"].Value.ToString();
            txtTelefono.Text = f.Cells["Telefono"].Value.ToString();
            txtEmail.Text = f.Cells["Email"].Value.ToString();
            object fec = f.Cells["FechaNacimiento"].Value;
            if (fec == null || fec == DBNull.Value) dtpNac.Checked = false;
            else { dtpNac.Checked = true; dtpNac.Value = Convert.ToDateTime(fec); }
        }
    }
}