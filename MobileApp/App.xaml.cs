using Core.Interfaces;
using MobileApp.Services;

namespace MobileApp
{
    public partial class App : Application
    {
        private readonly SyncManager _syncManager;
        private readonly CrearPedidoSyncService _crearPedidoSync;
        private bool _syncCompleted = false;
        private readonly ITokenStorageService _tokenStorage;
        private readonly IConnectivityService _connectivity;

        public App(SyncManager syncManager, CrearPedidoSyncService crearPedidoSync, ITokenStorageService tokenStorage, IConnectivityService connectivity)
        {
            InitializeComponent();
            _syncManager = syncManager;
            _crearPedidoSync = crearPedidoSync;
            _tokenStorage = tokenStorage;
            _connectivity = connectivity;
            MainPage = new MainPage();
        }

        protected override async void OnStart()
        {
            base.OnStart();

            // ⬇️ NO sincronizar aquí - usuario aún no está logueado
            System.Diagnostics.Debug.WriteLine("[APP] 🚀 App iniciada - Esperando login del usuario");


            // AQUI ABAJO ESTARÍA TODA LA SINCRONIZACION SIN JWT

            //if (_syncCompleted) return; // Ya sincronizó

            //try
            //{
            //    System.Diagnostics.Debug.WriteLine("[APP] 🚀 Iniciando sincronización...");

            //    // 1. Sincronizar artículos y pedidos desde SQL Server hacia SQLite
            //    await _syncManager.RunAllAsync();
            //    System.Diagnostics.Debug.WriteLine("[APP] ✅ Artículos y pedidos sincronizados");

            //    // 2. Enviar pedidos pendientes desde SQLite hacia SQL Server
            //    await _crearPedidoSync.SyncPedidosPendientesAsync();
            //    System.Diagnostics.Debug.WriteLine("[APP] ✅ Pedidos pendientes enviados");

            //    _syncCompleted = true;
            //}
            //catch (Exception ex)
            //{
            //    System.Diagnostics.Debug.WriteLine($"[APP] ❌ Error en sincronización: {ex.Message}");
            //}
        }

        protected override void OnSleep()
        {
            base.OnSleep();
            // Resetear el flag para que sincronice cuando vuelvas a abrir la app
            //_syncCompleted = false;
            System.Diagnostics.Debug.WriteLine("[APP] 💤 App suspendida");
        }

        protected override void OnResume()
        {
            base.OnResume();
            System.Diagnostics.Debug.WriteLine("[APP] 👋 App resumida");
        }


        // ⬇️ NUEVO: Método público para sincronizar (llamado desde Login)
        public async Task PerformInitialSyncAsync()
        {
            try
            {
                System.Diagnostics.Debug.WriteLine("[APP] 🔄 Iniciando sincronización post-login...");

                // 1. Verificar conectividad
                if (!_connectivity.IsConnected())
                {
                    System.Diagnostics.Debug.WriteLine("[APP] ⚠️ Sin conexión - Trabajando offline");
                    return;
                }

                // 2. Verificar token
                var hasToken = await _tokenStorage.HasTokenAsync();
                if (!hasToken)
                {
                    System.Diagnostics.Debug.WriteLine("[APP] ⚠️ Sin token - Login offline");
                    return;
                }

                System.Diagnostics.Debug.WriteLine("[APP] ✅ Token disponible - Sincronizando...");

                // 3. Sincronizar datos desde servidor
                var downloadSuccess = await _syncManager.RunAllAsync();

                if (downloadSuccess)
                {
                    System.Diagnostics.Debug.WriteLine("[APP] ✅ Descarga completada");
                }

                // 4. Subir pedidos pendientes
                await _crearPedidoSync.SyncPedidosPendientesAsync();
                System.Diagnostics.Debug.WriteLine("[APP] ✅ Pedidos pendientes enviados");

                System.Diagnostics.Debug.WriteLine("[APP] 🎉 Sincronización completa");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[APP] ❌ Error en sync: {ex.Message}");
            }
        }
    }
}

