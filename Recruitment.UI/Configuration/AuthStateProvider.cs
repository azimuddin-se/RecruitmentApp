namespace Recruitment.UI.Configuration
{
    public class AuthStateProvider
    {
        public event Action? OnChange;

        public void NotifyAuthenticationChanged()
        {
            OnChange?.Invoke();
        }
    }
}
