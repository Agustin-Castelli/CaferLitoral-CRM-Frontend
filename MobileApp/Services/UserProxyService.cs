using Core.DTOs;
using Core.Interfaces;
using Infrastructure.Api;
using Microsoft.Maui.Media;
using System;
using System.Net.Http;

namespace MobileApp.Services
{
    public class UserProxyService : IUserService
    {
        private readonly IUserService _apiService;
        private readonly IUserService _localService;
        private readonly IConnectivityService _connectivity;
        private readonly ITokenStorageService _tokenStorage;
        private readonly IConnectionModeService _connectionMode;

        public UserProxyService(
            UserApiService apiService,
            UserLocalService localService,
            IConnectivityService connectivity,
            ITokenStorageService tokenStorage,
            IConnectionModeService connectionMode)
        {
            _apiService = apiService;
            _localService = localService;
            _connectivity = connectivity;
            _tokenStorage = tokenStorage;
            System.Diagnostics.Debug.WriteLine($"--------------> UserProxyService inicializado <--------------");
            _connectionMode = connectionMode;
        }

        public async Task<UserDataResponse?> LoginAsync(UserLoginDto request)
        {
            System.Diagnostics.Debug.WriteLine($"--------------> Entrando a Proxy.LoginAsync <--------------");

            if (_connectivity.IsConnected())
            {
                try
                {
                    System.Diagnostics.Debug.WriteLine($"--------------> Intentando login contra API <--------------");

                    var result = await _apiService.LoginAsync(request);

                    if (result != null)
                    {
                        System.Diagnostics.Debug.WriteLine($"[USER PROXY] ✅ Login API exitoso");
                        System.Diagnostics.Debug.WriteLine($"[USER PROXY] Token recibido: {!string.IsNullOrEmpty(result.Token)}");
                        System.Diagnostics.Debug.WriteLine($"[USER PROXY] Token length: {result.Token?.Length ?? 0}");

                        // 🔥 GUARDAR TOKEN CON MANEJO DE ERRORES
                        try
                        {
                            await _tokenStorage.SetTokenAsync(result.Token);
                            System.Diagnostics.Debug.WriteLine($"[USER PROXY] ✅ SetTokenAsync completado");

                            // Verificar inmediatamente
                            var tokenGuardado = await _tokenStorage.GetTokenAsync();
                            if (string.IsNullOrEmpty(tokenGuardado))
                            {
                                System.Diagnostics.Debug.WriteLine($"[USER PROXY] ❌❌❌ ERROR CRÍTICO: Token NO se recuperó después de guardar");
                            }
                            else
                            {
                                System.Diagnostics.Debug.WriteLine($"[USER PROXY] ✅✅✅ Token verificado OK en UserProxy");
                            }
                        }
                        catch (Exception tokenEx)
                        {
                            System.Diagnostics.Debug.WriteLine($"[USER PROXY] ❌❌❌ EXCEPCIÓN guardando token: {tokenEx.Message}");
                            System.Diagnostics.Debug.WriteLine($"[USER PROXY] ❌ StackTrace: {tokenEx.StackTrace}");
                        }

                        // 🔥 ESTABLECER MODO ONLINE (sin await - depende de tu implementación)
                        _connectionMode.SetOnlineMode(true);
                        System.Diagnostics.Debug.WriteLine($"[USER PROXY] ✅ Modo online establecido");
                    }

                    return result;
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"Error: {ex}");
                    System.Diagnostics.Debug.WriteLine($"--------------> Falló login contra API, probando Local. <--------------");
                    return await _localService.LoginAsync(request);
                }
            }
            else
            {
                System.Diagnostics.Debug.WriteLine($"--------------> Sin internet, usando Local <--------------");
                return await _localService.LoginAsync(request);
            }
        }
    }
}

