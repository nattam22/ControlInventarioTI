using System;
using System.Collections.Generic;
using System.Data.SqlClient;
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

namespace ControlInventarioTI
{
    /// <summary>
    /// Lógica de interacción para Buscar.xaml
    /// </summary>
    public partial class Buscar : Window
    {
        SqlConnection conexion;

        public Buscar(SqlConnection conn)
        {
            InitializeComponent();
            this.conexion = conn;
        }

        private void btnBuscar_Click(object sender, RoutedEventArgs e)
        {
            string marcaBuscada = txtMarca.Text.Trim();

            if (string.IsNullOrEmpty(marcaBuscada))
            {
                MessageBox.Show("Por favor ingresa una marca para buscar.", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            List<Equipo> resultados = new List<Equipo>();
            string sql = "SELECT * FROM Equipos WHERE Marca LIKE @marca";

            try
            {
                using (SqlCommand cmd = new SqlCommand(sql, conexion))
                {
                    cmd.Parameters.AddWithValue("@marca", "%" + marcaBuscada + "%");

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Equipo eq = new Equipo();
                            eq.Id = reader.GetInt32(0);
                            eq.marca = reader.GetString(1);
                            eq.modelo = reader.GetString(2);
                            eq.tipoEquipo = reader.GetString(3);
                            eq.fechaCompra = reader.GetString(4);
                            eq.Precio = reader.GetDouble(5);
                            resultados.Add(eq);
                        }
                    }
                }
               
                txtCoincidencias.Text = $"Coincidencias: {resultados.Count}";
                dgResultados.ItemsSource = resultados;

                if (resultados.Count == 0)
                {
                    MessageBox.Show("No se encontraron equipos con la marca: " + marcaBuscada, "Sin resultados", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Error al realizar la búsqueda:\n" + ex.Message, "Error SQL", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnLimpiar_Click(object sender, RoutedEventArgs e)
        {
            txtMarca.Text = "";
            txtCoincidencias.Text = "Coincidencias: 0";
            dgResultados.ItemsSource = null;
        }

        private void btnCerrar_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}