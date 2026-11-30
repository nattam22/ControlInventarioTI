using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using System.Data.SqlClient;
using System.Linq.Expressions;

namespace ControlInventarioTI
{
    /// <summary>
    /// Lógica de interacción para Modificar.xaml
    /// </summary>
    public partial class Modificar : Window
    {
        SqlConnection conexion;
        public Modificar(SqlConnection conn)
        {
            InitializeComponent();
            this.conexion = conn;
            panel.Visibility = Visibility.Hidden;
        }
     
        private void btnBuscar_Click(object sender, RoutedEventArgs e)
        { 
            SqlCommand cdm;
            txtMarca.Text = ""; txtModelo.Text = ""; txtEquipo.Text = ""; txtCompra.Text = ""; txtPrecio.Text = "";
            panel.Visibility = Visibility.Visible;
            try
            {
                int id = Convert.ToInt32(txtID.Text);
                string sql = "SELECT * FROM Equipos WHERE Id= " + id ;
                cdm = new SqlCommand(sql, conexion);
            
            }
            catch
            {
                MessageBox.Show("El ID debe ser un numero, por favor verifique");
                return;
            }
            try
            {
                SqlDataReader reader = cdm.ExecuteReader();
                if (reader.Read())
                {
                    panel.Visibility = Visibility.Visible;
                    txtMarca.Text = reader.GetString(1);
                    txtModelo.Text = reader.GetString(2).ToString();
                    txtEquipo.Text = reader.GetString(3).ToString();
<<<<<<< Updated upstream
                    txtCompra.Text = reader.GetString(4);
                    txtPrecio.Text = reader.GetDouble(5).ToString();
                    reader.Close(); 
=======
                    txtCompra.Text = reader.GetString(4).ToString();
                    txtPrecio.Text = reader.GetDouble(5).ToString();
                    reader.Close();
>>>>>>> Stashed changes
                    txtID.IsReadOnly = true;
                }
                else
                {
                    MessageBox.Show("No existe ningun registro con ese ID\n\n");
                    reader.Close();
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("No existe ningun registro con ese ID\n\n" + ex.Message);
            }
        }
        
    
        private void btnGuardar_Click(object sender, RoutedEventArgs e)
        {
            int id;
            double precio;
            try
            {
                id = Convert.ToInt32(txtID.Text);
                string marca = txtMarca.Text;
                string modelo = txtModelo.Text;
                string tipoEquipo = txtEquipo.Text;
                string fechaCompra = txtCompra.Text;
                precio = Convert.ToDouble(txtPrecio.Text);

                string sql = "UPDATE Equipos SET marca=@marca, modelo=@modelo, tipoEquipo=@tipoEquipo, fechaCompra=@fechaCompra, precio=@precio WHERE Id=@id";

                using (SqlCommand cmd = new SqlCommand(sql, conexion))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.Parameters.AddWithValue("@marca", marca);
                    cmd.Parameters.AddWithValue("@modelo", modelo);
                    cmd.Parameters.AddWithValue("@tipoEquipo", tipoEquipo);
                    cmd.Parameters.AddWithValue("@fechaCompra", fechaCompra);
                    cmd.Parameters.AddWithValue("@precio", precio);
                    try
                    {
                        int reg = cmd.ExecuteNonQuery();
                        MessageBox.Show("Se a modificado el registro con ID: " + id);
                        this.Close();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Ese registro no existe, por favor verifique" + ex.Message);

                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("El ID y el precio deben ser numeros, por favor verifique" + ex.Message);
            }
        }

        private void btnCancelar_Click(object sender, RoutedEventArgs e)
        {
          
          txtMarca.Text = "";
          txtModelo.Text = "";
          txtEquipo.Text = "";
          txtCompra.Text = "";
          txtPrecio.Text = "";
            panel.Visibility = Visibility.Collapsed;
            txtID.Text = ""; txtID.IsReadOnly = false;
        }

        private void txtMarca_TextChanged(object sender, TextChangedEventArgs e)
        {

        }

        private void txtModelo_TextChanged(object sender, TextChangedEventArgs e)
        {

        }

        private void txtEquipo_TextChanged(object sender, TextChangedEventArgs e)
        {

        }

        private void txtCompra_TextChanged(object sender, TextChangedEventArgs e)
        {

        }

        private void txtPrecio_TextChanged(object sender, TextChangedEventArgs e)
        {

        }

        private void txtID_TextChanged(object sender, TextChangedEventArgs e)
        {

        }
    }
}
