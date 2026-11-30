using Microsoft.Reporting.WinForms;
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


namespace ControlInventarioTI
{
    /// <summary>
    /// Lógica de interacción para ReporteOrdenado.xaml
    /// </summary>
    public partial class ReporteOrdenado : Window
    {
        SqlConnection conexion;
        public ReporteOrdenado(SqlConnection conn)
        {
            InitializeComponent();           
            conexion = conn;
            IniciaReporteOrdenado();
        }
        private void IniciaReporteOrdenado()
        {
            var reportViewer = new ReportViewer
            {
                ProcessingMode = ProcessingMode.Local,
                Dock = DockStyle.Fill
            };                 
           
            reportViewer.LocalReport.ReportPath = @"repOrdenado.rdlc";

            List<Equipo> ListaOrdenados = conseguirDatosOrdenados();

            System.Windows.MessageBox.Show(ListaOrdenados.Count.ToString());

            reportViewer.LocalReport.ReportPath = System.IO.Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory, "repOrdenado.rdlc");
            reportViewer.LocalReport.DataSources.Clear();
            reportViewer.LocalReport.DataSources.Add(new ReportDataSource("repOrdenado", ListaOrdenados));

            reportViewer.LocalReport.Refresh();
            reportViewer.RefreshReport();

            ordenado.Child = reportViewer;
        }
        private List<Equipo> conseguirDatosOrdenados()
        {
            List<Equipo> ordenados = new List<Equipo>();
            string sql = "SELECT * FROM Equipos ORDER BY precio ASC";
            SqlCommand cmd = new SqlCommand(sql, conexion);
            try
            {
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Equipo ro = new Equipo();
                        ro.Id = reader.GetInt32(0);
                        ro.marca = reader.GetString(1);
                        ro.modelo = reader.GetString(2);
                        ro.tipoEquipo = reader.GetString(3);
                        ro.fechaCompra = reader.GetString(4);
                        ro.Precio = reader.GetDouble(5);
                        ordenados.Add(ro);
                    }
                }
            }
            catch (SqlException ex)
            {

            }
            return ordenados;
        }
    }
}