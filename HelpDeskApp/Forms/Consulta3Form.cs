using HelpDeskApp.Services;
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

namespace HelpDeskApp
{
    public partial class Consulta3Form : Form
    {
        public Consulta3Form()
        {
            InitializeComponent();
        }

        private void btnCargar_Click(object sender, EventArgs e)
        {
            var servicio = new CostoDepartamentoService();
            dgvCostos.DataSource = servicio.ObtenerCostosMensuales();
            dgvCostos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void btnExportar_Click(object sender, EventArgs e)
        {
            if (dgvCostos.Rows.Count == 0)
            {
                MessageBox.Show("No hay datos para exportar.");
                return;
            }

            using (SaveFileDialog sfd = new SaveFileDialog() { Filter = "CSV (*.csv)|*.csv", FileName = "CostosMensuales.csv" })
            {
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    using (StreamWriter sw = new StreamWriter(sfd.FileName))
                    {
                        var headers = dgvCostos.Columns.Cast<DataGridViewColumn>();
                        sw.WriteLine(string.Join(",", headers.Select(column => column.HeaderText)));

                        foreach (DataGridViewRow row in dgvCostos.Rows)
                        {
                            var cells = row.Cells.Cast<DataGridViewCell>().Select(cell => cell.Value?.ToString() ?? "");
                            sw.WriteLine(string.Join(",", cells));
                        }
                    }

                    MessageBox.Show("Archivo exportado correctamente.");
                }
            }
        }
    }
}
