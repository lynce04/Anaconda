using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Conda_AI.Service.ApiService
{
    public class ApiResponse
    {
        public string response { get; set; } = string.Empty;       // Main content 
        public string? Model { get; set; }

        public string? Intent { get; set; }

        public string? Location { get; set; }

        public string ? Date { get; set; }
        public DateTime? CreatedAt { get; set; }


        public string? ErrorMessage { get; set; }

        public bool Success { get; set; } = true;


    }
}
