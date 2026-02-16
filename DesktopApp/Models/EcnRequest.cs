namespace DesktopApp.Models
{
    /// <summary>
    /// Engineering Change Notice request.
    /// Inherits all shared fields from ChangeNoticeBase.
    /// </summary>
    public class EcnRequest : ChangeNoticeBase
    {
        public string? EcnNumber { get; set; }
        public string RequestType { get; set; } = "ECN";
    }
}
