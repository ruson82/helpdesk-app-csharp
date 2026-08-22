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

namespace HelpDeskApp
{
    public partial class Consulta2Form : Form
    {
        public Consulta2Form()
        {
            InitializeComponent();
        }

        private void btnRefrescar_Click(object sender, EventArgs e)
        {
            var servicio = new BacklogService();
            dgvBacklog.DataSource = servicio.ObtenerResumenBacklog();
            dgvBacklog.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void Consulta2Form_Load(object sender, EventArgs e)
        {

        }
    }
}
