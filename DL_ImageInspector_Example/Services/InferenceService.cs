using DL_ImageInspector_Example.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace DL_ImageInspector_Example.Services
{
    public enum BackendType { TensorRT = 0, ONNX = 1, OpenVINO = 2 }

    public class InferenceService : IInferenceService, IDisposable
    {
        private IntPtr _handle = IntPtr.Zero;
        private int _inputHeight;
        private int _inputWidth;
        private int _outputSize;
        private bool _isLoaded = false;

        private static readonly string[] Labels = { "Good", "Broken", "Contamination" };

        private static readonly float[] Mean = { 0.485f, 0.456f, 0.406f };
        private static readonly float[] Std = { 0.229f, 0.224f, 0.225f };

        public bool LoadModel(string modelPath, string device, BackendType backend, int height = 900, int width = 900)
        {
            if (_handle != IntPtr.Zero)
                NativeInference.Destroy(_handle);

            _handle = NativeInference.Create((int)backend);
            if (_handle == IntPtr.Zero) return false;

            _isLoaded = NativeInference.BLoad(_handle, modelPath, device, height, width);

            if (_isLoaded)
            {
                var inputShape = new ulong[8];
                NativeInference.ReturnInputShape(_handle, inputShape, out int inSize);
                _inputHeight = (int)inputShape[2];
                _inputWidth = (int)inputShape[3];

                var outputShape = new ulong[8];
                NativeInference.ReturnOutputShape(_handle, outputShape, out int outSize);
                _outputSize = 1;
                for (int i = 0; i < outSize; i++)
                    _outputSize *= (int)outputShape[i];
            }

            return _isLoaded;
        }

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
            if (!_isLoaded)
                throw new InvalidOperationException("모델이 로드되지 않았습니다.");

            var input = PreprocessImage(imagePath, _inputHeight, _inputWidth);
            int inputSize = _inputHeight * _inputWidth * 3;

            var output = new float[_outputSize];
            NativeInference.Infer(_handle, input, inputSize, output, _outputSize);

            // Segmentation: 픽셀별 argmax
            int numClasses = NativeInference.NReturnClassNum(_handle);
            int h = _inputHeight;
            int w = _inputWidth;
            int hw = h * w;

            int[] classCounts = new int[numClasses];
            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    int bestCls = 0;
                    float bestVal = output[y * w + x];
                    for (int c = 1; c < numClasses; c++)
                    {
                        float val = output[c * hw + y * w + x];
                        if (val > bestVal) { bestVal = val; bestCls = c; }
                    }
                    classCounts[bestCls]++;
                }
            }

            int defectPixels = classCounts.Skip(1).Sum();
            float defectRatio = (float)defectPixels / hw;
            bool isDefect = defectRatio > 0.01f;

            int dominantDefect = 1;
            for (int c = 2; c < numClasses; c++)
                if (classCounts[c] > classCounts[dominantDefect])
                    dominantDefect = c;

            string label = isDefect ? Labels[Math.Min(dominantDefect, Labels.Length - 1)] : Labels[0];

            return new ImageResult
            {
                ImagePath = imagePath,
                Label = label,
                Confidence = isDefect ? defectRatio : 1f - defectRatio,
                IsDefect = isDefect
            };
        }

        private float[] PreprocessImage(string imagePath, int height, int width)
        {
            var bitmap = new System.Drawing.Bitmap(imagePath);
            var resized = new System.Drawing.Bitmap(bitmap, new System.Drawing.Size(width, height));

            float[] result = new float[3 * height * width];
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    var pixel = resized.GetPixel(x, y);
                    int idx = y * width + x;
                    result[0 * height * width + idx] = (pixel.R / 255f - Mean[0]) / Std[0];
                    result[1 * height * width + idx] = (pixel.G / 255f - Mean[1]) / Std[1];
                    result[2 * height * width + idx] = (pixel.B / 255f - Mean[2]) / Std[2];
                }
            }
            return result;
        }

        public void Dispose()
        {
            if (_handle != IntPtr.Zero)
            {
                NativeInference.Destroy(_handle);
                _handle = IntPtr.Zero;
            }
        }
    }
}