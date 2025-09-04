using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.VisualStudio.TestPlatform.TestHost;
using POS.Application.Interfaces;
using POS.Utilities.Static;
using POS.Application.Dtos.Request;

namespace POS.Test.Category
{
    [TestClass]
    public class CategoryApplicationTest
    {
        private static WebApplicationFactory<Program>? _Factrory = null;  //Para el Programa se debe en la API habilitar una clase public partial para accesar y no de error al test.
        private static IServiceScopeFactory? _scopeFactory = null;

        [ClassInitialize]
        public static void Initialize(TestContext _testContext)
        {
            _Factrory = new CustomWebApplicationFactory();
            _scopeFactory = _Factrory.Services.GetService<IServiceScopeFactory>();
        }

        [TestMethod]
        public async Task RegisterCategory_WhenSendingNullValueEmpty_ValidationErrors()
        {
            using var scope = _scopeFactory?.CreateScope();
            var context = scope?.ServiceProvider.GetService<ICategoryApplication>();

            //Arrage
            var name = "";
            var description = "";
            var state = 1;
            var expected = ReplyMessages.MESSAGE_VALIDATE;

            //Act
            var result = await context!.RegisterCategory(new CategoryResquestDto()
            {
                Name = name,
                Description = description,
                State = state,
            });
            var current = result.Message;

            //Assert
            Assert.AreEqual(expected, current);

        }

        [TestMethod]
        public async Task RegisterCategory_WhenSendingCorrectValues_RegisterSuccessfully()
        {
            using var scope = _scopeFactory?.CreateScope();
            var context = scope?.ServiceProvider.GetService<ICategoryApplication>();

            //Arrage
            var name = "Nuevo registro";
            var description = "Nueva descripcion";
            var state = 1;
            var expected = ReplyMessages.MESSAGE_SAVE;

            //Act
            var result = await context!.RegisterCategory(new CategoryResquestDto()
            {
                Name = name,
                Description = description,
                State = state,
            });
            var current = result.Message;

            //Assert
            Assert.AreEqual(expected, current);
        }
    }
}
