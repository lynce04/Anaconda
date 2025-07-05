using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Conda_AI.Service.ApiService
{
    public class ApiResponse
    {
           
       public string? Model { get; set; }
        public DateTime created_at { get; set; }
        
        public ApiMessage message { get; set; }
        public bool done { get; set; }


    }
}
