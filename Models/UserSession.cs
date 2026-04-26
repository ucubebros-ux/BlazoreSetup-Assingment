namespace EventEase.Models
{
    public class UserSession
    {
        public int UserId { get; set; }
        public string? UserName { get; set; }
        public string? Email { get; set; }
        public DateTime LoginTime { get; set; }
        public List<int> RegisteredEventIds { get; set; } = new();
        public bool IsActive { get; set; } = true;

        public void ResetSession()
        {
            UserId = 0;
            UserName = null;
            Email = null;
            RegisteredEventIds.Clear();
            IsActive = false;
        }
    }
}
