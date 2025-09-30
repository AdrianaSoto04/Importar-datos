using Importar_datos.Clases;
using OfficeOpenXml;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Threading;
using System.Windows.Forms;

namespace Importar_datos
{
    public partial class frmRegistros : Form
    {
        List<Afiliados> listaAfiliados = new List<Afiliados>();
        public frmRegistros()
        {
            InitializeComponent();
            dgvAfiliados.AllowUserToAddRows = false;

            tbEstado.ReadOnly = true;
            tbEstado.BackColor = SystemColors.Window;
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            lblFechaHora.Text = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
        }

        private void btnCargarArchivo_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog() { Filter = "Excel Files|*.xlsx" })
            {
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    //CargarDatosDG(ofd.FileName, dgvAfiliados);
                    Thread hilo = new Thread(delegate ()
                    {
                        CargarDatosDG(ofd.FileName, dgvAfiliados);
                    });
                    hilo.IsBackground = true;
                    hilo.Start();
                }
            }
        }

        public void CargarDatosDG(string rutaArchivo, DataGridView tabla)
        {
            ExcelPackage.License.SetNonCommercialPersonal("Adriana Soto");

            tabla.AllowUserToAddRows = false;
            tabla.Rows.Clear();
            listaAfiliados.Clear();

            using (var package = new ExcelPackage(new FileInfo(rutaArchivo)))
            {
                var hoja = package.Workbook.Worksheets[0];

                int totalFilas = hoja.Dimension.End.Row;

                for (int f = 2; f <= totalFilas; f++)
                {
                    Afiliados afi = new Afiliados()
                    {
                        ID = int.Parse(hoja.Cells[f, 1].Text),
                        Estado = hoja.Cells[f, 2].Text,
                        Municipio = hoja.Cells[f, 3].Text,
                        Nombre = hoja.Cells[f, 4].Text,
                        FechaAfiliacion = DateTime.Parse(hoja.Cells[f, 5].Text),
                        Estatus = hoja.Cells[f, 6].Text
                    };
                    listaAfiliados.Add(afi);
                }
            }

            //llenar combobox municipios
            //cbMunicipio.Items.Clear();
            var municipios = listaAfiliados
                .Select(delegate (Afiliados a)
                {
                    if (string.IsNullOrWhiteSpace(a.Municipio))
                        return "sin municipio";
                    else
                        return a.Municipio.Trim();
                })
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .OrderBy(delegate (string s) { return s; })
                .ToList();

            var items = new List<string> { "Ninguno"};
            items.AddRange(municipios);

            this.Invoke((MethodInvoker)delegate
            {
                cbMunicipio.DataSource = null;
                cbMunicipio.DataSource = items;
                cbMunicipio.SelectedIndex = 0;

                MostrarDatos(listaAfiliados);
            });
        }

        private void MostrarDatos(List<Afiliados> datos)
        {
            dgvAfiliados.Rows.Clear();
            foreach (var afi in datos)
            {
                dgvAfiliados.Rows.Add(
                    afi.ID, 
                    afi.Estado, 
                    afi.Municipio, 
                    afi.Nombre, 
                    afi.FechaAfiliacion.ToString("dd/MM/yyyy"), 
                    afi.Estatus
                );
            }

            tbNumAfi.Text = datos.Count.ToString();
            if (datos.Count > 0)
            {
                tbEstado.Text = datos[0].Estado;
            }
        }

        private void AplicarFiltros()
        {
            string municipio = cbMunicipio.SelectedItem?.ToString() ?? "Ninguno";
            DateTime fechaMin = dtpFechaMin.Value.Date;
            DateTime fechaMax = dtpFechaMax.Value.Date;

            var filtrados = listaAfiliados.Where(delegate (Afiliados x)
            {
                bool cumpleMunicipio =
                    (municipio == "Ninguno" ||
                    (string.IsNullOrWhiteSpace(x.Municipio) && municipio == "SIN MUNICIPIO") ||
                    x.Municipio == municipio);

                bool cumpleFecha =
                    (!chbFecha.Checked ||
                    (x.FechaAfiliacion.Date >= fechaMin && x.FechaAfiliacion.Date <= fechaMax));

                return cumpleMunicipio && cumpleFecha;
            }).ToList();

            MostrarDatos( filtrados );
        }

        private void cbMunicipio_SelectedIndexChanged(object sender, EventArgs e)
        {
            AplicarFiltros();
        }

        private void chbFecha_CheckedChanged(object sender, EventArgs e)
        {
            AplicarFiltros();
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            listaAfiliados.Clear();
            dgvAfiliados.Rows.Clear();
            tbEstado.Text = "";
            tbNumAfi.Text = "";

            //resetear cb
            cbMunicipio.DataSource = null;
            cbMunicipio.Items.Clear();
            //cbMunicipio.Items.Add("Ninguno");
            //cbMunicipio.SelectedIndex = 0;

            dtpFechaMin.Value = DateTime.Now;
            dtpFechaMax.Value = DateTime.Now;
            chbFecha.Checked = false;
            
        }
    }
}