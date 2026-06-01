using DL_ImageInspector.Core.Models;
using System.Collections.Generic;

namespace DL_ImageInspector.Core.Services
{
    public interface IInferenceService
    {
        // 폴더에서 이미지 경로 목록 가져오기
        IEnumerable<string> GetImagePaths(string folderPath);

        // 단건 인퍼런스 실행
        ImageResult RunInference(string imagePath);
    }
}