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
    /// Lógica de interacción para Listar.xaml
    /// </summary>
    public partial class Listar : Window
    {
        SqlConnection conexion;

        public Listar(SqlConnection conn)
        {
            InitializeComponent();
            this.conexion = conn;
            CargarEquipos();
        }

        private void CargarEquipos()
        {
            List<Equipo> listaEquipos = new List<Equipo>();
            string sql = "SELECT * FROM Equipos";

            try
            {
                using (SqlCommand cmd = new SqlCommand(sql, conexion))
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
                        listaEquipos.Add(eq);
                    }
                }
                txtTotalEquipos.Text = $"Registros: {listaEquipos.Count}";
                dgEquipos.ItemsSource = listaEquipos;
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Error al cargar el inventario:\n" + ex.Message, "Error SQL", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnActualizar_Click(object sender, RoutedEventArgs e)
        {
            CargarEquipos();
        }

        private void btnCerrar_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}