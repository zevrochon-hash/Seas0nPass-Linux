namespace Seas0nPass.Models
{
    public class ITunesInfo
    {
        public bool IsAvailable { get; set; }
        public string Version { get; set; } = string.Empty;
        public string Path { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
    }

    public class ITunesCheckResult
    {
        public bool IsAvailable { get; set; }
        public string Version { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
    }
}