using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Projeto_Final_Frontend.Models;
using System.Text.Json;
using System.Net.Http.Headers;

namespace Projeto_Final_Frontend.Services
{
    public class ResponsavelService
    {
        private readonly HttpClient _http;

        public ResponsavelService(HttpClient http)
        {
            _http = http;
        }

        public async Task<List<ResponsavelViewModel>> GetAllAsync(string token)
        {
            _http.DefaultRequestHeaders.Authorization = 
                new AuthenticationHeaderValue("Bearer", token);

            var response = await _http.GetAsync("responsaveis/GetAll");
            var responseContent = await response.Content.ReadAsStringAsync();
            List<ResponsavelViewModel> lista = new List<ResponsavelViewModel>();

            if (response.IsSuccessStatusCode)
            {
                lista = JsonSerializer
                    .Deserialize<List<ResponsavelViewModel>>(responseContent, JsonSerializerOptions.Web);
                    return lista;
            }
            else
            {
                throw new Exception(responseContent);
            }
        }
    }
}