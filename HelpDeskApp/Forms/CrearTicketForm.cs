using HelpDeskApp.DataAccess;
using HelpDeskApp.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HelpDeskApp.Forms
{
    public partial class CrearTicketForm : Form
    {
        public CrearTicketForm()
        {
            InitializeComponent();
        }

        private void CrearTicketForm_Load(object sender, EventArgs e)
        {
            CargarCombo("SELECT DepartamentoID, Nombre FROM Departamentos", cmbDepartamento);
            CargarCombo("SELECT ServicioID, Nombre FROM Servicios", cmbServicio);
            CargarCombo("SELECT PrioridadID, Nombre FROM Prioridades", cmbPrioridad);
        }

        private void CargarCombo(string query, ComboBox combo)
        {
            combo.DisplayMember = "Nombre";
            combo.ValueMember = "ID";
            var dt = new DataTable();

            using (var conn = DbConnectionHelper.GetConnection())
            {
                conn.Open();
                using (var cmd = new SqlCommand(query, conn))
                using (var da = new SqlDataAdapter(cmd))
                {
                    da.Fill(dt);
                }
            }
            dt.Columns[0].ColumnName = "ID";
            dt.Columns[1].ColumnName = "Nombre";
            combo.DataSource = dt;
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTitulo.Text))
            {
                MessageBox.Show("Escriba un titulo.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtDescripcion.Text))
            {
                MessageBox.Show("Escriba un Comentario.");
                return;
            }
            var depId = (int)cmbDepartamento.SelectedValue;
            var servId = (int)cmbServicio.SelectedValue;
            var prioridadId = (int)cmbPrioridad.SelectedValue;
            var titulo = txtTitulo.Text.Trim();
            var descripcion = txtDescripcion.Text.Trim();

            var servicio = new TicketService();
            servicio.CrearNuevoTicket(depId, servId, prioridadId, titulo, descripcion, Sesion.Actual.EmpleadoID);

            MessageBox.Show("Ticket registrado correctamente.");
            this.Close();
        }
    }
}
