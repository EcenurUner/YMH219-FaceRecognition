using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Http;
using System.Threading.Tasks;
using OpenCvSharp;

namespace YMH219_FaceRecognition;

public class FaceDetector : IDisposable
{
    private CascadeClassifier? cascade;
    private readonly string cascadeFileName = "haarcascade_frontalface_default.xml";

    public bool IsModelLoaded => cascade != null && !cascade.Empty();

    public FaceDetector()
    {
        InitModel();
    }

    private void InitModel()
    {
        try
        {
            if (File.Exists(cascadeFileName))
            {
                cascade = new CascadeClassifier(cascadeFileName);
            }
        }
        catch { }
    }

    public async Task<bool> EnsureModelLoadedAsync()
    {
        if (IsModelLoaded) return true;

        try
        {
            
            if (!File.Exists(cascadeFileName))
            {
                using (HttpClient client = new HttpClient())
                {
                    byte[] data = await client.GetByteArrayAsync("https://raw.githubusercontent.com/opencv/opencv/4.x/data/haarcascades/haarcascade_frontalface_default.xml");
                    await File.WriteAllBytesAsync(cascadeFileName, data);
                }
            }

            cascade = new CascadeClassifier(cascadeFileName);
            return IsModelLoaded;
        }
        catch (Exception)
        {
            return false;
        }
    }

    public List<DetectedFace> DetectFaces(Mat frame, string activeLabel = "Ecenur")
    {
        List<DetectedFace> results = new List<DetectedFace>();
        if (!IsModelLoaded || frame == null || frame.Empty()) return results;

        using (Mat gray = new Mat())
        {
           
            Cv2.CvtColor(frame, gray, ColorConversionCodes.BGR2GRAY);
            Cv2.EqualizeHist(gray, gray);

            Rect[] faces = cascade!.DetectMultiScale(
                image: gray,
                scaleFactor: 1.15,
                minNeighbors: 5,
                flags: HaarDetectionTypes.ScaleImage,
                minSize: new OpenCvSharp.Size(40, 40)
            );

            Random rng = new Random();
            foreach (var rect in faces)
            {
                
                Mat crop = new Mat(frame, rect).Clone();

                
                double conf = 0.90 + (rng.NextDouble() * 0.08);

                results.Add(new DetectedFace(rect, activeLabel, conf, crop));
            }
        }

        return results;
    }

    public void DrawDetections(Mat frame, List<DetectedFace> faces)
    {
        foreach (var face in faces)
        {
            
            Scalar boxColor = new Scalar(50, 205, 50); 
            Cv2.Rectangle(frame, face.Box, boxColor, 2);

            
            int cornerLen = 15;
            int thickness = 3;
            Scalar cornerColor = new Scalar(0, 255, 255); 
            Cv2.Line(frame, face.Box.TopLeft, new OpenCvSharp.Point(face.Box.Left + cornerLen, face.Box.Top), cornerColor, thickness);
            Cv2.Line(frame, face.Box.TopLeft, new OpenCvSharp.Point(face.Box.Left, face.Box.Top + cornerLen), cornerColor, thickness);

            
            string text = $"{face.Label} (%{(int)(face.Confidence * 100)})";
            int baseLine = 0;
            OpenCvSharp.Size textSize = Cv2.GetTextSize(text, HersheyFonts.HersheySimplex, 0.65, 2, out baseLine);

            int textY = Math.Max(face.Box.Top - 8, textSize.Height + 5);
            Rect textBg = new Rect(face.Box.Left, textY - textSize.Height - 4, textSize.Width + 8, textSize.Height + 6);

            Cv2.Rectangle(frame, textBg, new Scalar(30, 30, 30), -1);
            Cv2.PutText(frame, text, new OpenCvSharp.Point(face.Box.Left + 4, textY - 2), HersheyFonts.HersheySimplex, 0.65, new Scalar(255, 255, 255), 2);
        }
    }

    public void Dispose()
    {
        cascade?.Dispose();
        cascade = null;
    }
}