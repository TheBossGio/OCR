using Microsoft.ML.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OCRPdf
{
    class ModelosML { }

    public class LineaDatos
    {
        [LoadColumn(0)]
        public string Texto { get; set; }

        [LoadColumn(1)]
        public string Campo { get; set; }
    }

    public class PrediccionCampo
    {
        [ColumnName("PredictedLabel")]
        public string CampoPredicho { get; set; }
    }
}
