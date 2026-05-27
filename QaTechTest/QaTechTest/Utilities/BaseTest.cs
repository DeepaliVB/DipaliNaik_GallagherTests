using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Playwright;

namespace UITests.Utilities
{
    public class BaseTest
    {
        protected IPlaywright playwright;
        protected IBrowser browser;
        protected IPage page;
        protected IAPIRequestContext request;

        [SetUp]
        public async Task Setup()
        {
            playwright = await Playwright.CreateAsync();

            request = await playwright.APIRequest.NewContextAsync(new()
            {
                BaseURL = "http://localhost:3000"
            });

            browser = await playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
            {
                Headless = false
            });

            var context = await browser.NewContextAsync();
            page = await context.NewPageAsync();

            await page.GotoAsync("http://localhost:3000/");
        }

        [TearDown]
        public async Task TearDown()
        {
            await browser.CloseAsync();
            playwright.Dispose();
        }
    }
}
