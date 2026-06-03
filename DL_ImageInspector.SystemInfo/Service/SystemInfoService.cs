using DL_ImageInspector.SystemInfo.Models;
using System;
using System.IO;
using System.Management;

namespace DL_ImageInspector.SystemInfo.Services
{
    public class SystemInfoService : ISystemInfoService
    {
        public SystemInfoData GetSystemInfo()
        {
            var info = new SystemInfoData();

            try
            {
                using var searcher = new ManagementObjectSearcher("SELECT * FROM Win32_Processor");
                foreach (var obj in searcher.Get())
                {
                    info.CpuName = obj["Name"]?.ToString()?.Trim();
                    info.CpuCores = Convert.ToInt32(obj["NumberOfCores"]);
                    info.CpuThreads = Convert.ToInt32(obj["NumberOfLogicalProcessors"]);
                    break;
                }
            }
            catch { info.CpuName = "알 수 없음"; }

            try
            {
                using var searcher = new ManagementObjectSearcher("SELECT * FROM Win32_VideoController");
                foreach (var obj in searcher.Get())
                {
                    info.GpuName = obj["Name"]?.ToString()?.Trim();
                    long vram = Convert.ToInt64(obj["AdapterRAM"]);
                    info.GpuVram = vram > 0
                        ? $"{vram / (1024 * 1024 * 1024.0):F1} GB"
                        : "알 수 없음";
                    break;
                }
            }
            catch { info.GpuName = "알 수 없음"; }

            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            info.IsOnnxAvailable = File.Exists(Path.Combine(baseDir, "onnxruntime.dll"));
            info.IsOpenVinoAvailable = File.Exists(Path.Combine(baseDir, "openvinod.dll"));
            info.IsTensorRtAvailable = File.Exists(Path.Combine(baseDir, "nvinfer_10.dll"));

            return info;
        }
    }
}