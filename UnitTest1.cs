using OpenQA.Selenium;
using OpenQA.Selenium.Firefox;

namespace TestProject2
{
    public class UnitTest1
    {
        [Fact]
        public void Test1()
        {

            //string binaryLocation = "~repos\\FFP\\FirefoxPortable\\App\\Firefox64\\firefox.exe";

            //FirefoxOptions options = new FirefoxOptions();
            //options.BinaryLocation = binaryLocation;

            IWebDriver driver = new FirefoxDriver(/*" path to driver exe ", options*/);
            driver.Url = "https://localhost:7106";
            IWebElement idOfRealEstates = driver.FindElement(By.Id("test_realestate_index"));
            idOfRealEstates.Click();
            Thread.Sleep(500);
            IWebElement idOfRECreate = driver.FindElement(By.Id("test_create"));
            idOfRECreate.Click();

            InsertRealEstateData(driver);

            IWebElement idOfCreatePost = driver.FindElement(By.Id("test_createpost"));
            idOfCreatePost.Click();
            Thread.Sleep(500);

            IWebElement dataofsqm = driver.FindElement(By.Id("test_index_sqm"));
            var sqmdata = dataofsqm.Text;
            IWebElement dataofroomcount = driver.FindElement(By.Id("test_index_roomcount"));
            var rcdata = dataofroomcount.Text;
            IWebElement dataofprice = driver.FindElement(By.Id("test_index_price"));
            var pricedata = dataofroomcount.Text;

            Assert.True(sqmdata == "12345");
            Assert.True(rcdata == "12345");
            Assert.True(pricedata == "12345");
        }

        private static void InsertRealEstateData(IWebDriver driver)
        {
            IWebElement idoftype = driver.FindElement(By.Id("test_type"));
            idoftype.Clear();
            idoftype.SendKeys("i add type");
            IWebElement idofdesc = driver.FindElement(By.Id("test_listdesc"));
            idofdesc.Clear();
            idofdesc.SendKeys("i add description");
            IWebElement idofaddr = driver.FindElement(By.Id("test_address"));
            idofaddr.Clear();
            idofaddr.SendKeys("i add address");
            IWebElement idofcounty = driver.FindElement(By.Id("test_county"));
            idofcounty.Clear();
            idofcounty.SendKeys("i add address");
            IWebElement idofnation = driver.FindElement(By.Id("test_nation"));
            idofnation.Clear();
            idofnation.SendKeys("i add country");
            IWebElement idofcity = driver.FindElement(By.Id("test_city"));
            idofcity.Clear();
            idofcity.SendKeys("i add city");
            IWebElement idofpostcode = driver.FindElement(By.Id("test_postcode"));
            idofpostcode.Clear();
            idofpostcode.SendKeys("12345");
            IWebElement idofphone = driver.FindElement(By.Id("test_phone"));
            idofphone.Clear();
            idofphone.SendKeys("12345");
            IWebElement idoffax = driver.FindElement(By.Id("test_fax"));
            idoffax.Clear();
            idoffax.SendKeys("12345");
            IWebElement idofsqm = driver.FindElement(By.Id("test_sqm"));
            idofsqm.Clear();
            idofsqm.SendKeys("12345");
            IWebElement idoffloor = driver.FindElement(By.Id("test_floor"));
            idoffloor.Clear();
            idoffloor.SendKeys("12345");
            IWebElement idofamountfloor = driver.FindElement(By.Id("test_amountoffloor"));
            idofamountfloor.Clear();
            idofamountfloor.SendKeys("12345");
            IWebElement idofprice = driver.FindElement(By.Id("test_price"));
            idofprice.Clear();
            idofprice.SendKeys("12345");
            IWebElement idofroomcount = driver.FindElement(By.Id("test_roomcount"));
            idofroomcount.Clear();
            idofroomcount.SendKeys("12345");
            IWebElement idofbedroomcount = driver.FindElement(By.Id("test_bedroomcount"));
            idofbedroomcount.Clear();
            idofbedroomcount.SendKeys("12345");
            IWebElement idofbathroomcount = driver.FindElement(By.Id("test_bathroomcount"));
            idofbathroomcount.Clear();
            idofbathroomcount.SendKeys("12345");
            IWebElement idoflistat = driver.FindElement(By.Id("test_listat"));
            idoflistat.Clear();
            idoflistat.SendKeys("1111111111111111");
            IWebElement idofsold = driver.FindElement(By.Id("test_issold"));
            idofsold.Click();
            IWebElement idofpool = driver.FindElement(By.Id("test_pool"));
            idofpool.Click();
            IWebElement idofbuiltat = driver.FindElement(By.Id("test_builtat"));
            idofbuiltat.Clear();
            idofbuiltat.SendKeys("1111111111111111");
        }
    }
}