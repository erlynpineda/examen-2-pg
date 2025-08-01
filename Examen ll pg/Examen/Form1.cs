using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Examen
{
    public partial class Form1: Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void cmbTipoTour_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch (cmbTipoTour.SelectedItem.ToString())
            {
                case "Tour guiado":
                    pbImagenTour.Image = Properties.Resources.Guiado;
                    break;
                case "Tour extremo":
                    pbImagenTour.Image = Properties.Resources.extremo;
                    break;
                case "Tour educativo":
                    pbImagenTour.Image = Properties.Resources.escolar;
                    break;
            }
            switch (cmbTipoTour.SelectedItem.ToString())
            {
                case "Tour guiado":
                    lblTipoSeleccionado.Text = "Tour guiado";
                    break;
                case "Tour extremo":
                    lblTipoSeleccionado.Text = "Tour extremo";
                    break;
                case "Tour educativo":
                    lblTipoSeleccionado.Text = "Tour escolar";
                    break;
            }
        }

        private void btnRegistrarVisita_Click(object sender, EventArgs e)
        {
            if (cmbTipoTour.SelectedItem != null)
            {
                string tipo = cmbTipoTour.SelectedItem.ToString();
                string fecha = dtpFechaVisita.Value.ToShortDateString();
                string resumen = $"{fecha} - {tipo}";
                lstVisitas.Items.Add(resumen);
                lbx.Items.Add(resumen);
            }
            else
            {
                MessageBox.Show("Por favor selecciona un tipo de tour.");
            }
        }

        private void dtpFechaVisita_ValueChanged(object sender, EventArgs e)
        {
            // Obtener la fecha seleccionada del DateTimePicker
string fecha = dtpFechaVisita.Value.ToShortDateString();

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            cmbTipoTour.Items.Add("Tour guiado");
            cmbTipoTour.Items.Add("Tour extremo");
            cmbTipoTour.Items.Add("Tour educativo");

            // Esto es clave para que uno esté seleccionado
            cmbTipoTour.SelectedIndex = 0;
        }

        private void lstVisitas_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
    
