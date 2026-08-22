using HelpDeskApp.Forms;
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
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            if (Sesion.Actual != null)
            {
                lblBienvenida.Text = $"Bienvenido, {Sesion.Actual.NombreCompleto}";

                if (Sesion.Actual.EsTecnico)
                {
                    btnCrearTicket.Visible = false;
                    btnAsignar.Visible = false;
                    btnEstado.Visible = true;
                }
                else if(Sesion.Actual.DepartamentoID==1)
                {
                    btnCrearTicket.Visible = true;
                    btnAsignar.Visible = true;
                    btnEstado.Visible = true;
                }
                else
                {
                    btnCrearTicket.Visible = true;
                    btnAsignar.Visible = false;
                    btnEstado.Visible = true;
                }
            }
        }

        private void btnConsulta1_Click(object sender, EventArgs e)
        {
            var consulta1 = new Consulta1Form();
            consulta1.ShowDialog();
        }

        private void btnProbarConexion_Click(object sender, EventArgs e)
        {
            try
            {
                using (var conn = HelpDeskApp.DataAccess.DbConnectionHelper.GetConnection())
                {
                    conn.Open();
                    MessageBox.Show("¡Conexión exitosa!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error de conexión: " + ex.Message);
            }
        }

        private void btnConsulta2_Click(object sender, EventArgs e)
        {
            var consulta2 = new Consulta2Form();
            consulta2.ShowDialog();
        }

        private void btnConsulta3_Click(object sender, EventArgs e)
        {
            var consulta3 = new Consulta3Form();
            consulta3.ShowDialog();
        }

        private void btnCrearTicket_Click(object sender, EventArgs e)
        {
            var form = new CrearTicketForm();
            form.ShowDialog();
        }

        private void btnAsignar_Click(object sender, EventArgs e)
        {
            var form = new AsignarTecnicoForm();
            form.ShowDialog();
        }

        private void btnEstado_Click(object sender, EventArgs e)
        {
            var form = new CambiarEstadoForm();
            form.ShowDialog();
        }
    }
}
