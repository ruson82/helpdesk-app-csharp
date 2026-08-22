using HelpDeskApp.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Collections.Specialized.BitVector32;

namespace HelpDeskApp.Forms
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private void btnIngresar_Click(object sender, EventArgs e)
        {
            string usuario = txtUsuario.Text.Trim();
            string clave = txtClave.Text.Trim();

            if (usuario == "admin" && clave == "12345")
            {
                Sesion.Actual = new EmpleadoLogin
                {
                    EmpleadoID = 1,
                    NombreCompleto = "Administrador",
                    EsTecnico = false,
                    DepartamentoID = 1
                };
                var main = new Form1();
                this.Hide();
                main.ShowDialog();
                this.Close();
            }
            else if (usuario == "tecnico" && clave == "12345")
            {
                Sesion.Actual = new EmpleadoLogin
                {
                    EmpleadoID = 2,
                    NombreCompleto = "Técnico",
                    EsTecnico = true,
                    DepartamentoID = 1
                };
                var main = new Form1();
                this.Hide();
                main.ShowDialog();
                this.Close();
            }
            else if (usuario == "empleado" && clave == "12345")
            {
                Sesion.Actual = new EmpleadoLogin
                {
                    EmpleadoID = 3,
                    NombreCompleto = "Empleado",
                    EsTecnico = false,
                    DepartamentoID = 2
                };
                var main = new Form1();
                this.Hide();
                main.ShowDialog();
                this.Close();
            }
            else
            {
                lblError.Text = "Usuario o clave incorrectos.";
            }
            
        }
    }
}
