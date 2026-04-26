using EventEase.Models;

namespace EventEase.Services
{
    public class SessionStateService
    {
        private UserSession _currentSession = new();
        public event Action? OnSessionChanged;

        public UserSession GetCurrentSession()
        {
            return _currentSession;
        }

        public void LoginUser(string userName, string email)
        {
            _currentSession = new UserSession
            {
                UserId = new Random().Next(1000, 9999),
                UserName = userName,
                Email = email,
                LoginTime = DateTime.Now,
                IsActive = true
            };
            NotifyStateChanged();
        }

        public void LogoutUser()
        {
            _currentSession.ResetSession();
            NotifyStateChanged();
        }

        public void RegisterForEvent(int eventId)
        {
            if (_currentSession.IsActive && !_currentSession.RegisteredEventIds.Contains(eventId))
            {
                _currentSession.RegisteredEventIds.Add(eventId);
                NotifyStateChanged();
            }
        }

        public void UnregisterFromEvent(int eventId)
        {
            if (_currentSession.RegisteredEventIds.Contains(eventId))
            {
                _currentSession.RegisteredEventIds.Remove(eventId);
                NotifyStateChanged();
            }
        }

        public bool IsUserRegisteredForEvent(int eventId)
        {
            return _currentSession.RegisteredEventIds.Contains(eventId);
        }

        private void NotifyStateChanged() => OnSessionChanged?.Invoke();
    }
}
