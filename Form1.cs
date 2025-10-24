using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Ejercicio2._8
{
    public partial class Form1 : Form
    {
        private ColaArreglo miCola;
        public Form1()
        {
            InitializeComponent();
            btnInsertar.Enabled = false;
            btnEliminar.Enabled = false;
            lblEstadoCola.Text = "Estado de la Cola: (No inicializada)";
        }
        private void ActualizarEstado()
        {
            if (miCola != null)
            {
                lblEstadoCola.Text = "Estado de la Cola: " + miCola.MostrarEstado();
            }
        }
        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnInicializar_Click(object sender, EventArgs e)
        {
            if (int.TryParse(txtMaximo.Text, out int capacidad) && capacidad > 0)
            {
                try
                {
                    miCola = new ColaArreglo(capacidad);
                    btnInsertar.Enabled = true;
                    btnEliminar.Enabled = true;
                    txtMaximo.Enabled = false; 
                    btnInicializar.Enabled = false;
                    MessageBox.Show($"Cola inicializada con capacidad para {capacidad} números.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ActualizarEstado();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Error de Inicialización", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Por favor, ingrese un tamaño válido (número entero positivo).", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnInsertar_Click(object sender, EventArgs e)
        {
            if (miCola == null)
            {
                MessageBox.Show("Primero inicializa la cola.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (int.TryParse(txtNumero.Text, out int numero))
            {
                try
                {
                    miCola.Insertar(numero);
                    txtNumero.Clear();
                    ActualizarEstado();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Cola Llena", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Por favor, ingrese un número válido.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (miCola == null)
            {
                MessageBox.Show("Primero inicializa la cola.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                int valorEliminado = miCola.Eliminar();
                MessageBox.Show($"Número eliminado: {valorEliminado}", "Elemento Eliminado", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ActualizarEstado();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Cola Vacía", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
    
}
