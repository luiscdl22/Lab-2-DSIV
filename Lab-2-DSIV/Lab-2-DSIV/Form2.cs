//Integrantes del proyecto Luis Deleon 3-750-2425
//                       Traly Amaro E-8-215994
//Grupo:1GS123

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lab_2_DSIV
{
    public partial class FormResultados : Form
    {
        public FormResultados(string Nombre, string Cedula, double Salario)
        {
            InitializeComponent();
            CalcularISR (Nombre , Cedula, Salario);
        }

           void CalcularISR (string Nombre, string Cedula, double Salario)
        {
            double SeguroSocial = CalcularSeguroS(Salario);
            double SeguroEducativo = CalcularSeguroEducativo(Salario);
            double IngresoAnual = (Salario * 12) - (SeguroSocial * 12) - (SeguroEducativo * 12) + Salario;

            double ISRAnual;

            if (IngresoAnual <= 11000)
            {
                ISRAnual = 0; //porque queda exento
            }
            else if (IngresoAnual <= 50000)
            {
                ISRAnual = (IngresoAnual - 11000) * 0.15; //seria el 15% exento de 11,000
            }
            else
            {
                ISRAnual = 5850 + (IngresoAnual - 50000) * 0.25; //seria el 25% exento de 58,50
            }
            double ISRMensual = ISRAnual / 12;
            double SalarioNeto = Salario - ISRMensual - SeguroSocial - SeguroEducativo;

            lblEmpleadoCaption.Text = "Nombre: " + Nombre;
            lblCedulaCaption.Text =  "Cédula: " + Cedula;
            lblSECaption.Text = "Seguro Educativo Mensual: B/. " + SeguroEducativo.ToString("F2");
            lblSSCaption.Text = "Seguro Social Mensual: B/. " + SeguroSocial.ToString("F2");
            lblISRCaption.Text = "ISR Mensual: B/. " + ISRMensual.ToString("F2");
            lblNetoCaption.Text = "Salario Neto Mensual: B/. " + SalarioNeto.ToString("F2");
           
        }
        private double CalcularSeguroS(double Salario)
        {
            // Calculo del Seguro Social
            return Salario * 0.0975;
        }
        private double CalcularSeguroEducativo(double Salario)
        {
            // Calculo del Seguro Educativo
            return Salario * 0.0125;
        }
        private void lblSECaption_Click(object sender, EventArgs e)
        {

        }
    }
}