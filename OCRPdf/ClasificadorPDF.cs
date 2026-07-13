using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.ML;
using System.IO;

namespace OCRPdf
{
 

    class ClasificadorPDF
    {
        private static readonly string ModeloPath = "modelo_pdf.zip";
        private MLContext mlContext;
        private ITransformer modelo;

        public ClasificadorPDF()
        {
            mlContext = new MLContext();
        }

        public void Entrenar(string csvPath)
        {
            try {

                // Usar el nombre completo porque LineaDatos está dentro de ModelosML
                var datos = mlContext.Data.LoadFromTextFile<LineaDatos>(
                    csvPath, separatorChar: ',', hasHeader: true);

                var pipeline = mlContext.Transforms.Text.FeaturizeText("Features", nameof(LineaDatos.Texto))
                    .Append(mlContext.Transforms.Conversion.MapValueToKey("Label", nameof(LineaDatos.Campo)))
                    .Append(mlContext.MulticlassClassification.Trainers.SdcaMaximumEntropy("Label", "Features"))
                    .Append(mlContext.Transforms.Conversion.MapKeyToValue("PredictedLabel"));

                modelo = pipeline.Fit(datos);

                mlContext.Model.Save(modelo, datos.Schema, ModeloPath);
            } catch (Exception ex) {


            }
            
        }

        public void CargarModelo()
        {
            if (File.Exists(ModeloPath))
            {
                DataViewSchema schema;
                modelo = mlContext.Model.Load(ModeloPath, out schema);
            }
        }

        public string Predecir(string texto)
        {
            if (modelo == null) throw new Exception("Modelo no entrenado ni cargado.");
            var engine = mlContext.Model.CreatePredictionEngine<LineaDatos, PrediccionCampo>(modelo);
            return engine.Predict(new LineaDatos { Texto = texto }).CampoPredicho;
        }

    }
}
