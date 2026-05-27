
using System.Globalization;
using Microsoft.Playwright;
using Microsoft.Playwright.NUnit;
using UITests.Pages;
using UITests.Utilities;

namespace UITests.Tests
{
    public class GalleryTests : BaseTest
    {

        [Test]
        public async Task Verify_Page_Loads()
        {
            await page.WaitForLoadStateAsync(LoadState.DOMContentLoaded);
            Assert.IsTrue(await page.TitleAsync() != null);
        }

        [Test]
        public async Task Verify_Search_Functionality()
        {
            var gallery = new GalleryPage(page);
            await gallery.Search("book");
            await VerifyImageDisplayed("Book");
        }

        [Test]
        public async Task Verify_Filter_Functionality()
        {
            var gallery = new GalleryPage(page);
            await gallery.SelectFilter("book");
           await VerifyImageDisplayed("Book");
        }

        [Test]
        public async Task Verify_Add_Image_Button()
        {
            var gallery = new GalleryPage(page);
            await gallery.ClickAddImage();
            var modalTitle = page.GetByText("Submit an Image").First;
            await modalTitle.WaitForAsync();
            Assert.IsTrue(await modalTitle.IsVisibleAsync(), "Add Image form did not open");
        }


        [Test]
        public async Task Verify_User_Can_Add_Image()
        {
            var gallery = new GalleryPage(page);
            string title = "Test Image";
            string url = "https://picsum.photos/200";
            string keywords = "test,automation";
            string date = "05/01/2020";

            await gallery.AddImage(title, url, keywords, date);

            var addedItem = page.Locator(".MuiImageListItemBar-title", new()
            {
                HasText = title
            });

            await addedItem.First.WaitForAsync();

            int count = await addedItem.CountAsync();

            Assert.IsTrue(count > 0, "New image was not added successfully");
        }

        [Test]
        public async Task Verify_Cancel_Button_Closes_Form()
        {
            var gallery = new GalleryPage(page);
            await gallery.ClickAddImage();

            var cancelButton = page.GetByRole(AriaRole.Button, new() { Name = "Cancel" });
            await cancelButton.ClickAsync();

            var dialog = page.GetByRole(AriaRole.Dialog);
            Assert.IsFalse(await dialog.IsVisibleAsync(), "Modal did not close after clicking Cancel");
        }


        [Test]
        public async Task Verify_Add_Image_Has_Default_TodaysDate()
        {
            var gallery = new GalleryPage(page);

            await gallery.ClickAddImage();

            var modal = page.Locator(".MuiDialog-paper");

            var dateInput = page.GetByRole(AriaRole.Textbox, new() { Name = "Date" });

            await dateInput.WaitForAsync();

            string actualDate = await dateInput.InputValueAsync();

            string expectedDate = DateTime.Now.ToString("MM/dd/yyyy", CultureInfo.InvariantCulture);

            Assert.AreEqual(expectedDate, actualDate, $"Expected date {expectedDate}, but found {actualDate}");
        }

        public async Task VerifyImageDisplayed(string name)
        {
            var titles = page.Locator(".MuiImageListItemBar-title");

            int count = await titles.CountAsync();

            Assert.That(count, Is.GreaterThan(0), "No results found after search");

            string expected = name.ToLower();

            for (int i = 0; i < count; i++)
            {
                string titleText = (await titles.Nth(i).InnerTextAsync()).ToLower();

                Assert.IsTrue(titleText.Contains(expected), $"Unexpected item found: {titleText}");
            }
        }


        [Test]
        public async Task Verify_Filter_By_Date()
        {
            var gallery = new GalleryPage(page);

            await gallery.ApplyDateFilter("05/01/2020", "05/21/2021");

            await VerifyImageDisplayed("Book");
        }


    }
}
