using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Conda_AI.Service.ApiService
{
   public class OllamaRawResponse
    {
        public string response { get; set; } = string.Empty;
        public bool Done { get; set; }
        public string? Model { get; set; }
        public string? CreatedAt { get; set; }
    }
}
