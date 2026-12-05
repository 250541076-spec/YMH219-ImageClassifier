namespace ImageClassifier.WinForms;

partial class MainForm
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            components?.Dispose();
            _classifier?.Dispose();
            picImage.Image?.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        picImage = new PictureBox();
        btnSelectImage = new Button();
        btnPredictFolder = new Button();
        btnSaveResults = new Button();
        grpResult = new GroupBox();
        lblPredictionTitle = new Label();
        lblPrediction = new Label();
        lblConfidence = new Label();
        prgConfidence = new ProgressBar();
        lblScoresTitle = new Label();
        lstScores = new ListBox();
        dgvResults = new DataGridView();
        colFile = new DataGridViewTextBoxColumn();
        colLabel = new DataGridViewTextBoxColumn();
        colConfidence = new DataGridViewTextBoxColumn();
        statusStrip = new StatusStrip();
        lblStatus = new ToolStripStatusLabel();
        prgBatch = new ToolStripProgressBar();
        ((System.ComponentModel.ISupportInitialize)picImage).BeginInit();
        grpResult.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvResults).BeginInit();
        statusStrip.SuspendLayout();
        SuspendLayout();
        //
        // picImage
        //
        picImage.BackColor = Color.WhiteSmoke;
        picImage.BorderStyle = BorderStyle.FixedSingle;
        picImage.Location = new Point(12, 12);
        picImage.Name = "picImage";
        picImage.Size = new Size(400, 400);
        picImage.SizeMode = PictureBoxSizeMode.Zoom;
        picImage.TabIndex = 0;
        picImage.TabStop = false;
        //
        // btnSelectImage
        //
        btnSelectImage.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnSelectImage.Location = new Point(430, 12);
        btnSelectImage.Name = "btnSelectImage";
        btnSelectImage.Size = new Size(320, 45);
        btnSelectImage.TabIndex = 1;
        btnSelectImage.Text = "Görüntü Seç ve Tahmin Et";
        btnSelectImage.UseVisualStyleBackColor = true;
        btnSelectImage.Click += btnSelectImage_Click;
        //
        // btnPredictFolder
        //
        btnPredictFolder.Location = new Point(430, 63);
        btnPredictFolder.Name = "btnPredictFolder";
        btnPredictFolder.Size = new Size(157, 35);
        btnPredictFolder.TabIndex = 2;
        btnPredictFolder.Text = "Klasörü Toplu Tahmin Et";
        btnPredictFolder.UseVisualStyleBackColor = true;
        btnPredictFolder.Click += btnPredictFolder_Click;
        //
        // btnSaveResults
        //
        btnSaveResults.Enabled = false;
        btnSaveResults.Location = new Point(593, 63);
        btnSaveResults.Name = "btnSaveResults";
        btnSaveResults.Size = new Size(157, 35);
        btnSaveResults.TabIndex = 3;
        btnSaveResults.Text = "Sonuçları Kaydet (CSV)";
        btnSaveResults.UseVisualStyleBackColor = true;
        btnSaveResults.Click += btnSaveResults_Click;
        //
        // grpResult
        //
        grpResult.Controls.Add(lblPredictionTitle);
        grpResult.Controls.Add(lblPrediction);
        grpResult.Controls.Add(lblConfidence);
        grpResult.Controls.Add(prgConfidence);
        grpResult.Controls.Add(lblScoresTitle);
        grpResult.Controls.Add(lstScores);
        grpResult.Location = new Point(430, 110);
        grpResult.Name = "grpResult";
        grpResult.Size = new Size(320, 302);
        grpResult.TabIndex = 4;
        grpResult.TabStop = false;
        grpResult.Text = "Tahmin Sonucu";
        //
        // lblPredictionTitle
        //
        lblPredictionTitle.AutoSize = true;
        lblPredictionTitle.Location = new Point(12, 28);
        lblPredictionTitle.Name = "lblPredictionTitle";
        lblPredictionTitle.Text = "Tahmin edilen kategori:";
        //
        // lblPrediction
        //
        lblPrediction.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
        lblPrediction.ForeColor = Color.SteelBlue;
        lblPrediction.Location = new Point(12, 48);
        lblPrediction.Name = "lblPrediction";
        lblPrediction.Size = new Size(296, 48);
        lblPrediction.Text = "-";
        //
        // lblConfidence
        //
        lblConfidence.AutoSize = true;
        lblConfidence.Location = new Point(12, 102);
        lblConfidence.Name = "lblConfidence";
        lblConfidence.Text = "Güven skoru: -";
        //
        // prgConfidence
        //
        prgConfidence.Location = new Point(12, 124);
        prgConfidence.Name = "prgConfidence";
        prgConfidence.Size = new Size(296, 20);
        //
        // lblScoresTitle
        //
        lblScoresTitle.AutoSize = true;
        lblScoresTitle.Location = new Point(12, 156);
        lblScoresTitle.Name = "lblScoresTitle";
        lblScoresTitle.Text = "Tüm sınıfların skorları:";
        //
        // lstScores
        //
        lstScores.Location = new Point(12, 178);
        lstScores.Name = "lstScores";
        lstScores.Size = new Size(296, 109);
        lstScores.TabIndex = 0;
        //
        // dgvResults
        //
        dgvResults.AllowUserToAddRows = false;
        dgvResults.AllowUserToDeleteRows = false;
        dgvResults.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvResults.Columns.AddRange(new DataGridViewColumn[] { colFile, colLabel, colConfidence });
        dgvResults.Location = new Point(12, 424);
        dgvResults.Name = "dgvResults";
        dgvResults.ReadOnly = true;
        dgvResults.RowHeadersVisible = false;
        dgvResults.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvResults.Size = new Size(738, 170);
        dgvResults.TabIndex = 5;
        dgvResults.SelectionChanged += dgvResults_SelectionChanged;
        //
        // colFile
        //
        colFile.FillWeight = 60F;
        colFile.HeaderText = "Dosya";
        colFile.Name = "colFile";
        colFile.ReadOnly = true;
        //
        // colLabel
        //
        colLabel.FillWeight = 20F;
        colLabel.HeaderText = "Tahmin";
        colLabel.Name = "colLabel";
        colLabel.ReadOnly = true;
        //
        // colConfidence
        //
        colConfidence.FillWeight = 20F;
        colConfidence.HeaderText = "Güven";
        colConfidence.Name = "colConfidence";
        colConfidence.ReadOnly = true;
        //
        // statusStrip
        //
        statusStrip.Items.AddRange(new ToolStripItem[] { lblStatus, prgBatch });
        statusStrip.Location = new Point(0, 604);
        statusStrip.Name = "statusStrip";
        statusStrip.Size = new Size(764, 22);
        //
        // lblStatus
        //
        lblStatus.Name = "lblStatus";
        lblStatus.Spring = true;
        lblStatus.Text = "Hazır";
        lblStatus.TextAlign = ContentAlignment.MiddleLeft;
        //
        // prgBatch
        //
        prgBatch.Name = "prgBatch";
        prgBatch.Size = new Size(150, 16);
        prgBatch.Visible = false;
        //
        // MainForm
        //
        AllowDrop = true;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(764, 626);
        Controls.Add(picImage);
        Controls.Add(btnSelectImage);
        Controls.Add(btnPredictFolder);
        Controls.Add(btnSaveResults);
        Controls.Add(grpResult);
        Controls.Add(dgvResults);
        Controls.Add(statusStrip);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        Name = "MainForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "ML.NET Görüntü Sınıflandırma - Kedi / Köpek / Kuş";
        Load += MainForm_Load;
        DragEnter += MainForm_DragEnter;
        DragDrop += MainForm_DragDrop;
        ((System.ComponentModel.ISupportInitialize)picImage).EndInit();
        grpResult.ResumeLayout(false);
        grpResult.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)dgvResults).EndInit();
        statusStrip.ResumeLayout(false);
        statusStrip.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private PictureBox picImage;
    private Button btnSelectImage;
    private Button btnPredictFolder;
    private Button btnSaveResults;
    private GroupBox grpResult;
    private Label lblPredictionTitle;
    private Label lblPrediction;
    private Label lblConfidence;
    private ProgressBar prgConfidence;
    private Label lblScoresTitle;
    private ListBox lstScores;
    private DataGridView dgvResults;
    private DataGridViewTextBoxColumn colFile;
    private DataGridViewTextBoxColumn colLabel;
    private DataGridViewTextBoxColumn colConfidence;
    private StatusStrip statusStrip;
    private ToolStripStatusLabel lblStatus;
    private ToolStripProgressBar prgBatch;
}
