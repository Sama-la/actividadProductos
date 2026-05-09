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
    public partial class modificar : Form
    {
        Form1 objFormulario= new Form1();
        int idmodificar=0;

        public modificar(Form1 formulario1)
        {
            InitializeComponent();
            objFormulario= formulario1;
            inicializarCajas();
        }

        private void inicializarCajas()
        {
            Producto productoSeleccionado = objFormulario.obtenerRegistroSeleccionado();
            nombre.Text = productoSeleccionado.Nombre;
            precio.Text = productoSeleccionado.Precio.ToString();
            cantidad.Text = productoSeleccionado.Cantidad.ToString();
            idmodificar = productoSeleccionado.Id;
        }

        private void modificar_Load(object sender, EventArgs e)
        {
            
        }

        private void guardar_Click(object sender, EventArgs e)
        {
            Producto registroModificado= new Producto(nombre.Text, float.Parse(precio.Text), int.Parse(cantidad.Text), idmodificar);
            objFormulario.actualizarLista(registroModificado);
        }
    }
}
