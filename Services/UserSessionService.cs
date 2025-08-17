namespace EventEase.Services
{
    public class UserSession
    {
        public string? UserName { get; set; }
        public string? Email { get; set; }
        public List<int> ViewedEvents { get; set; } = new();
        public List<int> RegisteredEvents { get; set; } = new();
        public DateTime SessionStart { get; set; } = DateTime.Now;
    }

    public interface IUserSessionService
    {
        UserSession GetSession();
        void SetUserInfo(string name, string email);
        void AddViewedEvent(int eventId);
        void AddRegisteredEvent(int eventId);
        void ClearSession();
    }

    public class UserSessionService : IUserSessionService
    {
        private UserSession _session = new();

        public UserSession GetSession() => _session;

        public void SetUserInfo(string name, string email)
        {
            _session.UserName = name;
            _session.Email = email;
        }

        public void AddViewedEvent(int eventId)
        {
            if (!_session.ViewedEvents.Contains(eventId))
            {
                _session.ViewedEvents.Add(eventId);
            }
        }

        public void AddRegisteredEvent(int eventId)
        {
            if (!_session.RegisteredEvents.Contains(eventId))
            {
                _session.RegisteredEvents.Add(eventId);
            }
        }

        public void ClearSession()
        {
            _session = new UserSession();
        }
    }
}
