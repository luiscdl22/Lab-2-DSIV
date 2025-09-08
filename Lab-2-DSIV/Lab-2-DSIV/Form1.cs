using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

//ESTUDIANTES: AMARO Y D.LEON
namespace Lab_2_DSIV
{
    public partial class FormEntrada : Form
    {
        public FormEntrada()
        {
            InitializeComponent();
        }

        //BTN CALCULAR
        private void btnCalcular_Click(object sender, EventArgs e)
        {
            string nombre = txtNombre.Text;
            string cedula = txtCedula.Text;
            double salario = Convert.ToDouble(txtSalario.Text);

        }

        private void FormEntrada_Load(object sender, EventArgs e)
        {
            btnCalcular.Enabled = false; // Desactivar el botón al cargar el formulario

        }

        //TXT CEDULA
        private void txtCedula_TextChanged(object sender, EventArgs e)
        {
            ValidarCampos();
        }


       
       

        //LBL NOMBRE
        private void lblNombre_Click(object sender, EventArgs e)
        {

        }

        //LBL CEDULA
       
        private void lblCedula_Click(object sender, EventArgs e)
        {

        }

        //LBL SALARIO
        private void lblSalario_Click(object sender, EventArgs e)
        {

        }

        //METODO PARA VALIDAR CAMPOS Y HABILITAR BOTON
        private void ValidarCampos()
        {
            bool habilitado =
                !string.IsNullOrWhiteSpace(txtNombre.Text) &&
                !string.IsNullOrWhiteSpace(txtCedula.Text) &&
                !string.IsNullOrWhiteSpace(txtSalario.Text);

            btnCalcular.Enabled = habilitado;

            if (habilitado)
            {
                // Estilo resaltado
                btnCalcular.BackColor = Color.LimeGreen;
                btnCalcular.ForeColor = Color.White;
                btnCalcular.Font = new Font(btnCalcular.Font, FontStyle.Bold);
            }
            else
            {
                // Estilo normal (por defecto)
                btnCalcular.BackColor = SystemColors.Control;
                btnCalcular.ForeColor = SystemColors.ControlText;
                btnCalcular.Font = new Font(btnCalcular.Font, FontStyle.Regular);
            }
        }

        //TXT NOMBRE
        private void txtNombre_TextChanged(object sender, EventArgs e)
        {
            ValidarCampos();
        }

        //TXT SALARIO
        private void txtSalario_TextChanged(object sender, EventArgs e)
        {
            ValidarCampos();
        }
    }
}
