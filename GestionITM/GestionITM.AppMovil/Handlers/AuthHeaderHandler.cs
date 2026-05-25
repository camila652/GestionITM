using System;
using System.Collections.Generic;
using System.Text;
using System.Net.Http.Headers;
using Microsoft.Maui.Storage;

namespace GestionITM.AppMovil.Handlers
{
    public class AuthHeaderHandler : DelegatingHandler
    {
        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            // Recupera el token guardado en el SecureStorage del celular
            var token = await SecureStorage.Default.GetAsync("auth_token");

            if (!string.IsNullOrEmpty(token))
            {
                // Lo inyecta automáticamente en la cabecera del mensaje HTTP
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            }

            return await base.SendAsync(request, cancellationToken);
        }
    }
}
