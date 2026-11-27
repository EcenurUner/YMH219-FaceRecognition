using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using OpenCvSharp;
using OpenCvSharp.Extensions;

namespace YMH219_FaceRecognition;

public partial class Form1 : Form
{
    private FaceDetector detector;
    private FaceRecognizerService recognizerService;

    private VideoCapture? capture;
    private System.Windows.Forms.Timer? cameraTimer;
    private Mat? currentFrame;
    private List<DetectedFace> lastDetectedFaces = new();

    private Panel pnlTop;
    private FlowLayoutPanel flowControls;
    private Button btnStartCamera;
    private Button btnStopCamera;
    private Button btnSelectImage;
    private Button btnSaveFace;
    private Label lblCombo;
    private ComboBox cmbLabels;

    private Panel pnlStatus;
    private Label lblStatus;

    private PictureBox picDisplay;

    private Panel pnlBottom;
    private Label lblStats;

    public Form1()
    {
        InitializeComponent();
        this.Controls.Clear();

        detector = new FaceDetector();
        recognizerService = new FaceRecognizerService();

        InitializeCustomUI();

        this.FormClosing += (s, e) =>
        {
            StopCamera();
            detector.Dispose();
            currentFrame?.Dispose();
        };

        this.Load += async (s, e) =>
        {
            bool ok = await detector.EnsureModelLoadedAsync();
            if (!ok)
            {
                MessageBox.Show(
                    "Haar Cascade yüz modeli yüklenemedi. Lütfen internet bağlantınızı kontrol edin veya 'haarcascade_frontalface_default.xml' dosyasının proje klasöründe olduğundan emin olun.",
                    "Model Uyarısı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        };
    }

    private void InitializeCustomUI()
    {
        this.Text = "YMH219 - OpenCV ile Yüz Algılama ve Tanıma";
        this.Size = new System.Drawing.Size(1000, 720);
        this.MinimumSize = new System.Drawing.Size(850, 600);
        this.StartPosition = FormStartPosition.CenterScreen;
        this.Font = new Font("Segoe UI", 9.5f, FontStyle.Regular);
        this.BackColor = Color.FromArgb(245, 247, 250);

        pnlTop = new Panel
        {
            Dock = DockStyle.Top,
            Height = 60,
            BackColor = Color.FromArgb(33, 43, 54),
            Padding = new Padding(12, 10, 12, 10)
        };

        flowControls = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.Transparent,
            WrapContents = false
        };

        btnStartCamera = CreateButton("▶ Kamerayı Başlat", Color.FromArgb(16, 185, 129), 150);
        btnStartCamera.Click += async (s, e) => await StartCameraAction();

        btnStopCamera = CreateButton("⏹ Kamerayı Durdur", Color.FromArgb(239, 68, 68), 150);
        btnStopCamera.Enabled = false;
        btnStopCamera.Click += (s, e) => StopCameraAction();

        btnSelectImage = CreateButton("📁 Görüntü Seç", Color.FromArgb(37, 99, 235), 130);
        btnSelectImage.Click += async (s, e) => await SelectImageAction();

        lblCombo = new Label
        {
            Text = "👤 Tanınacak Kişi / Etiket:",
            AutoSize = true,
            ForeColor = Color.White,
            Margin = new Padding(15, 8, 4, 0),
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold)
        };

        cmbLabels = new ComboBox
        {
            DropDownStyle = ComboBoxStyle.DropDownList,
            Width = 160,
            Margin = new Padding(0, 5, 15, 0),
            Font = new Font("Segoe UI", 9.5f)
        };
        foreach (var l in recognizerService.KnownVolunteers) cmbLabels.Items.Add(l);
        if (cmbLabels.Items.Count > 0) cmbLabels.SelectedIndex = 0;
        cmbLabels.SelectedIndexChanged += (s, e) =>
        {
            if (cmbLabels.SelectedItem != null)
                recognizerService.ActiveLabel = cmbLabels.SelectedItem.ToString()!;
        };

        btnSaveFace = CreateButton("💾 Yüzü Kaydet", Color.FromArgb(245, 158, 11), 140);
        btnSaveFace.Click += (s, e) => SaveDetectedFaceAction();

        flowControls.Controls.AddRange(new Control[] {
            btnStartCamera, btnStopCamera, btnSelectImage, lblCombo, cmbLabels, btnSaveFace
        });

        pnlTop.Controls.Add(flowControls);

        pnlStatus = new Panel
        {
            Dock = DockStyle.Top,
            Height = 35,
            BackColor = Color.FromArgb(226, 232, 240),
            Padding = new Padding(15, 0, 15, 0)
        };

        lblStatus = new Label
        {
            Text = "■ DURUM: Kamera Kapalı (Kamerayı başlatabilir veya bir görüntü seçebilirsiniz)",
            ForeColor = Color.FromArgb(71, 85, 105),
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft,
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold)
        };
        pnlStatus.Controls.Add(lblStatus);

        pnlBottom = new Panel
        {
            Dock = DockStyle.Bottom,
            Height = 45,
            BackColor = Color.FromArgb(33, 43, 54),
            Padding = new Padding(15, 12, 15, 10)
        };

        lblStats = new Label
        {
            Text = "📊 Tespit Edilen Yüz: 0 | 👤 Aktif Etiket: Ecenur | 🎯 Sistem: Hazır",
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft
        };
        pnlBottom.Controls.Add(lblStats);

        picDisplay = new PictureBox
        {
            Dock = DockStyle.Fill,
            BackColor = Color.FromArgb(15, 23, 42),
            SizeMode = PictureBoxSizeMode.Zoom
        };

        this.Controls.Add(picDisplay);
        this.Controls.Add(pnlBottom);
        this.Controls.Add(pnlStatus);
        this.Controls.Add(pnlTop);
    }

    private async Task StartCameraAction()
    {
        bool modelOk = await detector.EnsureModelLoadedAsync();
        if (!modelOk)
        {
            MessageBox.Show("Yüz tespit modeli yüklenemedi. Lütfen internet bağlantınızı kontrol edin.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        try
        {
            capture = new VideoCapture(0);
            if (!capture.IsOpened())
            {
                capture.Dispose();
                capture = null;
                MessageBox.Show(
                    "Kamera açılamadı!\n\nOlası Nedenler:\n1. Bilgisayara bağlı bir web kamerası bulunamadı.\n2. Kamera başka bir uygulama (Zoom, Teams, Tarayıcı vb.) tarafından kullanılıyor olabilir.\n\nNot: Kameranız yoksa '📁 Görüntü Seç' butonunu kullanarak bilgisayarınızdan resim yükleyip yüzleri tespit edebilirsiniz.",
                    "Kamera Uyarısı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            btnStartCamera.Enabled = false;
            btnStopCamera.Enabled = true;
            btnSelectImage.Enabled = false;

            lblStatus.Text = "● DURUM: Kamera Aktif (Canlı Yüz Algılama Yapılıyor...)";
            lblStatus.ForeColor = Color.FromArgb(4, 120, 87);
            pnlStatus.BackColor = Color.FromArgb(209, 250, 229);

            cameraTimer = new System.Windows.Forms.Timer();
            cameraTimer.Interval = 33;
            cameraTimer.Tick += ProcessCameraFrame;
            cameraTimer.Start();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Kamera başlatılırken hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            StopCamera();
        }
    }

    private void ProcessCameraFrame(object? sender, EventArgs e)
    {
        if (capture == null || !capture.IsOpened()) return;

        Mat frame = new Mat();
        capture.Read(frame);

        if (frame.Empty())
        {
            frame.Dispose();
            return;
        }

        currentFrame?.Dispose();
        currentFrame = frame.Clone();

        lastDetectedFaces = detector.DetectFaces(frame, recognizerService.ActiveLabel);
        detector.DrawDetections(frame, lastDetectedFaces);

        var oldImage = picDisplay.Image;
        picDisplay.Image = BitmapConverter.ToBitmap(frame);
        oldImage?.Dispose();

        UpdateStats(lastDetectedFaces.Count);
        frame.Dispose();
    }

    private void StopCameraAction()
    {
        StopCamera();

        btnStartCamera.Enabled = true;
        btnStopCamera.Enabled = false;
        btnSelectImage.Enabled = true;

        lblStatus.Text = "■ DURUM: Kamera Durduruldu";
        lblStatus.ForeColor = Color.FromArgb(71, 85, 105);
        pnlStatus.BackColor = Color.FromArgb(226, 232, 240);
    }

    private void StopCamera()
    {
        cameraTimer?.Stop();
        cameraTimer?.Dispose();
        cameraTimer = null;

        if (capture != null)
        {
            capture.Release();
            capture.Dispose();
            capture = null;
        }
    }

    private async Task SelectImageAction()
    {
        StopCamera();

        bool modelOk = await detector.EnsureModelLoadedAsync();
        if (!modelOk)
        {
            MessageBox.Show("Yüz tespit modeli yüklenemedi.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        using (OpenFileDialog ofd = new OpenFileDialog())
        {
            ofd.Filter = "Resim Dosyaları (*.jpg;*.jpeg;*.png;*.bmp)|*.jpg;*.jpeg;*.png;*.bmp|Tüm Dosyalar (*.*)|*.*";
            ofd.Title = "Yüz Tespiti Yapılacak Resmi Seçin";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    Mat img = Cv2.ImRead(ofd.FileName);
                    if (img.Empty())
                    {
                        MessageBox.Show("Seçilen resim dosyası okunamadı.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    currentFrame?.Dispose();
                    currentFrame = img.Clone();

                    lastDetectedFaces = detector.DetectFaces(img, recognizerService.ActiveLabel);
                    detector.DrawDetections(img, lastDetectedFaces);

                    var oldImage = picDisplay.Image;
                    picDisplay.Image = BitmapConverter.ToBitmap(img);
                    oldImage?.Dispose();

                    lblStatus.Text = $"📁 Seçilen Resim: {Path.GetFileName(ofd.FileName)} ({lastDetectedFaces.Count} yüz tespit edildi)";
                    lblStatus.ForeColor = Color.FromArgb(30, 64, 175);
                    pnlStatus.BackColor = Color.FromArgb(219, 234, 254);

                    UpdateStats(lastDetectedFaces.Count);
                    img.Dispose();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Resim işlenirken hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }

    private void SaveDetectedFaceAction()
    {
        if (lastDetectedFaces.Count == 0)
        {
            MessageBox.Show("Şu anda algılanmış herhangi bir yüz bulunmuyor. Lütfen kamerayı açın veya bir resim seçin.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        int savedCount = 0;
        foreach (var face in lastDetectedFaces)
        {
            string? path = recognizerService.SaveFaceCrop(face);
            if (path != null) savedCount++;
        }

        if (savedCount > 0)
        {
            MessageBox.Show(
                $"{savedCount} adet yüz başarıyla kırpılıp 'Faces' klasörüne kaydedildi!",
                "Başarılı",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
    }

    private void UpdateStats(int count)
    {
        string labelInfo = count > 0 ? recognizerService.ActiveLabel : "-";
        string confInfo = count > 0 ? $"%{(int)(lastDetectedFaces[0].Confidence * 100)}" : "-";
        lblStats.Text = $"📊 Tespit Edilen Yüz: {count}  |  👤 Tanınan Etiket: {labelInfo}  |  🎯 Güven Skoru: {confInfo}  |  📁 Kayıt Yolu: Faces/";
    }

    private Button CreateButton(string text, Color bg, int width = 120)
    {
        Button btn = new Button
        {
            Text = text,
            Size = new System.Drawing.Size(width, 36),
            BackColor = bg,
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Cursor = Cursors.Hand,
            Margin = new Padding(0, 2, 10, 0),
            Font = new Font("Segoe UI", 9f, FontStyle.Bold)
        };
        btn.FlatAppearance.BorderSize = 0;
        return btn;
    }
}
