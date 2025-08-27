using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Net.Http;
using System.Threading.Tasks;

namespace ExternalServiceTests
{
    [TestClass]
    public class ServiceTests
    {
        private static readonly HttpClient _client = new()
        {
            BaseAddress = new System.Uri("http://localhost:5000/") // default Kestrel port
        };

        [TestMethod]
        public async Task Ping_ShouldReturnPong()
        {
            var response = await _client.GetAsync("service/ping");
            response.EnsureSuccessStatusCode();

            string content = await response.Content.ReadAsStringAsync();
            Assert.IsTrue(content.Contains("pong"), "Response did not contain pong");
        }
    }
}
