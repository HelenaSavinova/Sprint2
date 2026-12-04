using Microsoft.Playwright;
using Microsoft.Playwright.Xunit;
using Xunit;

public class BrowserTests : PageTest
{
    [Fact]
    public async Task OpenExampleWebsite()
    {
        await Page.GotoAsync("https://example.com");

        //await Task.Delay(5000);

        await Expect(Page).ToHaveTitleAsync("Example Domain");
    }
}

public class WebFormTests : PageTest
{
    [Fact]
    public async Task OpenExampleWebsite()
    {
        //Navigate the browser to the practice form.
        await Page.GotoAsync("https://www.selenium.dev/selenium/web/web-form.html");

        //Find the field associated with the label Text input.
        var testInput = Page.GetByLabel("Text input");

        //Enter the specified text into the field.
        await testInput.FillAsync("Playwright");

        //Find the button whose accessible name is Submit.
        var submitButton = Page.GetByRole(AriaRole.Button, new() { Name = "Submit" });

        //Click the button.
        await submitButton.ClickAsync();

        //Check that the current page URL contains submitted-form.html.
        Assert.Contains("submitted-form.html", Page.Url);
    }

    async Task<IBrowser> SetupBrowser()
    {
        return await Playwright.Chromium.LaunchAsync(
            new BrowserTypeLaunchOptions
            {
                Headless = false,
                SlowMo = 500
            });
    }

    async Task<IPage> SetupPage()
    {
        var browser = await SetupBrowser();
        return await browser.NewPageAsync();
    }

    //    [Fact]

    //     public async Task CustomerRegistrationForm() 
    //     {   
    //         var page = await SetupPage(); 

    //        await page.GotoAsync("https://www.selenium.dev/selenium/web/web-form.html");

    //         var textInputField = page.GetByLabel("Text input");

    //         await textInputField.FillAsync("Peter");

    //         var passwordField = page.GetByLabel("Password");

    //         await passwordField.FillAsync("Miller");

    //         var areaField = page.GetByLabel("Textarea");

    //         await areaField.FillAsync("A lot of text can be entered here");

    //         var disabledInput = page.GetByLabel("Disabled input");

    //         await Expect(disabledInput).ToBeDisabledAsync();

    //         var returnToIndexLink = page.GetByRole(AriaRole.Link, new() {Name = "Return to index"});

    //         await returnToIndexLink.ClickAsync();

    //         Assert.Contains("index", page.Url);

    //         await Task.Delay(10000);
    //         var calculateAcessibilityLinks = await page.GetByRole(AriaRole.Link, new() {NameRegex = new System.Text.RegularExpressions.Regex("^accessibility")}).CountAsync();

    //         Console.WriteLine(calculateAcessibilityLinks);

    //         // await page.GotoAsync("https://www.selenium.dev/selenium/web/web-form.html");

    //         // var registerButton = page.GetByRole(AriaRole.Button, new() {Name = "Submit"});

    //         // await registerButton.ClickAsync();

    //         //  Assert.Contains("submitted-form", page.Url);
    //         //  await Expect(page).ToHaveTitleAsync("Web form - target page");
    //       }

    [Fact]
    public async Task RahulAcademySpying()
    {
        var page = await SetupPage();

        await page.GotoAsync("https://rahulshettyacademy.com/seleniumPractise/#/");

        //Select all product names
        var productNamesPage = await page.Locator("h4.product-name").AllTextContentsAsync();

        //Remove amount from the name and create a list of products
        List<string> products = productNamesPage
                .Select(name => name.Trim().Split('-')[0])
                .Select(name => name.Substring(0, name.Length -1))
                .Where(name => !string.IsNullOrEmpty(name))
                .ToList();

        //Print the list of products
        foreach (var product in products)
        {
            Console.WriteLine(product);
        }

        //Select all product prices
        var productPrices = await page.Locator("p.product-price").AllTextContentsAsync();

        //Create a list of prices
        List<string> prices = productPrices.ToList();


        // //Print the pricelist
        // foreach (var price in prices)
        // {
        //     Console.WriteLine(price);
        // }

        // //Create a list of elements where price is 1/4 kg
        // List<string> productsNotKilo = productNames
        //         .Where(name => name.Contains("1/4 Kg"))
        //         .ToList();
        // //Print this list
        // foreach (var price in productsNotKilo)
        // {   
        //     Console.WriteLine(price);
        // }

        Dictionary<string, string> dict = new Dictionary<string, string>();

        for (int i=0; i<products.Count; i++){
        dict.Add(products[i], productPrices[i]);
        }

        foreach (KeyValuePair<string,string> catalog in dict)
        {
            Console.WriteLine(catalog.Key + " - "+ catalog.Value);
        }
        
        Calculator calculate = new Calculator(dict);

        decimal d = calculate.CalculateTotalPrice("Pista", 4);
        Console.WriteLine(d);

    }
}
