using System;
using System.Drawing;
using System.Windows.Forms;

namespace Actividad3_CRUD
{
    public class FormClave : Form
    {
        TextBox txtClave = new TextBox();

        public FormClave()
        {
            this.Text = "Acceso al Registro";
            this.Size = new Size(340, 190);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            if (Application.OpenForms.Count > 0) this.Icon = Application.OpenForms[0].Icon;

            Label l = new Label { Text = "Ingresa la contraseña:", Location = new Point(20, 20), AutoSize = true };
            txtClave.Location = new Point(20, 50);
            txtClave.Width = 280;
            txtClave.UseSystemPasswordChar = true;

            Button btnAceptar = new Button { Text = "Aceptar", Location = new Point(20, 95), Size = new Size(130, 32) };
            Button btnCancelar = new Button { Text = "Cancelar", Location = new Point(170, 95), Size = new Size(130, 32) };

            btnAceptar.Click += (s, e) =>
            {
                if (txtClave.Text == "1234")
                {
                    this.DialogResult = DialogResult.OK;
                }
                else
                {
                    MessageBox.Show("Contraseña incorrecta.", "Acceso denegado");
                    txtClave.Clear();
                    txtClave.Focus();
                }
            };
            btnCancelar.Click += (s, e) => this.DialogResult = DialogResult.Cancel;

            this.AcceptButton = btnAceptar;
            this.CancelButton = btnCancelar;
            this.Controls.AddRange(new Control[] { l, txtClave, btnAceptar, btnCancelar });
        }
    }
}