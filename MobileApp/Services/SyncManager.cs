using Core.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace MobileApp.Services
{
    public class SyncManager
    {
        private readonly ArticuloSyncService _articuloSync;
        private readonly PedidoSyncService _pedidoSync;
        private readonly BocEntSyncService _bocEntSync;
        private readonly BonArtCliSyncService _bonArtCliSync;
        private readonly BonClaDetSyncService _bonClaDetSync;
        private readonly IConnectivityService _connectivity;
        private readonly ITokenStorageService _tokenStorage;
        

        public SyncManager(ArticuloSyncService articuloSync,
                           PedidoSyncService pedidoSync,
                           BocEntSyncService bocEntSync,
                           BonArtCliSyncService bonArtCliSync,
                           BonClaDetSyncService bonClaDetSync,
                           IConnectivityService connectivity,
                           ITokenStorageService tokenStorage
                           )
        {
            _articuloSync = articuloSync;
            _pedidoSync = pedidoSync;
            _bocEntSync = bocEntSync;
            _bonArtCliSync = bonArtCliSync;
            _bonClaDetSync = bonClaDetSync;
            _connectivity = connectivity;
            _tokenStorage = tokenStorage;
        }

        public async Task<bool> RunAllAsync(CancellationToken ct = default)
        {
            // Verificar conectividad
            if (!_connectivity.IsConnected())
            {
                System.Diagnostics.Debug.WriteLine("[SYNC] ⚠️ Sin conexión");
                return false; // ⬅️ Retorna bool
            }

            // Verificar token
            var hasToken = await _tokenStorage.HasTokenAsync();

            if (!hasToken)
            {
                System.Diagnostics.Debug.WriteLine("[SYNC] ⚠️ Sin token");
                return false; // ⬅️ Retorna bool
            }

            System.Diagnostics.Debug.WriteLine("[SYNC] ✅ Token disponible - Iniciando sincronización...");

            try
            {
                await _articuloSync.SyncAsync(ct);
                await _pedidoSync.SyncAsync(ct);
                await _bocEntSync.SyncAsync(ct);
                await _bonArtCliSync.SyncAsync(ct);
                await _bonClaDetSync.SyncAsync(ct);

                System.Diagnostics.Debug.WriteLine("[SYNC] ✅ Completada");
                return true; // ⬅️ Éxito
            }
            catch (HttpRequestException ex)
            {
                if (ex.StatusCode == HttpStatusCode.Unauthorized)
                {
                    System.Diagnostics.Debug.WriteLine("[SYNC] ❌ Token expirado o inválido (401)");
                    await _tokenStorage.ClearTokenAsync();
                }
                else
                {
                    System.Diagnostics.Debug.WriteLine($"[SYNC] ❌ Error de red: {ex.Message}");
                }

                return false;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[SYNC] ❌ Error inesperado: {ex.Message}");
                return false; // ⬅️ Falló
            }

            //await _articuloSync.SyncAsync(ct);
            //await _pedidoSync.SyncAsync(ct);
            //await _bocEntSync.SyncAsync(ct);
            //await _bonArtCliSync.SyncAsync(ct);
            //await _bonClaDetSync.SyncAsync(ct);
        }
    }

}
