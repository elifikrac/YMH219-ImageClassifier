namespace ImageClassifier
{
    // Modele verilen girdi: görüntünün dosya yolu ve (eğitimde) etiketi.
    public class ImageData
    {
        private string imagePath;
        private string label;

        public ImageData()
        {
            imagePath = "";
            label = "";
        }

        public ImageData(string imagePath, string label)
        {
            this.imagePath = imagePath;
            this.label = label;
        }

        public string ImagePath
        {
            get { return imagePath; }
            set { imagePath = value; }
        }

        public string Label
        {
            get { return label; }
            set { label = value; }
        }
    }
}
