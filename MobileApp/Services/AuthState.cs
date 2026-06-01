using Core.DTOs;

namespace MobileApp.Services
{
    public interface IAuthState
    {
        bool IsLoggedIn { get; }
        UserDataResponse? CurrentUser { get; }
        event Action OnAuthenticationStateChanged;
        void SetLoggedIn(bool value, UserDataResponse? user = null);
        Task LogoutAsync();
    }

    public class AuthState : IAuthState
    {
        private readonly ITokenStorageService _tokenStorage; // ⬅️ IMPORTANTE

        public bool IsLoggedIn { get; private set; }
        public UserDataResponse? CurrentUser { get; private set; }
        public event Action OnAuthenticationStateChanged;

        // ⬇️ CONSTRUCTOR CON INYECCIÓN
        public AuthState(ITokenStorageService tokenStorage)
        {
            _tokenStorage = tokenStorage;
        }

        public void SetLoggedIn(bool value, UserDataResponse? user = null)
        {
            IsLoggedIn = value;
            CurrentUser = value ? user : null;
            OnAuthenticationStateChanged?.Invoke();
        }

        public async Task LogoutAsync()
        {
            await _tokenStorage.ClearTokenAsync();

            IsLoggedIn = false;
            CurrentUser = null;

            System.Diagnostics.Debug.WriteLine("[AUTH] Logout completado");

            OnAuthenticationStateChanged?.Invoke();
        }
    }
}









//using Core.DTOs;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace MobileApp.Services
//{
//    public interface IAuthState
//    {
//        bool IsLoggedIn { get; }
//        UserDataResponse? CurrentUser { get; } // Cambia UserDto por el nombre de tu DTO
//        event Action OnAuthenticationStateChanged;
//        void SetLoggedIn(bool value, UserDataResponse? user = null);
//        //void Logout();
//        Task LogoutAsync(); // ⬅️ CAMBIAR a async
//    }

//    public class AuthState : IAuthState
//    {
//        private readonly ITokenStorageService _tokenStorage;
//        public bool IsLoggedIn { get; private set; }
//        public UserDataResponse? CurrentUser { get; private set; } // Cambia UserDto por el nombre de tu DTO
//        public event Action OnAuthenticationStateChanged;

//        // ⬇️ INYECTAR TokenStorageService
//        public AuthState(ITokenStorageService tokenStorage)
//        {
//            _tokenStorage = tokenStorage;
//        }

//        public void SetLoggedIn(bool value, UserDataResponse? user = null)
//        {
//            IsLoggedIn = value;
//            CurrentUser = value ? user : null;
//            OnAuthenticationStateChanged?.Invoke();
//        }

//        // ⬇️ CAMBIAR a async y limpiar token
//        public async Task LogoutAsync()
//        {
//            // Limpiar token del SecureStorage
//            await _tokenStorage.ClearTokenAsync();

//            IsLoggedIn = false;
//            CurrentUser = null;

//            System.Diagnostics.Debug.WriteLine("[AUTH] Logout completado - Token eliminado");

//            OnAuthenticationStateChanged?.Invoke();
//        }

//        //public void Logout()
//        //{
//        //    IsLoggedIn = false;
//        //    CurrentUser = null;
//        //    OnAuthenticationStateChanged?.Invoke();
//        //}
//    }

//}
