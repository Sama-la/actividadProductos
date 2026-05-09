using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static actividadProductos.Form1;

namespace actividadProductos
{
    public partial class Form3 : Form
    {
        Form1 objFormilario1;
        int idmodificar;
        public Form3(Form1 formulario1)
        {
            InitializeComponent();
            objFormilario1=formulario1;


            inicializarCajas();
            
        }
        private void inicializarCajas()
        {
          nombre.Text="";
            precio.Text="";
            cantidad.Text="";
            idmodificar = 0;
        }

        private void agregar_Click(object sender, EventArgs e)
        {
            int id = 0;
            string nombreProducto;
            float precioProducto;
            int cantidadProducto;

            nombreProducto = nombre.Text;
            precioProducto = float.Parse(precio.Text);
            cantidadProducto = int.Parse(cantidad.Text);
            id = objFormilario1.obtenerTamañoLista() + 1;

            Producto nuevoProducto = new Producto(nombreProducto, precioProducto, cantidadProducto, id);
            objFormilario1.agregarNuevoRegistro(nuevoProducto);
            inicializarCajas();
        }
    }

   
    }
