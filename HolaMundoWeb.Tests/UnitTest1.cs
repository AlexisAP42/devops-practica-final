using Xunit;
using HolaMundoWeb;

namespace HolaMundoWeb.Tests
{
    public class GreetingServiceTests
    {
        [Fact]
        public void GetHtml_DeberiaContenerNombreYMatricula()
        {
            // Preparamos el servicio
            var service = new GreetingService();

            // Ejecutamos el metodo
            var result = service.GetHtml();

            // Verificamos que el HTML contenga el texto que pedimos
            Assert.Contains("Alexis Araujo", result);
            Assert.Contains("20241120", result);
            Assert.Contains("Este es mi proyecto de final de cuatrimestre!", result);
        }
    }
}