using DL_ImageInspector_Example.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;

namespace DL_ImageInspector_Example.Services
{
    public class MockInferenceService : IInferenceService
    {
        private static readonly Random _rnd = new Random();
        private static readonly string[] _labels = { "OK", "Scratch", "Dent", "Stain" };

        public IEnumerable<string> GetImagePaths(string folderPath)
        {
            if (!Directory.Exists(folderPath))
                return Enumerable.Empty<string>();

            return Directory.GetFiles(folderPath, "*.*")
                .Where(f => f.EndsWith(".jpg", StringComparison.OrdinalIgnoreCase)
                         || f.EndsWith(".png", StringComparison.OrdinalIgnoreCase)
                         || f.EndsWith(".bmp", StringComparison.OrdinalIgnoreCase));
        }

        public ImageResult RunInference(string imagePath)
        {
            // 인퍼런스 딜레이 흉내
            Thread.Sleep(300);

            var label = _labels[_rnd.Next(_labels.Length)];
            return new ImageResult
            {
                ImagePath = imagePath,
                Label = label,
                Confidence = (float)(_rnd.NextDouble() * 0.4 + 0.6), // 0.6 ~ 1.0
                IsDefect = label != "OK"
            };
        }
    }
}