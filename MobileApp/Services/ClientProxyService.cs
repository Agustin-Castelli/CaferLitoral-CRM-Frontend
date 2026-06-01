using Core.DTOs;
using Core.Interfaces;
using Infrastructure.Api;

namespace MobileApp.Services
{
    public class ClientProxyService : IClientService
    {
        private readonly IClientService _apiService;
        private readonly IClientService _localService;
        private readonly IConnectivityService _connectivity;
        private readonly IConnectionModeService _connectionMode; // ⬅️ NUEVO

        public ClientProxyService(
            ClientApiService apiService,
            ClientLocalService localService,
            IConnectivityService connectivity,
            IConnectionModeService connectionMode) // ⬅️ NUEVO
        {
            _apiService = apiService;
            _localService = localService;
            _connectivity = connectivity;
            _connectionMode = connectionMode; // ⬅️ NUEVO
        }

        public async Task<IEnumerable<ClientData>> SearchClientsAsync(string term)
        {
            System.Diagnostics.Debug.WriteLine($"[CLIENT PROXY] SearchClientsAsync - Término: '{term}'");

            // ⬇️ VERIFICAR MODO PRIMERO
            if (!_connectionMode.IsOnlineMode)
            {
                System.Diagnostics.Debug.WriteLine("[CLIENT PROXY] 🔴 Modo OFFLINE - Usando Local directo");
                return await _localService.SearchClientsAsync(term);
            }

            // ⬇️ Solo si está en modo ONLINE, intentar API
            if (_connectivity.IsConnected())
            {
                try
                {
                    System.Diagnostics.Debug.WriteLine("[CLIENT PROXY] 🟢 Modo ONLINE - Intentando API");
                    return await _apiService.SearchClientsAsync(term);
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"[CLIENT PROXY] ❌ Error API: {ex.Message}");
                    _connectionMode.SetOfflineMode();
                }
            }
            else
            {
                _connectionMode.SetOfflineMode();
            }

            System.Diagnostics.Debug.WriteLine("[CLIENT PROXY] Usando Local Service");
            return await _localService.SearchClientsAsync(term);
        }

        public async Task<ClientData> GetClientePorIdAsync(int id)
        {
            System.Diagnostics.Debug.WriteLine($"[CLIENT PROXY] GetClientePorIdAsync - ID: {id}");

            // ⬇️ VERIFICAR MODO PRIMERO
            if (!_connectionMode.IsOnlineMode)
            {
                System.Diagnostics.Debug.WriteLine("[CLIENT PROXY] 🔴 Modo OFFLINE - Usando Local directo");
                return await _localService.GetClientePorIdAsync(id);
            }

            if (_connectivity.IsConnected())
            {
                try
                {
                    System.Diagnostics.Debug.WriteLine("[CLIENT PROXY] 🟢 Modo ONLINE - Intentando API");
                    return await _apiService.GetClientePorIdAsync(id);
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"[CLIENT PROXY] ❌ Error API: {ex.Message}");
                    _connectionMode.SetOfflineMode();
                }
            }
            else
            {
                _connectionMode.SetOfflineMode();
            }

            System.Diagnostics.Debug.WriteLine("[CLIENT PROXY] Usando Local Service");
            return await _localService.GetClientePorIdAsync(id);
        }

        public async Task<ClientResumenDto?> GetResumenCliente(int codCli)
        {
            System.Diagnostics.Debug.WriteLine($"[CLIENT PROXY] GetResumenCliente - CodCli: {codCli}");

            // ⬇️ VERIFICAR MODO PRIMERO
            if (!_connectionMode.IsOnlineMode)
            {
                System.Diagnostics.Debug.WriteLine("[CLIENT PROXY] 🔴 Modo OFFLINE - Usando Local directo");
                return await _localService.GetResumenCliente(codCli);
            }

            if (_connectivity.IsConnected())
            {
                try
                {
                    System.Diagnostics.Debug.WriteLine("[CLIENT PROXY] 🟢 Modo ONLINE - Intentando API");
                    return await _apiService.GetResumenCliente(codCli);
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"[CLIENT PROXY] ❌ Error API: {ex.Message}");
                    _connectionMode.SetOfflineMode();
                }
            }
            else
            {
                _connectionMode.SetOfflineMode();
            }

            System.Diagnostics.Debug.WriteLine("[CLIENT PROXY] Usando Local Service");
            return await _localService.GetResumenCliente(codCli);
        }
    }
}