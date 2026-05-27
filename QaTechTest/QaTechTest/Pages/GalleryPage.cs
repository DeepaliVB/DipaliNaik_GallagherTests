using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using Microsoft.Playwright;

namespace UITests.Pages
{
    public class GalleryPage
    {
        private readonly IPage page;

        public GalleryPage(IPage page)
        {
            this.page = page;
        }

        // Locators
        private ILocator AddImageButton => page.GetByText("ADD IMAGE");
        private ILocator SearchBox => page.GetByPlaceholder("Search");
        private ILocator FilterDropdown => page.Locator("select");
        private ILocator TitleInput => page.GetByPlaceholder("Title");
        private ILocator UrlInput => page.GetByPlaceholder("Url");
        private ILocator KeywordsInput => page.GetByLabel("Keywords");
        private ILocator DateInput => page.Locator("MM/DD/YYYY");

        private ILocator SubmitButton => page.GetByRole(AriaRole.Button, new() { Name = "Submit" });


        private ILocator CancelButton => page.GetByText("CANCEL");

        public async Task AddImage(string title, string url, string keywords, string dateInput)
        {
            await AddImageButton.ClickAsync();
            await TitleInput.WaitForAsync();

            await TitleInput.FillAsync(title);
            await UrlInput.FillAsync(url);
            await KeywordsInput.FillAsync(keywords);

            await SubmitButton.ClickAsync();
        }

        public async Task ClickAddImage()
        {
            await AddImageButton.ClickAsync();
        }

        public async Task Search(string text)
        {
            await SearchBox.FillAsync(text);
        }

        public async Task SelectFilter(string value)
        {
            await page.GetByRole(AriaRole.Combobox).ClickAsync();

            var option = page.GetByRole(AriaRole.Option, new() { Name = value });

            await option.WaitForAsync();
            await option.ClickAsync();

            await page.ClickAsync("body");
        }

        public async Task ApplyDateFilter(string start, string end)
        {    
            var startDate = DateInput.Nth(0);
            var endDate = DateInput.Nth(1);

            await startDate.ClickAsync();
            await startDate.FillAsync(start);

            await endDate.ClickAsync();
            await endDate.FillAsync(end);

            await page.ClickAsync("body");
        }
    }
}
