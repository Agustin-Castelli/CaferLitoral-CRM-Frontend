using Core.DTOs;
using Core.DTOs.Core.DTOs;
using Core.Interfaces;
using Infrastructure.Api;

namespace MobileApp.Services
{
    public class CrearPedidoProxyService : ICrearPedidoService
    {
        private readonly ICrearPedidoService _apiService;
        private readonly ICrearPedidoService _localService;
        private readonly IConnectivityService _connectivity;
        private readonly IConnectionModeService _connectionMode; // ⬅️ NUEVO

        public CrearPedidoProxyService(
            CrearPedidoApiService apiService,
            CrearPedidoLocalService localService,
            IConnectivityService connectivity,
            IConnectionModeService connectionMode) // ⬅️ NUEVO
        {
            _apiService = apiService;
            _localService = localService;
            _connectivity = connectivity;
            _connectionMode = connectionMode; // ⬅️ NUEVO
        }

        public async Task<bool> CrearPedidoAsync(CrearPedidoDTO pedido)
        {
            // ⬇️ VERIFICAR MODO PRIMERO
            if (!_connectionMode.IsOnlineMode)
            {
                System.Diagnostics.Debug.WriteLine("[CREAR PEDIDO PROXY] 🔴 Modo OFFLINE - Guardando en Local");
                return await _localService.CrearPedidoAsync(pedido);
            }

            // ⬇️ Solo si está en modo ONLINE, intentar API
            if (_connectivity.IsConnected())
            {
                try
                {
                    System.Diagnostics.Debug.WriteLine("[CREAR PEDIDO PROXY] 🟢 Modo ONLINE - Enviando a API");
                    return await _apiService.CrearPedidoAsync(pedido);
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"[CREAR PEDIDO PROXY] ❌ Error API: {ex.Message}");
                    System.Diagnostics.Debug.WriteLine("[CREAR PEDIDO PROXY] → Cambiando a modo OFFLINE");

                    _connectionMode.SetOfflineMode();
                }
            }
            else
            {
                System.Diagnostics.Debug.WriteLine("[CREAR PEDIDO PROXY] Sin conexión detectada");
                _connectionMode.SetOfflineMode();
            }

            // Usar servicio local como fallback
            System.Diagnostics.Debug.WriteLine("[CREAR PEDIDO PROXY] Guardando en Local Service");
            return await _localService.CrearPedidoAsync(pedido);
        }
    }
}