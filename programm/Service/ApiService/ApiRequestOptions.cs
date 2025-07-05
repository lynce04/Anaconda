using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Conda_AI.Service.ApiService
{

    public class ApiRequestOptions
    {
        public string? Apikey { get; set; }

        public string format = "json";

        public Dictionary<string, object> ExtraOptions { get; set; }
    }
}
