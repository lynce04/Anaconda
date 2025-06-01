using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Conda_AI
{
   public class OllamaRawResponse
    {
        public string Response { get; set; } = string.Empty;
        public bool Done { get; set; }
        public string? Model { get; set; }
        public string? CreatedAt { get; set; }
    }
}
