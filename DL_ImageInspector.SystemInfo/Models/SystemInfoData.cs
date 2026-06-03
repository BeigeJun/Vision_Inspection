namespace DL_ImageInspector.SystemInfo.Models
{
    public class SystemInfoData
    {
        public string CpuName { get; set; }
        public int CpuCores { get; set; }
        public int CpuThreads { get; set; }
        public string GpuName { get; set; }
        public string GpuVram { get; set; }
        public bool IsOnnxAvailable { get; set; }
        public bool IsOpenVinoAvailable { get; set; }
        public bool IsTensorRtAvailable { get; set; }
    }
}