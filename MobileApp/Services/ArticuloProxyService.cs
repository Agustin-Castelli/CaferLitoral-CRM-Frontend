using Core.DTOs;
using Core.Interfaces;
using Infrastructure.Api;

namespace MobileApp.Services
{
    public class ArticuloProxyService : IArticuloService
    {
        private readonly IArticuloService _apiService;
        private readonly IArticuloService _localService;
        private readonly IConnectivityService _connectivity;
        private readonly IConnectionModeService _connectionMode; // ⬅️ NUEVO

        public ArticuloProxyService(
            ArticuloApiService apiService,
            ArticuloLocalService localService,
            IConnectivityService connectivity,
            IConnectionModeService connectionMode) // ⬅️ NUEVO
        {
            _apiService = apiService;
            _localService = localService;
            _connectivity = connectivity;
            _connectionMode = connectionMode; // ⬅️ NUEVO
        }

        public async Task<IEnumerable<ArticuloDTO>> GetAll()
        {
            // ⬇️ VERIFICAR MODO PRIMERO
            if (!_connectionMode.IsOnlineMode)
            {
                System.Diagnostics.Debug.WriteLine("[ARTICULO PROXY] 🔴 Modo OFFLINE - Usando Local directo");
                return await _localService.GetAll();
            }

            // ⬇️ Solo si está en modo ONLINE, intentar API
            if (_connectivity.IsConnected())
            {
                try
                {
                    System.Diagnostics.Debug.WriteLine("[ARTICULO PROXY] 🟢 Modo ONLINE - Intentando API");
                    return await _apiService.GetAll();
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"[ARTICULO PROXY] ❌ Error API: {ex.Message}");
                    System.Diagnostics.Debug.WriteLine("[ARTICULO PROXY] → Cambiando a modo OFFLINE");

                    _connectionMode.SetOfflineMode(); // ⬅️ Cambiar a offline si falla
                }
            }
            else
            {
                System.Diagnostics.Debug.WriteLine("[ARTICULO PROXY] Sin conexión detectada");
                _connectionMode.SetOfflineMode(); // ⬅️ Forzar offline
            }

            System.Diagnostics.Debug.WriteLine("[ARTICULO PROXY] Usando Local Service");
            return await _localService.GetAll();
        }

        public async Task<IEnumerable<ArticuloDTO>> ObtenerArticulos(int pageNumber = 1, int pageSize = 50)
        {
            // ⬇️ VERIFICAR MODO PRIMERO
            if (!_connectionMode.IsOnlineMode)
            {
                System.Diagnostics.Debug.WriteLine("[ARTICULO PROXY] 🔴 Modo OFFLINE - Usando Local directo");
                return await _localService.ObtenerArticulos(pageNumber, pageSize);
            }

            // ⬇️ Solo si está en modo ONLINE, intentar API
            if (_connectivity.IsConnected())
            {
                try
                {
                    System.Diagnostics.Debug.WriteLine("[ARTICULO PROXY] 🟢 Modo ONLINE - Intentando API");
                    return await _apiService.ObtenerArticulos(pageNumber, pageSize);
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"[ARTICULO PROXY] ❌ Error API: {ex.Message}");
                    System.Diagnostics.Debug.WriteLine("[ARTICULO PROXY] → Cambiando a modo OFFLINE");

                    _connectionMode.SetOfflineMode();
                }
            }
            else
            {
                System.Diagnostics.Debug.WriteLine("[ARTICULO PROXY] Sin conexión detectada");
                _connectionMode.SetOfflineMode();
            }

            System.Diagnostics.Debug.WriteLine("[ARTICULO PROXY] Usando Local Service");
            return await _localService.ObtenerArticulos(pageNumber, pageSize);
        }

        public async Task<IEnumerable<ArticuloDTO>> ObtenerArticulosPorNombre(string desArt)
        {
            // ⬇️ VERIFICAR MODO PRIMERO
            if (!_connectionMode.IsOnlineMode)
            {
                System.Diagnostics.Debug.WriteLine("[ARTICULO PROXY] 🔴 Modo OFFLINE - Usando Local directo");
                return await _localService.ObtenerArticulosPorNombre(desArt);
            }

            if (_connectivity.IsConnected())
            {
                try
                {
                    System.Diagnostics.Debug.WriteLine("[ARTICULO PROXY] 🟢 Modo ONLINE - Intentando API");
                    return await _apiService.ObtenerArticulosPorNombre(desArt);
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"[ARTICULO PROXY] ❌ Error API: {ex.Message}");
                    _connectionMode.SetOfflineMode();
                }
            }
            else
            {
                _connectionMode.SetOfflineMode();
            }

            System.Diagnostics.Debug.WriteLine("[ARTICULO PROXY] Usando Local Service");
            return await _localService.ObtenerArticulosPorNombre(desArt);
        }

        public async Task<ArticuloDTO> ObtenerArticuloPorCodigo(string codArt)
        {
            // ⬇️ VERIFICAR MODO PRIMERO
            if (!_connectionMode.IsOnlineMode)
            {
                System.Diagnostics.Debug.WriteLine("[ARTICULO PROXY] 🔴 Modo OFFLINE - Usando Local directo");
                return await _localService.ObtenerArticuloPorCodigo(codArt);
            }

            if (_connectivity.IsConnected())
            {
                try
                {
                    System.Diagnostics.Debug.WriteLine("[ARTICULO PROXY] 🟢 Modo ONLINE - Intentando API");
                    return await _apiService.ObtenerArticuloPorCodigo(codArt);
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"[ARTICULO PROXY] ❌ Error API: {ex.Message}");
                    _connectionMode.SetOfflineMode();
                }
            }
            else
            {
                _connectionMode.SetOfflineMode();
            }

            System.Diagnostics.Debug.WriteLine("[ARTICULO PROXY] Usando Local Service");
            return await _localService.ObtenerArticuloPorCodigo(codArt);
        }
    }
}