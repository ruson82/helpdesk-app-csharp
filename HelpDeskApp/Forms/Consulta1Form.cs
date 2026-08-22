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
    public partial class Consulta1Form : Form
    {
        public Consulta1Form()
        {
            InitializeComponent();
        }

        private void Consulta1Form_Load(object sender, EventArgs e)
        {

        }

        private void btnCargar_Click(object sender, EventArgs e)
        {
            var servicio = new RankingService();
            dgvRankingTecnicos.DataSource = servicio.ObtenerTopTecnicos();
            dgvRankingTecnicos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }
    }
}
