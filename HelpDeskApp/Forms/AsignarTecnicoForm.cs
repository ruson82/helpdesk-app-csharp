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
    public partial class AsignarTecnicoForm : Form
    {
        public AsignarTecnicoForm()
        {
            InitializeComponent();
        }

        private void AsignarTecnicoForm_Load(object sender, EventArgs e)
        {
            var servicio = new AsignacionService();

            dgvTickets.DataSource = servicio.ObtenerTicketsNoAsignados();
            dgvTickets.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            var tecnicos = servicio.ObtenerTecnicos();
            cmbTecnico.DisplayMember = "NombreCompleto";
            cmbTecnico.ValueMember = "EmpleadoID";
            cmbTecnico.DataSource = tecnicos;
        }

        private void btnAsignar_Click(object sender, EventArgs e)
        {
            if (dgvTickets.CurrentRow == null)
            {
                MessageBox.Show("Seleccione un ticket.");
                return;
            }

            int ticketId = (int)dgvTickets.CurrentRow.Cells["TicketID"].Value;
            int tecnicoId = (int)cmbTecnico.SelectedValue;
            int asignadorId = Sesion.Actual.EmpleadoID;

            var servicio = new AsignacionService();
            servicio.AsignarTecnico(ticketId, tecnicoId, asignadorId);

            MessageBox.Show("Técnico asignado correctamente.");
            this.Close();
        }
    }
}
