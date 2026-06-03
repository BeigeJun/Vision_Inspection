using DL_ImageInspector.SystemInfo.Models;

namespace DL_ImageInspector.SystemInfo.Services
{
    public interface ISystemInfoService
    {
        SystemInfoData GetSystemInfo();
    }
}