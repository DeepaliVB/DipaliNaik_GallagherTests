using ApiTests.Models;
using Microsoft.Playwright;

namespace ApiTests.ApiTests
{
    public class ImageApiTests
    {
        private IPlaywright playwright;
        private IAPIRequestContext request;

        [SetUp]
        public async Task Setup()
        {
            playwright = await Playwright.CreateAsync();

            request = await playwright.APIRequest.NewContextAsync(new()
            {
                BaseURL = "http://localhost:3000/"
            });
        }

        [TearDown]
        public async Task TearDown()
        {
            await request.DisposeAsync();
            playwright.Dispose();
        }

        [Test]
        public async Task Verify_Get_All_Images_API()
        {
            var response = await request.GetAsync("api/images");

            Assert.IsTrue(response.Ok);

            var images = await response.JsonAsync<List<ImageResponse>>();

            Assert.IsNotNull(images);
            Assert.IsTrue(images.Count > 0, "No images returned");
        }
    }
}
