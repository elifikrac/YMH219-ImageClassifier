using System;
using System.IO;
using Microsoft.ML;

namespace ImageClassifier
{
    // Eğitilmiş modeli dosyadan yükleyip yeni görüntüler için tahmin yapan sınıf.
    public class ImageClassifierModel
    {
        private MLContext mlContext;
        private PredictionEngine<ImageData, ImagePrediction> engine;

        public ImageClassifierModel()
        {
            mlContext = new MLContext();
            engine = null;
        }

        public bool IsLoaded
        {
            get { return engine != null; }
        }

        // Model dosyasını yükler. Dosya yoksa veya bozuksa hata fırlatır.
        public void Load(string modelPath)
        {
            if (!File.Exists(modelPath))
                throw new FileNotFoundException("Model dosyası bulunamadı:\n" + modelPath);

            DataViewSchema schema;
            ITransformer model = mlContext.Model.Load(modelPath, out schema);
            engine = mlContext.Model.CreatePredictionEngine<ImageData, ImagePrediction>(model);
        }

        // Görüntünün kategorisini ve güven skorunu (0-1) tahmin eder.
        public void Predict(string imagePath, out string label, out float confidence)
        {
            if (engine == null)
                throw new Exception("Model yüklenmedi.");
            if (!File.Exists(imagePath))
                throw new FileNotFoundException("Görüntü dosyası bulunamadı:\n" + imagePath);

            ImagePrediction prediction = engine.Predict(new ImageData(imagePath, ""));
            label = prediction.PredictedLabel;

            // Güven skoru: en yüksek olasılık değeri
            confidence = 0;
            for (int i = 0; i < prediction.Score.Length; i++)
            {
                if (prediction.Score[i] > confidence)
                    confidence = prediction.Score[i];
            }
        }
    }
}
