using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Projeto_Final_Frontend.Models;
using System.Text.Json;
using System.Net.Http.Headers;

namespace Projeto_Final_Frontend.Models
{
    public class ResponsavelViewModel
    {
        public int Id { get; set; }
        public string Username { get; set; } = string.Empty;
        public string PasswordString { get; set; } = string.Empty;
        public byte[]? Foto { get; set; }
        public string Perfil { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Token { get; set; } = string.Empty;
        public DateTime? DataAcesso { get; set; }

    }
}