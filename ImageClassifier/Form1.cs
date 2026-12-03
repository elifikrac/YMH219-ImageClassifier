using System;
using System.Drawing;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ImageClassifier
{
    public partial class Form1 : Form
    {
        private const string ModelFileName = "model.zip";
        private const string DatasetFolderName = "dataset";
        private const string WorkspaceFolderName = "workspace";

        private ImageClassifierModel classifier;
        private string modelPath;

        public Form1()
        {
            InitializeComponent();
            classifier = new ImageClassifierModel();
            modelPath = Path.Combine(Application.StartupPath, ModelFileName);
            LoadModel(false);
        }

        // Model dosyasını yükler; hata olursa kullanıcıya bildirir.
        private void LoadModel(bool showError)
        {
            try
            {
                classifier.Load(modelPath);
                lblModel.Text = "Model: Yüklendi (" + ModelFileName + ")";
                lblModel.ForeColor = Color.ForestGreen;
            }
            catch (Exception ex)
            {
                lblModel.Text = "Model: Bulunamadı - önce \"Modeli Eğit\"e basın";
                lblModel.ForeColor = Color.Firebrick;
                if (showError)
                    MessageBox.Show("Model yüklenemedi.\n" + ex.Message, "Model Hatası",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            UpdateButtons();
        }

        private void btnSelectImage_Click(object sender, EventArgs e)
        {
            if (!classifier.IsLoaded)
            {
                MessageBox.Show("Önce modeli eğitin veya model.zip dosyasını program klasörüne koyun.",
                    "Model Yok", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (openFileDialog.ShowDialog() != DialogResult.OK)
                return;

            string path = openFileDialog.FileName;
            if (!ModelTrainer.IsImageFile(path))
            {
                MessageBox.Show("Lütfen .png, .jpg veya .bmp uzantılı bir görüntü seçin.", "Geçersiz Dosya",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                ShowImage(path);

                string label;
                float confidence;
                classifier.Predict(path, out label, out confidence);

                lblResult.Text = "Tahmin: " + label;
                lblScore.Text = "Güven skoru: %" + (confidence * 100).ToString("0.0");
                lblStatus.Text = "Seçilen dosya: " + Path.GetFileName(path);
            }
            catch (Exception ex)
            {
                lblResult.Text = "Tahmin: -";
                lblScore.Text = "Güven skoru: -";
                MessageBox.Show("Görüntü işlenemedi. Dosya bozuk veya geçersiz olabilir.\n" + ex.Message,
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Seçilen görüntüyü PictureBox'ta gösterir (dosya kilitlenmesin diye kopyası alınır).
        private void ShowImage(string path)
        {
            Image oldImage = picImage.Image;
            using (Image fileImage = Image.FromFile(path))
            {
                picImage.Image = new Bitmap(fileImage);
            }
            if (oldImage != null)
                oldImage.Dispose();
        }

        // Modeli eğitir. Eğitim uzun sürebileceği için arka planda çalıştırılır.
        private async void btnTrain_Click(object sender, EventArgs e)
        {
            string datasetPath = Path.Combine(Application.StartupPath, DatasetFolderName);
            string workspacePath = Path.Combine(Application.StartupPath, WorkspaceFolderName);
            ModelTrainer trainer = new ModelTrainer();

            btnTrain.Enabled = false;
            btnSelectImage.Enabled = false;
            lblStatus.Text = "Model eğitiliyor, lütfen bekleyin... (ilk eğitimde hazır ağ internetten indirilir)";
            Cursor = Cursors.WaitCursor;

            try
            {
                double accuracy = await Task.Run(() => trainer.Train(datasetPath, modelPath, workspacePath));
                lblStatus.Text = "Eğitim tamamlandı: " + trainer.CategoryCount + " kategori, " +
                                 trainer.ImageCount + " görüntü, test doğruluğu %" + (accuracy * 100).ToString("0.0");
                LoadModel(true);
            }
            catch (Exception ex)
            {
                lblStatus.Text = "Eğitim başarısız oldu.";
                MessageBox.Show("Model eğitilemedi.\n" + ex.Message, "Eğitim Hatası",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            Cursor = Cursors.Default;
            UpdateButtons();
        }

        private void UpdateButtons()
        {
            btnTrain.Enabled = true;
            btnSelectImage.Enabled = classifier.IsLoaded;
        }
    }
}
