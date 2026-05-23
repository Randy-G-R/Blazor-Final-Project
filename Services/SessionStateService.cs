namespace EventEase.Services
{
    public class SessionStateService
    {
        public string CurrentUserName { get; set; } = string.Empty;

        public bool IsLoggedIn =>
            !string.IsNullOrWhiteSpace(CurrentUserName);
    }
}