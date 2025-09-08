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
            double SeguroSocial = CalcularSeguroSocial ( Salario );
            double 
        }
        private void lblSECaption_Click(object sender, EventArgs e)
        {

        }
    }
}
