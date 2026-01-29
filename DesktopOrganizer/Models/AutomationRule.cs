namespace DesktopOrganizer.Models
{
    public class AutomationRule
    {
        public string Id { get; set; } = System.Guid.NewGuid().ToString();
        public string ProcessName { get; set; } = ""; // e.g., "steam", "code"
        public string TargetProfileId { get; set; } = "";
        public bool IsEnabled { get; set; } = true;
    }
}
