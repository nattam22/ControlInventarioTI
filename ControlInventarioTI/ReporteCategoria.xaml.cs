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
using System.Windows.Forms;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using Microsoft.Reporting.WinForms;

namespace ControlInventarioTI
{
    /// <summary>
    /// Lógica de interacción para ReporteCategoria.xaml
    /// </summary>
    public partial class ReporteCategoria : Window
    {
        SqlConnection conexion;

        public ReporteCategoria(SqlConnection conn)
        {
            InitializeComponent();
            conexion = conn;
        }

        private void btnGenerar_Click(object sender, RoutedEventArgs e)
        {
            string categoriaSeleccionada = cmbCategoria.Text.Trim();

            if (string.IsNullOrEmpty(categoriaSeleccionada))
            {
                System.Windows.MessageBox.Show("Por favor selecciona o escribe una categoría (Tipo de Equipo).", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            IniciaVistaReporte(categoriaSeleccionada);
        }

        private void IniciaVistaReporte(string categoria)
        {
            var reportViewer = new ReportViewer
            {
                ProcessingMode = ProcessingMode.Local,
                Dock = DockStyle.Fill
            };

            List<Equipo> ListaEquipos = conseguirDatosPorCategoria(categoria);

            if (ListaEquipos.Count == 0)
            {
                System.Windows.MessageBox.Show("No hay equipos registrados en la categoría: " + categoria, "Sin datos", MessageBoxButton.OK, MessageBoxImage.Information);
            }

            reportViewer.LocalReport.ReportPath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ReporteCategoria.rdlc");
            reportViewer.LocalReport.DataSources.Clear();
            reportViewer.LocalReport.DataSources.Add(new ReportDataSource("Equipos", ListaEquipos));

            reportViewer.LocalReport.Refresh();
            reportViewer.RefreshReport();

            contenedor.Child = reportViewer;
        }

        private List<Equipo> conseguirDatosPorCategoria(string categoria)
        {
            List<Equipo> equipos = new List<Equipo>();
            string sql = "SELECT * FROM Equipos WHERE TipoEquipo = @tipo";

            try
            {
                using (SqlCommand cmd = new SqlCommand(sql, conexion))
                {
                    cmd.Parameters.AddWithValue("@tipo", categoria);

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
                            equipos.Add(eq);
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                System.Windows.MessageBox.Show("Error al consultar la base de datos:\n" + ex.Message, "Error SQL", MessageBoxButton.OK, MessageBoxImage.Error);
            }

            return equipos;
        }
    }
}
