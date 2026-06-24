using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Text.Json;
using System.Threading.Tasks;
using Projeto_Final_Frontend.Models;

namespace Projeto_Final_Frontend.Services
{
    public class UsuarioServices
    {
        private readonly HttpClient _http;

        public UsuarioServices(HttpClient http)
        {
            _http = http;
        }

        public async Task<ResponsavelViewModel> AutenticarAsync(ResponsavelViewModel usuario)
        {
            var content = new StringContent(JsonSerializer.Serialize(usuario));
            content.Headers.ContentType = new MediaTypeHeaderValue("application/json");

            var response = await _http.PostAsync("responsavel/autenticar", content);
            var responseContent = await response.Content.ReadAsStringAsync();

            if (response.IsSuccessStatusCode)
            {
                usuario = JsonSerializer
                    .Deserialize<ResponsavelViewModel>(responseContent, JsonSerializerOptions.Web);
                    return usuario;
            }
            else
            {
                throw new Exception(responseContent);
            }
        }

        public async Task<ResponsavelViewModel> RegistrarAsync(ResponsavelViewModel usuario)
        {
            var content = new StringContent(JsonSerializer.Serialize(usuario));
            content.Headers.ContentType = new MediaTypeHeaderValue("application/json");

            var response = await _http.PostAsync("responsavel/registrar", content);
            var responseContent = await response.Content.ReadAsStringAsync();

            if (response.IsSuccessStatusCode)
            {
                usuario.Id = Convert.ToInt32(responseContent);
                return usuario;
            }
            else
            {
                throw new Exception(responseContent);
            }
        }

    }
}