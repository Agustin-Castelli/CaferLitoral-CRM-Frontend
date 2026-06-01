using System.Net;
using System.Net.Http.Headers;

namespace MobileApp.Services
{
    public class AuthenticationDelegatingHandler : DelegatingHandler
    {
        private readonly ITokenStorageService _tokenStorage;

        public AuthenticationDelegatingHandler(ITokenStorageService tokenStorage)
        {
            _tokenStorage = tokenStorage;
            // ✅ NO establecer InnerHandler aquí
            // El framework lo establece automáticamente
        }

        protected override async Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            // Obtener token del storage
            var token = await _tokenStorage.GetTokenAsync();

            // Si hay token, agregarlo al header
            if (!string.IsNullOrEmpty(token))
            {
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
                System.Diagnostics.Debug.WriteLine($"[AUTH] Token agregado a petición: {request.RequestUri}");
            }
            else
            {
                System.Diagnostics.Debug.WriteLine($"[AUTH] Sin token para petición: {request.RequestUri}");
            }

            // Hacer la petición
            var response = await base.SendAsync(request, cancellationToken);

            // Si es 401 Unauthorized, el token expiró
            if (response.StatusCode == HttpStatusCode.Unauthorized)
            {
                System.Diagnostics.Debug.WriteLine("[AUTH] ⚠️ Token expirado o inválido (401)");

                // Limpiar token expirado
                await _tokenStorage.ClearTokenAsync();
            }

            return response;
        }
    }
}