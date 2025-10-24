using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using SessionManager.ISessionManager;

namespace Recruitment.UI.Configuration
{
    public class IdleService
    {
        private readonly NavigationManager _nav;

        private readonly ISessionStorageService _sessionService;
        public IdleService(NavigationManager nav, ISessionStorageService sessionStorageService)
        {
            _nav = nav;
            _sessionService = sessionStorageService;
        }



        [JSInvokable("OnUserIdle")]
        public async Task OnUserIdle()
        {
            // Directly navigate here
            await _sessionService.ClearAsync();
            _nav.NavigateTo("/", true);
            await Task.CompletedTask;
        }

        public void RegisterLogoutCallback()
        {
            // Optional if you're not using it anymore
        }
    }
}
