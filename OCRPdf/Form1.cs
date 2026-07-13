using DevExpress.XtraEditors.Repository;
using DevExpress.XtraGrid.Columns;
using IronOcr;
using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using System.Text.RegularExpressions;

namespace OCRPdf
{
    public partial class Form1 : Form
    {
        private DataTable tablaDatos;
        private ClasificadorPDF clasificador = new ClasificadorPDF();

        public Form1()
        {
            InitializeComponent();
            IronOcr.License.LicenseKey = "IRONOCR.PANTALEON.IRO250729.5443.33131-A088A89757-MLYVGZHOLRWTL-PBZJD5NKATAE-HOAMTH7FYI45-36B5TUNNV3J2-THPQDKNVWAU3-NSKD7M-L7CMDBEPUYOREA-IRONOCR.DOTNET.LITE.SUB-3VVLVP.RENEW.SUPPORT.29.JUL.2026";
            InicializarTabla();
        }

        private void InicializarTabla()
        {
            tablaDatos = new DataTable();
            tablaDatos.Columns.Add("Texto");
            tablaDatos.Columns.Add("Campo");

            GcDatos.DataSource = tablaDatos;

            if (GvDatos.Columns["Campo"] != null)
            {
                var combo = new RepositoryItemComboBox();
                combo.Items.AddRange(new string[]
                {
                    "Booking","ETA","Vessel","Carrier","Port of Loading",
                    "Port of Discharge","Shipper","QTY","TYPE","Otro"
                });

                GcDatos.RepositoryItems.Add(combo);
                GridColumn col = GvDatos.Columns["Campo"];
                col.ColumnEdit = combo;
            }
        }

        
        private void btnCargarPDF_Click(object sender, EventArgs e)
        {
            try {
                using (var dialog = new OpenFileDialog())
                {
                    dialog.Filter = "Archivos PDF|*.pdf";
                    if (dialog.ShowDialog() == DialogResult.OK)
                        CargarLineasDesdePDF(dialog.FileName);
                    lblArchivo.Text = dialog.SafeFileName;
                }
            } catch (Exception ex) {
                MessageBox.Show("Error en carga de archivo: "+ ex.Message);
            }
            
        }

        private void CargarLineasDesdePDF(string rutaPDF)
        {
           
                

                var ocrTesseract = new IronTesseract();
                var ocrInput = new OcrInput();
                ocrInput.LoadPdf(rutaPDF);
                var ocrResult = ocrTesseract.Read(ocrInput);
                Console.WriteLine(ocrResult.Text);

                
            var lineas = ocrResult.Text
                .Split(new[] { '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(l => l.Trim())
                .Where(l => !string.IsNullOrWhiteSpace(l));

            tablaDatos.Rows.Clear();
            foreach (var linea in lineas)
                tablaDatos.Rows.Add(linea, "Otro");




        }


        private void btnGuardarCSV_Click(object sender, EventArgs e)
        {
            using (var dialog = new SaveFileDialog())
            {
                dialog.Filter = "CSV|*.csv";
                if (dialog.ShowDialog() == DialogResult.OK)
                    GuardarCSV(dialog.FileName);
            }
        }

        private void GuardarCSV(string ruta)
        {
            try
            {
                using (var writer = new System.IO.StreamWriter(ruta))
                {
                    writer.WriteLine("Texto,Campo");
                    foreach (DataRow row in tablaDatos.Rows)
                    {
                        string texto = row["Texto"].ToString().Replace(",", " ");
                        string campo = row["Campo"].ToString();
                        writer.WriteLine($"{texto},{campo}");
                    }
                }
                MessageBox.Show("✅ Dataset guardado correctamente.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar CSV: " + ex.Message);
            }
        }

        private void btnEntrenarModelo_Click(object sender, EventArgs e)
        {
            using (var dialog = new OpenFileDialog())
            {
                dialog.Filter = "CSV|*.csv";
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    clasificador.Entrenar(dialog.FileName);
                    MessageBox.Show("✅ Modelo entrenado y guardado.");
                }
            }
        }

        private void btnCargarModelo_Click(object sender, EventArgs e)
        {
            clasificador.CargarModelo();
            MessageBox.Show("✅ Modelo cargado.");
        }

        private void btnPredecir_Click(object sender, EventArgs e)
        {
            if (tablaDatos.Rows.Count == 0) { MessageBox.Show("Primero carga un PDF."); return; }

            for (int i = 0; i < tablaDatos.Rows.Count; i++)
            {
                string texto = tablaDatos.Rows[i]["Texto"].ToString();
                string campoPredicho = clasificador.Predecir(texto);

                // Verificar si existe una siguiente línea (para el caso vertical tipo QTY / 45)
                string siguienteLinea = (i + 1 < tablaDatos.Rows.Count)
                    ? tablaDatos.Rows[i + 1]["Texto"].ToString()
                    : null;

                string valor = ExtraerValor(campoPredicho, texto, siguienteLinea);

                // Guardamos en la columna Campo una combinación de etiqueta + valor
                tablaDatos.Rows[i]["Campo"] = $"{campoPredicho} => {valor}";
            }

            MessageBox.Show("✅ Predicciones generadas.");
        }


        public static string ExtraerValor(string campo, string texto, string siguienteLinea = null)
        {
            switch (campo)
            {
                case "Booking":
                    // Buscar un número largo después de "Booking"
                    var matchBooking = Regex.Match(texto, @"\d{6,}");
                    if (matchBooking.Success) return matchBooking.Value;
                    break;

                case "ETA":
                    // Buscar una fecha tipo dd/mm/yyyy o dd-mm-yyyy
                    var matchFecha = Regex.Match(texto, @"\d{1,2}[/-]\d{1,2}[/-]\d{2,4}");
                    if (matchFecha.Success) return matchFecha.Value;
                    break;

                case "QTY":
                    // Puede venir junto: "QTY 45" o en la línea de abajo
                    var matchQTY = Regex.Match(texto, @"\d+");
                    if (matchQTY.Success) return matchQTY.Value;
                    if (!string.IsNullOrEmpty(siguienteLinea) && Regex.IsMatch(siguienteLinea, @"^\d+$"))
                        return siguienteLinea;
                    break;

                default:
                    // Para otros campos, intentamos quedarnos con la parte después de ":"
                    if (texto.Contains(":"))
                        return texto.Split(':')[1].Trim();
                    break;
            }

            return ""; // si no encontró nada
        }
    }
}
