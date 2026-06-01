using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MobileApp.Services
{
    public interface IConnectionModeService
    {
        bool IsOnlineMode { get; }
        void SetOnlineMode(bool isOnline);
        void SetOfflineMode();
    }

    public class ConnectionModeService : IConnectionModeService
    {
        private bool _isOnlineMode = false;

        public bool IsOnlineMode => _isOnlineMode;

        public void SetOnlineMode(bool isOnline)
        {
            _isOnlineMode = isOnline;
            System.Diagnostics.Debug.WriteLine($"[CONNECTION MODE] Modo establecido: {(isOnline ? "ONLINE" : "OFFLINE")}");
        }

        public void SetOfflineMode()
        {
            _isOnlineMode = false;
            System.Diagnostics.Debug.WriteLine("[CONNECTION MODE] Modo forzado a OFFLINE");
        }
    }
}
