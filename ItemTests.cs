using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
namespace ProyectoTests;
[TestFixture]
public class ProductTests
{
    private IWebDriver driver;

    [SetUp]
    public void Setup()
    {
        driver = new ChromeDriver();
        driver.Navigate().GoToUrl("https://localhost:7207/Market/AddProduct");
    }


    [Test]
    public void AddProduct_ShowsSuccessMessage()
    {
        driver.FindElement(By.Name("Name")).SendKeys("Apple");
        driver.FindElement(By.Name("Price")).SendKeys("5");
        driver.FindElement(By.Name("Type")).SendKeys("1"); 
        driver.FindElement(By.Name("Description")).SendKeys("Red apple");

        driver.FindElement(By.CssSelector("button[type='submit']")).Click();

        Assert.That(driver.PageSource, Does.Contain("Product created successfully"));

    }

    [Test]
    public void AddProduct_WithoutAnyFields_ShowsAllErrorMessages()
    {
        driver.FindElement(By.CssSelector("button[type='submit']")).Click();

        Assert.That(driver.PageSource, Does.Contain("You must enter the name of the product"));
        Assert.That(driver.PageSource, Does.Contain("You must enter the price of the product"));
        Assert.That(driver.PageSource, Does.Contain("You must enter the type of the product"));
        Assert.That(driver.PageSource, Does.Contain("This text does not exist"));

    }

    [TearDown]
    public void Teardown()
    {
        driver.Quit();
        driver.Dispose();
    }
}
