namespace Seas0nPass.Models
{
    public class ProgressInfo
    {
        public double Percentage { get; set; }
        public string Message { get; set; } = string.Empty;
        public long BytesDownloaded { get; set; }
        public long TotalBytes { get; set; }
        public TimeSpan? EstimatedTimeRemaining { get; set; }
    }

    public class DownloadProgress : ProgressInfo
    {
        public long BytesPerSecond { get; set; }
    }

    public class PatchProgress : ProgressInfo
    {
        public string CurrentFile { get; set; } = string.Empty;
    }

    public class DFUProgress : ProgressInfo
    {
        public string DeviceStatus { get; set; } = string.Empty;
    }

    public class TetherProgress : ProgressInfo
    {
        public string CurrentStep { get; set; } = string.Empty;
    }
}