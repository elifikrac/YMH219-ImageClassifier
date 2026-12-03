namespace ImageClassifier
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            openFileDialog = new System.Windows.Forms.OpenFileDialog();
            picImage = new System.Windows.Forms.PictureBox();
            btnSelectImage = new System.Windows.Forms.Button();
            btnTrain = new System.Windows.Forms.Button();
            lblModel = new System.Windows.Forms.Label();
            lblResult = new System.Windows.Forms.Label();
            lblScore = new System.Windows.Forms.Label();
            lblStatus = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)picImage).BeginInit();
            SuspendLayout();
            //
            // picImage
            //
            picImage.BackColor = System.Drawing.Color.WhiteSmoke;
            picImage.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            picImage.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            picImage.Location = new System.Drawing.Point(12, 12);
            picImage.Name = "picImage";
            picImage.Size = new System.Drawing.Size(420, 420);
            //
            // btnSelectImage
            //
            btnSelectImage.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            btnSelectImage.Location = new System.Drawing.Point(450, 12);
            btnSelectImage.Name = "btnSelectImage";
            btnSelectImage.Size = new System.Drawing.Size(318, 40);
            btnSelectImage.TabIndex = 1;
            btnSelectImage.Text = "Görüntü Seç";
            btnSelectImage.UseVisualStyleBackColor = true;
            btnSelectImage.Click += new System.EventHandler(btnSelectImage_Click);
            //
            // btnTrain
            //
            btnTrain.Location = new System.Drawing.Point(450, 60);
            btnTrain.Name = "btnTrain";
            btnTrain.Size = new System.Drawing.Size(318, 32);
            btnTrain.TabIndex = 2;
            btnTrain.Text = "Modeli Eğit";
            btnTrain.UseVisualStyleBackColor = true;
            btnTrain.Click += new System.EventHandler(btnTrain_Click);
            //
            // lblModel
            //
            lblModel.AutoSize = true;
            lblModel.Location = new System.Drawing.Point(450, 104);
            lblModel.Name = "lblModel";
            lblModel.Text = "Model: -";
            //
            // lblResult
            //
            lblResult.AutoSize = true;
            lblResult.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            lblResult.ForeColor = System.Drawing.Color.RoyalBlue;
            lblResult.Location = new System.Drawing.Point(450, 150);
            lblResult.Name = "lblResult";
            lblResult.Text = "Tahmin: -";
            //
            // lblScore
            //
            lblScore.AutoSize = true;
            lblScore.Font = new System.Drawing.Font("Segoe UI", 12F);
            lblScore.Location = new System.Drawing.Point(450, 195);
            lblScore.Name = "lblScore";
            lblScore.Text = "Güven skoru: -";
            //
            // lblStatus
            //
            lblStatus.ForeColor = System.Drawing.Color.DarkBlue;
            lblStatus.Location = new System.Drawing.Point(12, 440);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new System.Drawing.Size(756, 22);
            lblStatus.Text = "Hazır";
            //
            // openFileDialog
            //
            openFileDialog.Filter = "Görüntü dosyaları|*.png;*.jpg;*.jpeg;*.bmp";
            openFileDialog.Title = "Görüntü Seç";
            //
            // Form1
            //
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(780, 470);
            Controls.Add(picImage);
            Controls.Add(btnSelectImage);
            Controls.Add(btnTrain);
            Controls.Add(lblModel);
            Controls.Add(lblResult);
            Controls.Add(lblScore);
            Controls.Add(lblStatus);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "YMH219 - ML.NET Görüntü Sınıflandırma";
            ((System.ComponentModel.ISupportInitialize)picImage).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.PictureBox picImage;
        private System.Windows.Forms.Button btnSelectImage;
        private System.Windows.Forms.Button btnTrain;
        private System.Windows.Forms.Label lblModel;
        private System.Windows.Forms.Label lblResult;
        private System.Windows.Forms.Label lblScore;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.OpenFileDialog openFileDialog;
    }
}
