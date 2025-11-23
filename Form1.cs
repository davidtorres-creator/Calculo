using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Calculo
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

     
        private void Form1_Load(object sender, EventArgs e)
        {

            cmbTipoProducto.Items.Add("Tecnología");
            cmbTipoProducto.Items.Add("Alimento");
            cmbTipoProducto.Items.Add("General");
            cmbTipoProducto.SelectedIndex = 0; 
        }


        private void txtPrecio_KeyPress(object sender, KeyPressEventArgs e)
        {

            if (!char.IsDigit(e.KeyChar) && e.KeyChar != 8 && e.KeyChar != '.' && e.KeyChar != ',')
            {
                e.Handled = true;
            }


            if ((e.KeyChar == '.' || e.KeyChar == ',') && txtPrecio.Text.IndexOfAny(new char[] { '.', ',' }) > -1)
            {
                e.Handled = true;
            }
        }


        private void btnCalcular_Click(object sender, EventArgs e)
        {

            if (string.IsNullOrEmpty(txtNombre.Text))
            {
                MessageBox.Show("Por favor ingrese el nombre del producto");
                txtNombre.Focus();
                return;
            }


            if (string.IsNullOrEmpty(txtPrecio.Text))
            {
                MessageBox.Show("Por favor ingrese el precio del producto");
                txtPrecio.Focus();
                return;
            }


            decimal precio;
            if (!decimal.TryParse(txtPrecio.Text, out precio))
            {
                MessageBox.Show("Por favor ingrese un precio válido (solo números)");
                txtPrecio.Focus();
                txtPrecio.SelectAll();
                return;
            }


            if (precio < 1000)
            {
                MessageBox.Show("El precio debe ser mayor o igual a 1000");
                txtPrecio.Focus();
                txtPrecio.SelectAll();
                return;
            }


            string nombre = txtNombre.Text;
            string tipo = cmbTipoProducto.SelectedItem.ToString();


            Producto producto;
            if (tipo == "Tecnología")
            {
                producto = new ProductoTecnologia(nombre, precio);
            }
            else if (tipo == "Alimento")
            {
                producto = new ProductoAlimento(nombre, precio);
            }
            else
            {
                producto = new Producto(nombre, precio);
            }


            decimal descuento = producto.CalcularDescuento();
            decimal precioFinal = producto.ObtenerPrecioFinal();


            lblResultado.Text = "Producto: " + nombre + "\n" +
                               "Precio Original: " + precio.ToString("C") + "\n" +
                               "Descuento: " + descuento.ToString("C") + "\n" +
                               "Precio Final: " + precioFinal.ToString("C");


            MessageBox.Show("Producto: " + nombre + "\n" +
                           "Precio Original: " + precio.ToString("C") + "\n" +
                           "Descuento: " + descuento.ToString("C") + "\n" +
                           "Precio Final: " + precioFinal.ToString("C"),
                           "Descuento Calculado");
        }

   
        private void txtNombre_TextChanged(object sender, EventArgs e)
        {
        }

 
        private void txtPrecio_TextChanged(object sender, EventArgs e)
        {
        }

   
        private void cmbTipoProducto_SelectedIndexChanged(object sender, EventArgs e)
        {
        }

        
        private void lblResultado_Click(object sender, EventArgs e)
        {
        }

        private void label4_Click(object sender, EventArgs e)
        {
        }

        private void txtPrecio_KeyPress(object sender, EventArgs e)
        {

        }
    }
}