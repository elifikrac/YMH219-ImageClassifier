using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.ML;
using Microsoft.ML.Data;
using Microsoft.ML.Vision;

namespace ImageClassifier
{
    // Klasördeki etiketli görüntülerle ML.NET görüntü sınıflandırma modelini eğiten sınıf.
    // Klasör yapısı: dataset/KategoriAdi/resim1.png ...  (klasör adı = etiket)
    public class ModelTrainer
    {
        private MLContext mlContext;
        private int imageCount;
        private int categoryCount;

        public ModelTrainer()
        {
            mlContext = new MLContext(1); // aynı sonuçlar için sabit tohum (seed)
        }

        public int ImageCount
        {
            get { return imageCount; }
        }

        public int CategoryCount
        {
            get { return categoryCount; }
        }

        // Modeli eğitir, dosyaya kaydeder ve test verisindeki doğruluğu (0-1) döndürür.
        public double Train(string datasetPath, string modelPath, string workspacePath)
        {
            List<ImageData> images = LoadImages(datasetPath);
            if (categoryCount < 2)
                throw new Exception("Eğitim için en az iki kategori klasörü gereklidir.");

            IDataView allData = mlContext.Data.LoadFromEnumerable(images);
            IDataView shuffled = mlContext.Data.ShuffleRows(allData, 1);
            DataOperationsCatalog.TrainTestData split = mlContext.Data.TrainTestSplit(shuffled, 0.2, null, 1);

            Directory.CreateDirectory(workspacePath);

            ImageClassificationTrainer.Options options = new ImageClassificationTrainer.Options();
            options.FeatureColumnName = "Image";
            options.LabelColumnName = "LabelAsKey";
            options.Arch = ImageClassificationTrainer.Architecture.MobilenetV2; // küçük ve hızlı hazır ağ
            options.Epoch = 20;
            options.BatchSize = 10;
            options.LearningRate = 0.01f;
            options.WorkspacePath = workspacePath;
            options.TestOnTrainSet = false;
            options.EarlyStoppingCriteria = null; // erken durdurma kapalı: 20 tur eksiksiz eğitilir

            // Eğitim adımları: etiketi sayıya çevir -> resmi oku -> sınıflandırıcı -> etiketi yazıya çevir
            IEstimator<ITransformer> pipeline = mlContext.Transforms.Conversion.MapValueToKey("LabelAsKey", "Label")
                .Append(mlContext.Transforms.LoadRawImageBytes("Image", null, "ImagePath"))
                .Append(mlContext.MulticlassClassification.Trainers.ImageClassification(options))
                .Append(mlContext.Transforms.Conversion.MapKeyToValue("PredictedLabelText", "PredictedLabel"));

            ITransformer model = pipeline.Fit(split.TrainSet);

            // Eğitimde kullanılmayan %20'lik test verisiyle doğruluk ölçülür.
            IDataView testPredictions = model.Transform(split.TestSet);
            MulticlassClassificationMetrics metrics =
                mlContext.MulticlassClassification.Evaluate(testPredictions, "LabelAsKey", "Score", "PredictedLabel");

            mlContext.Model.Save(model, allData.Schema, modelPath);
            return metrics.MicroAccuracy;
        }

        // Alt klasörlerdeki resimleri etiketleriyle birlikte listeler.
        private List<ImageData> LoadImages(string datasetPath)
        {
            if (!Directory.Exists(datasetPath))
                throw new DirectoryNotFoundException("Veri seti klasörü bulunamadı:\n" + datasetPath);

            List<ImageData> images = new List<ImageData>();
            categoryCount = 0;

            string[] folders = Directory.GetDirectories(datasetPath);
            for (int i = 0; i < folders.Length; i++)
            {
                string label = Path.GetFileName(folders[i]);
                string[] files = Directory.GetFiles(folders[i]);
                int count = 0;

                for (int j = 0; j < files.Length; j++)
                {
                    if (IsImageFile(files[j]))
                    {
                        images.Add(new ImageData(files[j], label));
                        count++;
                    }
                }

                if (count > 0)
                    categoryCount++;
            }

            imageCount = images.Count;
            return images;
        }

        public static bool IsImageFile(string path)
        {
            string ext = Path.GetExtension(path).ToLower();
            return ext == ".png" || ext == ".jpg" || ext == ".jpeg" || ext == ".bmp";
        }
    }
}
