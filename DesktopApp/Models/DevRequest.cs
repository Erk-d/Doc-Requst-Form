namespace DesktopApp.Models
{
    /// <summary>
    /// Deviation request.
    /// Inherits all shared fields from ChangeNoticeBase.
    /// </summary>
    public class DevRequest : ChangeNoticeBase
    {
        public string? DevNumber { get; set; }
        public string RequestType { get; set; } = "DEV";
    }
}
