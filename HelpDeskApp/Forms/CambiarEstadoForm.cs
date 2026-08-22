using HelpDeskApp.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HelpDeskApp.Forms
{
    public partial class CambiarEstadoForm : Form
    {
        public CambiarEstadoForm()
        {
            InitializeComponent();
        }

        private void CambiarEstadoForm_Load(object sender, EventArgs e)
        {
            if (Sesion.Actual.DepartamentoID != 1)

            {          
                    label3.Visible = false;
                    numTiempo.Visible = false;
                    chkPrivado.Visible = false;            
            }

            var servicio = new SeguimientoService();
            dgvTickets.DataSource = servicio.ObtenerMisTickets(Sesion.Actual.EmpleadoID, Sesion.Actual.EsTecnico);
            dgvTickets.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            var estados = servicio.ObtenerEstados();
            cmbNuevoEstado.DisplayMember = "Nombre";
            cmbNuevoEstado.ValueMember = "EstadoID";
            cmbNuevoEstado.DataSource = estados;
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            if (dgvTickets.CurrentRow == null)
            {
                MessageBox.Show("Por favor, selecciona un ticket.");
                return;
            }

            if (cmbNuevoEstado.SelectedItem == null)
            {
                MessageBox.Show("Debes seleccionar un nuevo estado.");
                return;
            }

            int ticketId = (int)dgvTickets.CurrentRow.Cells["TicketID"].Value;
            int nuevoEstado = (int)cmbNuevoEstado.SelectedValue;
            string comentario = txtComentario.Text.Trim();
            int tiempo = (int)numTiempo.Value;
            bool privado = chkPrivado.Checked;

            var servicio = new SeguimientoService();
            servicio.ActualizarEstadoConSeguimiento(ticketId, nuevoEstado, comentario, tiempo, privado, Sesion.Actual.EmpleadoID);

            MessageBox.Show("Estado actualizado y seguimiento registrado.");
            this.Close();
        }
    }
}
