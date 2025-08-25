namespace ICS_Thailand.Interface
{
    public interface IUserSessionService
    {
        bool IsUserLoggedIn(string username);
        void SetUserLogin(string username);
        void RemoveUserLogin(string username);
    }
}
