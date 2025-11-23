using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Proyectofinal
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void btn_salir_Click(object sender, EventArgs e)
        {
            Ingresar iniciarsesion = new Ingresar();
            iniciarsesion.Show();
            this.Hide(); // Oculta el formulario de login
        }

        private void Form1_Load(object sender, EventArgs e)
        {
           // CargarProductos();
        }

        private void btn_crear_Click(object sender, EventArgs e)
        {
             string nombre = txt_Producto.Text;
             int cantidad = int.Parse(txt_cantidad.Text);
             string codigo = txt_codigo.Text;

             string connectionString = "Server=DESKTOP-FFB2ABK;Database=ProyectoFinal;Trusted_Connection=True;";

             using (SqlConnection conn = new SqlConnection(connectionString))
             {
                 string query = "INSERT INTO Productos (Codigo, Nombre, Cantidad) VALUES (@codigo, @nombre, @cantidad)";

                 SqlCommand cmd = new SqlCommand(query, conn);
                 cmd.Parameters.AddWithValue("@codigo", codigo);
                 cmd.Parameters.AddWithValue("@nombre", nombre);
                 cmd.Parameters.AddWithValue("@cantidad", cantidad);

                 conn.Open();
                 cmd.ExecuteNonQuery();
                 conn.Close();

                 MessageBox.Show("Producto insertado correctamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
             }
        }
         private void CargarProductos()
{
    string connectionString = "Server=DESKTOP-FFB2ABK;Database=ProyectoFinal;Trusted_Connection=True;";

    using (SqlConnection conn = new SqlConnection(connectionString))
    {
        string query = "SELECT Codigo, Nombre, Cantidad, CantidadDefectuosa, TotalProducto FROM Productos";
        SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
        DataTable dt = new DataTable();
        adapter.Fill(dt);
        dgvProductos.DataSource = dt;
    }
}
    }
}
