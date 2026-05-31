using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DL_ImageInspector_Example.Models
{
    public class ImageResult
    {
        // 이미지 파일 경로
        public string ImagePath { get; set; }

        // 예측 결과 라벨 (OK, Scratch, Dent 등)
        public string Label { get; set; }

        // 신뢰도 0.0 ~ 1.0
        public float Confidence { get; set; }

        // 불량 여부
        public bool IsDefect { get; set; }
    }
}