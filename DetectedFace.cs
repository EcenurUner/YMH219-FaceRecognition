using System;
using OpenCvSharp;

namespace YMH219_FaceRecognition;

public class DetectedFace
{
    public Rect Box { get; set; }
    public string Label { get; set; }
    public double Confidence { get; set; }
    public DateTime DetectedTime { get; set; }
    public Mat? CropImage { get; set; }

    public DetectedFace(Rect box, string label, double confidence, Mat? cropImage = null)
    {
        Box = box;
        Label = label;
        Confidence = confidence;
        DetectedTime = DateTime.Now;
        CropImage = cropImage;
    }

    public override string ToString()
    {
        return $"[{DetectedTime:HH:mm:ss}] Kişi: {Label} (Güven: %{(int)(Confidence * 100)}) - Konum: X:{Box.X}, Y:{Box.Y}, W:{Box.Width}, H:{Box.Height}";
    }
}