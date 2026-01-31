using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private bool CamposVacios()
        {
            if (string.IsNullOrWhiteSpace(txtID.Text) ||
                string.IsNullOrWhiteSpace(txtNombre.Text) ||
                string.IsNullOrWhiteSpace(txtApellidos.Text) ||
                string.IsNullOrWhiteSpace(txtDirección.Text) ||
                string.IsNullOrWhiteSpace(txtTeléfono.Text) ||
                string.IsNullOrWhiteSpace(txtEmail.Text) ||
                string.IsNullOrWhiteSpace(txtCargo.Text) ||
                string.IsNullOrWhiteSpace(txtSalario.Text) ||
                cmbGenero.SelectedIndex == -1)
            {
                MessageBox.Show("Todos los campos son obligatorios",
                                "Advertencia",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                return true;
            }
            return false;
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (CamposVacios()) return;

            SaveFileDialog guardar = new SaveFileDialog();
            guardar.Filter = "Archivo de texto | *.txt";

            if (guardar.ShowDialog() == DialogResult.OK)
            {
                using (StreamWriter sw = new StreamWriter(guardar.FileName))
                {
                    sw.WriteLine("ID\tNombre\tApellidos\tDirección\tTeléfono\tEmail\tCargo\tSalario\tFecha Ingreso\tGénero");
                    sw.WriteLine($"{txtID.Text}\t{txtNombre.Text}\t{txtApellidos.Text}\t{txtDirección.Text}\t" +
                                 $"{txtTeléfono.Text}\t{txtEmail.Text}\t{txtCargo.Text}\t{txtSalario.Text}\t" +
                                 $"{dtpFechaIngreso.Value.ToShortDateString()}\t{cmbGenero.Text}");
                }

                MessageBox.Show("Archivo guardado correctamente",
                                "Éxito",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information);
            }
        }

        private void btnAbrir_Click(object sender, EventArgs e)
        {
            OpenFileDialog abrir = new OpenFileDialog();
            abrir.Filter = "Archivo de texto | *.txt";

            if (abrir.ShowDialog() == DialogResult.OK)
            {
                System.Diagnostics.Process.Start("notepad.exe", abrir.FileName);
            }
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            DialogResult salir = MessageBox.Show(
       "¿Desea salir de la aplicación?",
       "Confirmar salida",
       MessageBoxButtons.YesNo,
       MessageBoxIcon.Question);

            if (salir == DialogResult.Yes)
            {
                Application.Exit();
            }
        }
    }
}
