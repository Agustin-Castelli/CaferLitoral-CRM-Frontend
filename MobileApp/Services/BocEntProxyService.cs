using Core.DTOs;
using Core.Interfaces;
using Infrastructure.Api;
using Infrastructure.Local;

namespace MobileApp.Services
{
    public class BocEntProxyService : IBocEntService
    {
        private readonly IBocEntService _apiService;
        private readonly IBocEntService _localService;
        private readonly IConnectivityService _connectivity;
        private readonly IConnectionModeService _connectionMode; // ⬅️ NUEVO

        public BocEntProxyService(
            BocEntApiService apiService,
            BocEntLocalService localService,
            IConnectivityService connectivity,
            IConnectionModeService connectionMode) // ⬅️ NUEVO
        {
            _apiService = apiService;
            _localService = localService;
            _connectivity = connectivity;
            _connectionMode = connectionMode; // ⬅️ NUEVO
        }

        public async Task<IEnumerable<BocaEntregaDTO>> GetAll()
        {
            // ⬇️ VERIFICAR MODO PRIMERO
            if (!_connectionMode.IsOnlineMode)
            {
                System.Diagnostics.Debug.WriteLine("[BOCENT PROXY] 🔴 Modo OFFLINE - Usando Local directo");
                return await _localService.GetAll();
            }

            // ⬇️ Solo si está en modo ONLINE, intentar API
            if (_connectivity.IsConnected())
            {
                try
                {
                    System.Diagnostics.Debug.WriteLine("[BOCENT PROXY] 🟢 Modo ONLINE - Intentando API");
                    return await _apiService.GetAll();
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"[BOCENT PROXY] ❌ Error API: {ex.Message}");
                    _connectionMode.SetOfflineMode();
                }
            }
            else
            {
                _connectionMode.SetOfflineMode();
            }

            System.Diagnostics.Debug.WriteLine("[BOCENT PROXY] Usando Local Service");
            return await _localService.GetAll();
        }

        public async Task<IEnumerable<BocaEntregaDTO>> GetByCliente(int codCli)
        {
            // ⬇️ VERIFICAR MODO PRIMERO
            if (!_connectionMode.IsOnlineMode)
            {
                System.Diagnostics.Debug.WriteLine("[BOCENT PROXY] 🔴 Modo OFFLINE - Usando Local directo");
                return await _localService.GetByCliente(codCli);
            }

            // ⬇️ Solo si está en modo ONLINE, intentar API
            if (_connectivity.IsConnected())
            {
                try
                {
                    System.Diagnostics.Debug.WriteLine("[BOCENT PROXY] 🟢 Modo ONLINE - Intentando API");
                    return await _apiService.GetByCliente(codCli);
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"[BOCENT PROXY] ❌ Error API: {ex.Message}");
                    _connectionMode.SetOfflineMode();
                }
            }
            else
            {
                _connectionMode.SetOfflineMode();
            }

            System.Diagnostics.Debug.WriteLine("[BOCENT PROXY] Usando Local Service");
            return await _localService.GetByCliente(codCli);
        }
    }
}