using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MobileApp.Services
{
    public interface ITokenStorageService
    {
        Task<string?> GetTokenAsync();
        Task SetTokenAsync(string token);
        Task ClearTokenAsync();
        Task<bool> HasTokenAsync();
    }

    public class TokenStorageService : ITokenStorageService
    {
        private const string TOKEN_KEY = "jwt_token";
        private const string STORAGE_METHOD_KEY = "token_storage_method";

        // 🔥 ENUM para saber qué método funcionó
        private enum StorageMethod
        {
            Unknown,
            SecureStorage,
            Preferences
        }

        public async Task<string?> GetTokenAsync()
        {
            try
            {
                System.Diagnostics.Debug.WriteLine("[TOKEN] 🔍 Intentando recuperar token...");

                // Intentar SecureStorage primero
                try
                {
                    var token = await SecureStorage.Default.GetAsync(TOKEN_KEY);
                    if (!string.IsNullOrEmpty(token))
                    {
                        System.Diagnostics.Debug.WriteLine($"[TOKEN] ✅ Token desde SecureStorage (length: {token.Length})");
                        return token;
                    }
                }
                catch (Exception secEx)
                {
                    System.Diagnostics.Debug.WriteLine($"[TOKEN] ⚠️ SecureStorage.GetAsync falló: {secEx.Message}");
                }

                // Fallback a Preferences
                var prefToken = Preferences.Default.Get(TOKEN_KEY, string.Empty);
                if (!string.IsNullOrEmpty(prefToken))
                {
                    System.Diagnostics.Debug.WriteLine($"[TOKEN] ✅ Token desde Preferences (length: {prefToken.Length})");
                    return prefToken;
                }

                System.Diagnostics.Debug.WriteLine("[TOKEN] ❌ No hay token en ningún storage");
                return null;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[TOKEN] ❌ ERROR crítico: {ex.Message}");
                return null;
            }
        }

        public async Task SetTokenAsync(string token)
        {
            if (string.IsNullOrEmpty(token))
            {
                System.Diagnostics.Debug.WriteLine("[TOKEN] ⚠️ Token vacío - no se guardará");
                return;
            }

            System.Diagnostics.Debug.WriteLine($"[TOKEN] 💾 Guardando token (length: {token.Length})...");

            var savedSuccessfully = false;
            var usedMethod = StorageMethod.Unknown;

            // 🔥 INTENTAR SecureStorage PRIMERO
            try
            {
                System.Diagnostics.Debug.WriteLine("[TOKEN] Probando SecureStorage...");
                await SecureStorage.Default.SetAsync(TOKEN_KEY, token);
                await Task.Delay(100); // Pausa para asegurar escritura

                var verification = await SecureStorage.Default.GetAsync(TOKEN_KEY);
                if (!string.IsNullOrEmpty(verification) && verification == token)
                {
                    System.Diagnostics.Debug.WriteLine("[TOKEN] ✅✅✅ SecureStorage FUNCIONÓ");
                    savedSuccessfully = true;
                    usedMethod = StorageMethod.SecureStorage;
                }
                else
                {
                    System.Diagnostics.Debug.WriteLine("[TOKEN] ⚠️ SecureStorage no verificó correctamente");
                }
            }
            catch (Exception secEx)
            {
                System.Diagnostics.Debug.WriteLine($"[TOKEN] ⚠️ SecureStorage falló: {secEx.Message}");
            }

            // 🔥 FALLBACK A PREFERENCES SI FALLA
            if (!savedSuccessfully)
            {
                try
                {
                    System.Diagnostics.Debug.WriteLine("[TOKEN] Usando Preferences como fallback...");
                    Preferences.Default.Set(TOKEN_KEY, token);

                    var verification = Preferences.Default.Get(TOKEN_KEY, string.Empty);
                    if (!string.IsNullOrEmpty(verification) && verification == token)
                    {
                        System.Diagnostics.Debug.WriteLine("[TOKEN] ✅✅✅ Preferences FUNCIONÓ");
                        savedSuccessfully = true;
                        usedMethod = StorageMethod.Preferences;
                    }
                }
                catch (Exception prefEx)
                {
                    System.Diagnostics.Debug.WriteLine($"[TOKEN] ❌ Preferences también falló: {prefEx.Message}");
                }
            }

            // Guardar método que funcionó
            if (savedSuccessfully)
            {
                Preferences.Default.Set(STORAGE_METHOD_KEY, usedMethod.ToString());
                System.Diagnostics.Debug.WriteLine($"[TOKEN] ✅ Token guardado usando: {usedMethod}");
            }
            else
            {
                System.Diagnostics.Debug.WriteLine("[TOKEN] ❌❌❌ FALLO TOTAL - No se pudo guardar el token");
                throw new Exception("No se pudo guardar el token en ningún storage");
            }
        }

        public async Task ClearTokenAsync()
        {
            try
            {
                System.Diagnostics.Debug.WriteLine("[TOKEN] 🗑️ Limpiando token de todos los storages...");

                // Limpiar de ambos
                try { SecureStorage.Default.Remove(TOKEN_KEY); } catch { }
                try { Preferences.Default.Remove(TOKEN_KEY); } catch { }
                try { Preferences.Default.Remove(STORAGE_METHOD_KEY); } catch { }

                System.Diagnostics.Debug.WriteLine("[TOKEN] ✅ Token eliminado");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[TOKEN] Error limpiando: {ex.Message}");
            }
        }

        public async Task<bool> HasTokenAsync()
        {
            var token = await GetTokenAsync();
            return !string.IsNullOrEmpty(token);
        }
    }
}