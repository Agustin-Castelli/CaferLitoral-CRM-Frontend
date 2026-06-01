using Core.DTOs;
using Core.Interfaces;
using Infrastructure.Api;
using Infrastructure.Local;
using System.Net;

namespace MobileApp.Services
{
    public class BonificacionProxyService : IBonificacionService
    {
        private readonly BonificacionApiService _apiService;
        private readonly BonificacionLocalService _localService;
        private readonly IConnectivityService _connectivity;
        private readonly IConnectionModeService _connectionMode; // ⬅️ NUEVO

        public BonificacionProxyService(
            BonificacionApiService apiService,
            BonificacionLocalService localService,
            IConnectivityService connectivity,
            IConnectionModeService connectionMode) // ⬅️ NUEVO
        {
            _apiService = apiService ?? throw new ArgumentNullException(nameof(apiService));
            _localService = localService ?? throw new ArgumentNullException(nameof(localService));
            _connectivity = connectivity ?? throw new ArgumentNullException(nameof(connectivity));
            _connectionMode = connectionMode; // ⬅️ NUEVO
        }

        public async Task<IEnumerable<ArticuloConBonificacionDTO>> ObtenerArticulosConBonificacionAsync(int codCli)
        {
            // ⬇️ VERIFICAR MODO PRIMERO
            if (!_connectionMode.IsOnlineMode)
            {
                System.Diagnostics.Debug.WriteLine($"[BONIF PROXY] 🔴 Modo OFFLINE - Usando Local directo");
                return await _localService.ObtenerArticulosConBonificacionAsync(codCli);
            }

            if (_connectivity.IsConnected())
            {
                try
                {
                    System.Diagnostics.Debug.WriteLine($"[BONIF PROXY] 🟢 Modo ONLINE - Intentando API para cliente {codCli}");
                    var resultado = await _apiService.ObtenerArticulosConBonificacionAsync(codCli);
                    System.Diagnostics.Debug.WriteLine($"[BONIF PROXY] ✅ API exitosa");
                    return resultado;
                }
                catch (HttpRequestException ex)
                {
                    // ⬇️ SOLO cambiar a offline si NO es 404
                    if (ex.StatusCode != HttpStatusCode.NotFound)
                    {
                        System.Diagnostics.Debug.WriteLine($"[BONIF PROXY] ❌ Error de conexión: {ex.Message}");
                        _connectionMode.SetOfflineMode();
                    }
                    else
                    {
                        System.Diagnostics.Debug.WriteLine($"[BONIF PROXY] ⚠️ No encontrado (404) - Continuando en modo ONLINE");
                    }
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"[BONIF PROXY] ❌ Error inesperado: {ex.Message}");
                    _connectionMode.SetOfflineMode();
                }
            }
            else
            {
                _connectionMode.SetOfflineMode();
            }

            System.Diagnostics.Debug.WriteLine("[BONIF PROXY] → Usando Local Service");
            return await _localService.ObtenerArticulosConBonificacionAsync(codCli);
        }

        public async Task<decimal> ObtenerPorcentajeBonificacionAsync(int codCli, string codArt, decimal cantidad, decimal precioUnitario)
        {
            // ⬇️ VERIFICAR MODO PRIMERO
            if (!_connectionMode.IsOnlineMode)
            {
                System.Diagnostics.Debug.WriteLine($"[BONIF PROXY] 🔴 Modo OFFLINE - Usando Local directo para {codArt}");
                return await _localService.ObtenerPorcentajeBonificacionAsync(codCli, codArt, cantidad, precioUnitario);
            }

            if (_connectivity.IsConnected())
            {
                try
                {
                    System.Diagnostics.Debug.WriteLine($"[BONIF PROXY] 🟢 Modo ONLINE - Intentando API para {codArt}");
                    var resultado = await _apiService.ObtenerPorcentajeBonificacionAsync(codCli, codArt, cantidad, precioUnitario);
                    System.Diagnostics.Debug.WriteLine($"[BONIF PROXY] ✅ API exitosa: {resultado}%");
                    return resultado;
                }
                catch (HttpRequestException ex)
                {
                    // ⬇️ SOLO cambiar a offline si NO es 404
                    if (ex.StatusCode != HttpStatusCode.NotFound)
                    {
                        System.Diagnostics.Debug.WriteLine($"[BONIF PROXY] ❌ Error de conexión: {ex.Message}");
                        _connectionMode.SetOfflineMode();
                    }
                    else
                    {
                        System.Diagnostics.Debug.WriteLine($"[BONIF PROXY] ⚠️ 404 para {codArt} - Sin bonificación, continuando ONLINE");
                    }
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"[BONIF PROXY] ❌ Error inesperado: {ex.Message}");
                    _connectionMode.SetOfflineMode();
                }
            }
            else
            {
                _connectionMode.SetOfflineMode();
            }

            System.Diagnostics.Debug.WriteLine("[BONIF PROXY] → Usando Local Service");
            return await _localService.ObtenerPorcentajeBonificacionAsync(codCli, codArt, cantidad, precioUnitario);
        }

        public async Task<BonificacionDTO?> ObtenerBonificacionBaseAsync(int codCli, string codArt)
        {
            // ⬇️ VERIFICAR MODO PRIMERO
            if (!_connectionMode.IsOnlineMode)
            {
                System.Diagnostics.Debug.WriteLine($"[BONIF PROXY] 🔴 Modo OFFLINE - Usando Local directo para {codArt}");
                return await _localService.ObtenerBonificacionBaseAsync(codCli, codArt);
            }

            if (_connectivity.IsConnected())
            {
                try
                {
                    System.Diagnostics.Debug.WriteLine($"[BONIF PROXY] 🟢 Modo ONLINE - Intentando API base para {codArt}");
                    var resultado = await _apiService.ObtenerBonificacionBaseAsync(codCli, codArt);
                    System.Diagnostics.Debug.WriteLine($"[BONIF PROXY] ✅ API exitosa: {resultado?.PorcentajeBonificacion}%");
                    return resultado;
                }
                catch (HttpRequestException ex)
                {
                    // ⬇️ SOLO cambiar a offline si NO es 404
                    if (ex.StatusCode != HttpStatusCode.NotFound)
                    {
                        System.Diagnostics.Debug.WriteLine($"[BONIF PROXY] ❌ Error de conexión: {ex.Message}");
                        _connectionMode.SetOfflineMode();
                    }
                    else
                    {
                        System.Diagnostics.Debug.WriteLine($"[BONIF PROXY] ⚠️ 404 para {codArt} - Sin bonificación, continuando ONLINE");
                        // Devolver null directamente sin cambiar modo
                        return null;
                    }
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"[BONIF PROXY] ❌ Error inesperado: {ex.Message}");
                    _connectionMode.SetOfflineMode();
                }
            }
            else
            {
                _connectionMode.SetOfflineMode();
            }

            System.Diagnostics.Debug.WriteLine($"[BONIF PROXY] → Usando Local Service para {codArt}");
            return await _localService.ObtenerBonificacionBaseAsync(codCli, codArt);
        }
    }
}