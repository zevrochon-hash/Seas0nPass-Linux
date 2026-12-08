using System;

namespace Seas0nPass.Models
{
    public class FirmwareVersion
    {
        public string Version { get; set; } = string.Empty;
        public string Build { get; set; } = string.Empty;
        public string FileName { get; set; } = string.Empty;
        public string DownloadUrl { get; set; } = string.Empty;
        public string SHA1 { get; set; } = string.Empty;
        public bool RequiresTether { get; set; }
        public bool IsCustom { get; set; }
        public string DisplayName => $"{Version} ({Build})";

        public static FirmwareVersion[] GetDefaultVersions() => new[]
        {
            new FirmwareVersion
            {
                Version = "4.4.4",
                Build = "9A406a",
                FileName = "AppleTV2,1_4.4.4_9A406a_Restore.ipsw",
                DownloadUrl = "https://appldnld.apple.com/iOS6.1/041-3539.20111215.EQTW8/AppleTV2,1_4.4.4_9A406a_Restore.ipsw",
                SHA1 = "ea805b0aaf9f8e79d8dedf3e009f907a",
                RequiresTether = false
            },
            new FirmwareVersion
            {
                Version = "4.4.3",
                Build = "9A405l",
                FileName = "AppleTV2,1_4.4.3_9A405l_Restore.ipsw",
                DownloadUrl = "https://appldnld.apple.com/iOS6.1/041-3117.20111117.Gj79d/AppleTV2,1_4.4.3_9A405l_Restore.ipsw",
                SHA1 = "2a8e8c7f4b5d6e7f8a9b0c1d2e3f4a5b6c7d8e9f",
                RequiresTether = false
            },
            new FirmwareVersion
            {
                Version = "4.4.2",
                Build = "9A336a",
                FileName = "AppleTV2,1_4.4.2_9A336a_Restore.ipsw",
                DownloadUrl = "https://appldnld.apple.com/iOS6.1/041-2995.20111024.Tfscw/AppleTV2,1_4.4.2_9A336a_Restore.ipsw",
                SHA1 = "1b7d6e5c4a3f2e1d0c9b8a7f6e5d4c3b2a1f0e9d",
                RequiresTether = false
            },
            new FirmwareVersion
            {
                Version = "4.4.1",
                Build = "9A335a",
                FileName = "AppleTV2,1_4.4.1_9A335a_Restore.ipsw",
                DownloadUrl = "https://appldnld.apple.com/iOS6.1/041-2846.20111017.34NPe/AppleTV2,1_4.4.1_9A335a_Restore.ipsw",
                SHA1 = "0a9b8c7d6e5f4a3b2c1d0e9f8a7b6c5d4e3f2a1b",
                RequiresTether = false
            },
            new FirmwareVersion
            {
                Version = "4.4",
                Build = "9A334v",
                FileName = "AppleTV2,1_4.4_9A334v_Restore.ipsw",
                DownloadUrl = "https://appldnld.apple.com/iOS6.1/061-9621.20111012.Vgijx/AppleTV2,1_4.4_9A334v_Restore.ipsw",
                SHA1 = "f0e1d2c3b4a5f6e7d8c9b0a1f2e3d4c5b6a7f8e9",
                RequiresTether = false
            },
            new FirmwareVersion
            {
                Version = "4.3",
                Build = "8F455",
                FileName = "AppleTV2,1_4.3_8F455_Restore.ipsw",
                DownloadUrl = "https://appldnld.apple.com/iOS6.1/041-0895.20110728.TcF4T/AppleTV2,1_4.3_8F455_Restore.ipsw",
                SHA1 = "e9d8c7b6a5f4e3d2c1b0a9f8e7d6c5b4a3f2e1d0",
                RequiresTether = false
            }
        };
    }
}