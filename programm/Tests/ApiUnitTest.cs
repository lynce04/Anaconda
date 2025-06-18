using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Conda_AI.Service.ApiService;

namespace Conda_AI.Tests
{
    public class ApiUnitTest
    {
        [Fact]
        public void ParseJsonFields_ReturnsExpectedValues()
        {
            var service = new OllamaService();
            string json = @"{
                ""intent"": ""book hotel"",
                ""location"": ""Paris"",
                ""date"": ""2025-07-12""
            }";


            var (intent, location, date) = service.ParseJsonFields(json);

            // Assert
            Assert.Equal("book hotel", intent);
            Assert.Equal("Paris", location);
            Assert.Equal("2025-07-12", date);
        }
    }
}
