using Microsoft.ML.Data;

namespace ImageClassifier
{
    // Modelin çıktısı: tahmin edilen etiket ve her sınıf için olasılık değerleri.
    public class ImagePrediction
    {
        private string predictedLabel;
        private float[] score;

        // ML.NET bu özelliği modelin "PredictedLabelText" sütunuyla eşleştirir.
        [ColumnName("PredictedLabelText")]
        public string PredictedLabel
        {
            get { return predictedLabel; }
            set { predictedLabel = value; }
        }

        // Her kategori için olasılık (0 - 1 arası)
        public float[] Score
        {
            get { return score; }
            set { score = value; }
        }
    }
}
