using System;
using System.Collections.Generic;
using System.IO;
using OpenCvSharp;

namespace YMH219_FaceRecognition;

public class FaceRecognizerService
{
    public List<string> KnownVolunteers { get; private set; }
    public string ActiveLabel { get; set; }
    private readonly string outputDirectory = "Faces";

    public FaceRecognizerService()
    {
        
        KnownVolunteers = new List<string> { "Ecenur", "Gönüllü 1 (Ahmet)", "Gönüllü 2 (Zeynep)", "Misafir" };
        ActiveLabel = KnownVolunteers[0];

        EnsureOutputDirectory();
    }

    private void EnsureOutputDirectory()
    {
        if (!Directory.Exists(outputDirectory))
        {
            Directory.CreateDirectory(outputDirectory);
        }
    }

    
    public string? SaveFaceCrop(DetectedFace face)
    {
        if (face.CropImage == null || face.CropImage.Empty()) return null;

        try
        {
            EnsureOutputDirectory();
            string cleanLabel = face.Label.Replace(" ", "_").Replace("(", "").Replace(")", "");
            string fileName = Path.Combine(outputDirectory, $"{cleanLabel}_{DateTime.Now:yyyyMMdd_HHmmss_fff}.jpg");

            face.CropImage.SaveImage(fileName);
            return fileName;
        }
        catch
        {
            return null;
        }
    }
}
