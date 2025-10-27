using Microsoft.Playwright;
using Microsoft.Playwright.NUnit;
using NUnit.Framework;

namespace NunitTest_
{
    public class NUnitPlayWright : PageTest

    {
        [SetUp]
        public async Task SetupAsync()
        {
            await Page.GotoAsync(url: "http://www.eaapp.somee.com");
        }

        [Test]
        public async Task Test1()
        {
            //using var playwright = await Playwright.CreateAsync();

            ////Browser
            //await using var browser = await playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
            //{
            //    Headless = false
            //});


            ////Page
            //var page = await browser.NewPageAsync();


            await Page.ClickAsync(selector: "text=Login");
           

            await Page.FillAsync(selector: "#UserName", value: "admin");
            await Page.FillAsync(selector: "#Password", value: "password");

            await Page.ClickAsync(selector: "text=Log in");

            await Expect(Page.Locator(selector: "text='Employee Details'")).ToBeVisibleAsync();

            var isExist = await Page.Locator(selector: "text='Employee Details'").IsVisibleAsync(); 
            Assert.IsTrue(isExist); 


        }
    }
}