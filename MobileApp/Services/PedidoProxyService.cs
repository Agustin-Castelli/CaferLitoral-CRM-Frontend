using Core.DTOs;
using Core.DTOs.Core.DTOs;
using Core.Interfaces;
using Infrastructure.Api;

namespace MobileApp.Services
{
    public class PedidoProxyService : IPedidoService
    {
        private readonly IPedidoService _apiService;
        private readonly IPedidoService _localService;
        private readonly IConnectivityService _connectivity;
        private readonly IConnectionModeService _connectionMode; // ⬅️ NUEVO

        public PedidoProxyService(
            PedidoApiService apiService,
            PedidoLocalService localService,
            IConnectivityService connectivity,
            IConnectionModeService connectionMode) // ⬅️ NUEVO
        {
            _apiService = apiService;
            _localService = localService;
            _connectivity = connectivity;
            _connectionMode = connectionMode; // ⬅️ NUEVO
        }

        public async Task<PedidoDTO> ObtenerPedidoPorCodigo(string codigo)
        {
            // ⬇️ VERIFICAR MODO PRIMERO
            if (!_connectionMode.IsOnlineMode)
            {
                System.Diagnostics.Debug.WriteLine("[PEDIDO PROXY] 🔴 Modo OFFLINE - Usando Local directo");
                return await _localService.ObtenerPedidoPorCodigo(codigo);
            }

            // ⬇️ Solo si está en modo ONLINE, intentar API
            if (_connectivity.IsConnected())
            {
                try
                {
                    System.Diagnostics.Debug.WriteLine("[PEDIDO PROXY] 🟢 Modo ONLINE - Intentando API");
                    return await _apiService.ObtenerPedidoPorCodigo(codigo);
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"[PEDIDO PROXY] ❌ Error API: {ex.Message}");
                    _connectionMode.SetOfflineMode();
                }
            }
            else
            {
                _connectionMode.SetOfflineMode();
            }

            System.Diagnostics.Debug.WriteLine("[PEDIDO PROXY] Usando Local Service");
            return await _localService.ObtenerPedidoPorCodigo(codigo);
        }

        public async Task<IEnumerable<PedidoDTO>> ObtenerHistorialPedidos(int codCli, int pageNumber = 1, int pageSize = 50)
        {
            // ⬇️ VERIFICAR MODO PRIMERO
            if (!_connectionMode.IsOnlineMode)
            {
                System.Diagnostics.Debug.WriteLine("[PEDIDO PROXY] 🔴 Modo OFFLINE - Usando Local directo");
                return await _localService.ObtenerHistorialPedidos(codCli, pageNumber, pageSize);
            }

            if (_connectivity.IsConnected())
            {
                try
                {
                    System.Diagnostics.Debug.WriteLine("[PEDIDO PROXY] 🟢 Modo ONLINE - Intentando API");
                    return await _apiService.ObtenerHistorialPedidos(codCli, pageNumber, pageSize);
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"[PEDIDO PROXY] ❌ Error API: {ex.Message}");
                    _connectionMode.SetOfflineMode();
                }
            }
            else
            {
                _connectionMode.SetOfflineMode();
            }

            System.Diagnostics.Debug.WriteLine("[PEDIDO PROXY] Usando Local Service");
            return await _localService.ObtenerHistorialPedidos(codCli, pageNumber, pageSize);
        }

        public async Task<IEnumerable<PedidoDTO>> GetAllPedidos()
        {
            // ⬇️ VERIFICAR MODO PRIMERO
            if (!_connectionMode.IsOnlineMode)
            {
                System.Diagnostics.Debug.WriteLine("[PEDIDO PROXY] 🔴 Modo OFFLINE - Usando Local directo");
                return await _localService.GetAllPedidos();
            }

            if (_connectivity.IsConnected())
            {
                try
                {
                    System.Diagnostics.Debug.WriteLine("[PEDIDO PROXY] 🟢 Modo ONLINE - Intentando API");
                    return await _apiService.GetAllPedidos();
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"[PEDIDO PROXY] ❌ Error API: {ex.Message}");
                    _connectionMode.SetOfflineMode();
                }
            }
            else
            {
                _connectionMode.SetOfflineMode();
            }

            System.Diagnostics.Debug.WriteLine("[PEDIDO PROXY] Usando Local Service");
            return await _localService.GetAllPedidos();
        }
    }
}