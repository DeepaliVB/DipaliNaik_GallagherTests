using ApiTests.Clients;
using ApiTests.Models;
using UITests.Pages;
using UITests.Utilities;


namespace IntegrationTests
{
    [TestFixture]
    public class ImageIntegrationTests : BaseTest
    {
        private ImageApiClient client;


        [SetUp]
        public async Task TestSetup()
        {
            client = new ImageApiClient(request);
        }


        [Test]
        public async Task Verify_Image_Added_Via_UI_Is_Present_In_API()
        {
            var gallery = new GalleryPage(page);

            string title = "UI_API_Integration_Test";
            string url = "https://picsum.photos/200";
            string keywords = "integration";
            string date = "05/26/2026";

            //UI
            await gallery.AddImage(title, url, keywords, date);

            //API
            var response = await client.GetImages();
            Assert.IsTrue(response.Ok);

            var images = await response.JsonAsync<List<ImageResponse>>();
            Assert.That(images, Is.Not.Null);
            var addedImage = images!.FirstOrDefault(i => i.Title == title);

            Assert.IsNotNull(addedImage, "Image added via UI is not present in API response");

            Assert.AreEqual(title, addedImage.Title);
        }
    }
}
