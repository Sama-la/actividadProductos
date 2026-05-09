using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace actividadProductos
{
    public partial class Form1 : Form
    {
        /// <summary>
        /// samantha Languren Bazaldua
        /// 7/05/2026
        /// </summary>
        /// 

        List<Producto> listaP = new List<Producto>();
        private DataGridView dosd;
        private BindingSource unob;
        public Form1()
        {
            InitializeComponent();
            dosD=new DataGridView();

            unoB=new BindingSource();
            this .Controls.Add(dosD);
            dosD.Dock=DockStyle.Fill;
            iniciar();
        }

        public class Producto
        {
            public string Nombre { get; set; }
            public float Precio { get; set; }
            public int Cantidad { get; set; }
           public int Id { get; set; }

            public Producto(string nombre, float precio, int cantidad, int id)
            {
                Nombre = nombre;
                Precio = precio;
                Cantidad = cantidad;
                Id = id;
            }
            

            
        }

        public void iniciar()
        {
          listaP.Add(new Producto("menta", 25, 5, 1));
          listaP.Add(new Producto("citronela", 30, 10, 2));
          listaP.Add(new Producto("lavanda", 20, 8, 3));
            listaP.Add(new Producto("eucalipto", 35.00f, 12, 4));

            unoB.DataSource=listaP;
            dosD.DataSource=unoB;

            dosD.AutoSizeColumnsMode=DataGridViewAutoSizeColumnsMode.Fill;
            dosD.SelectionMode=DataGridViewSelectionMode.FullRowSelect;
            dosD.AllowUserToAddRows=false;
            dosD.AllowUserToDeleteRows=true;

            dosD.Columns["id"].HeaderText="ID";
                dosD.Columns["nombre"].HeaderText="Nombre";
                dosD.Columns["precio"].HeaderText="Precio";
                dosD.Columns["cantidad"].HeaderText="Cantidad";



        }
        public void actualizarLista(Producto registroModificado)
        {
            Producto datosModif=listaP.FirstOrDefault(p => p.Id == registroModificado.Id);
            datosModif.Nombre=registroModificado.Nombre;
            datosModif.Precio=registroModificado.Precio;
            datosModif.Cantidad=registroModificado.Cantidad;
            unoB.ResetBindings(false);
        }

        public Producto obtenerRegistroSeleccionado()
        {
           return(Producto)dosD.CurrentRow.DataBoundItem;
        }

        public void agregarNuevoRegistro(Producto   RegistroModificado)
        {
            listaP.Add(RegistroModificado);
            unoB.ResetBindings(false);
         
        }

        private void modificar_Click(object sender, EventArgs e)
        {
            modificar objfor= new modificar(this);
            objfor.ShowDialog();
        }

        private void eliminar_Click(object sender, EventArgs e)
        {
            Producto datosEliminar= (Producto)dosD.CurrentRow.DataBoundItem;
            DialogResult resultado = MessageBox.Show("¿Desea eliminar el producto?", "Confirmar eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (resultado == DialogResult.Yes)
            {
                listaP.Remove(datosEliminar);
                unoB.ResetBindings(false);
            }
        }

        public int obtenerTamañoLista()
        {
            return listaP.Count;
        }

        private void agregar_Click(object sender, EventArgs e)
        {
            Form3 objform3= new Form3(this);
            objform3.ShowDialog();
        }
    }
}
