using System;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;


namespace ModernFormTest
{
    class Program
    {
        static void Main()
        {
            
            IWebDriver driver = new ChromeDriver();

            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));

            try
            {

                driver.Manage().Window.Maximize();

                driver.Navigate().GoToUrl("file:///C:/xampp/htdocs/teszt/urlap.html");

                Console.WriteLine("Oldal sikeresen megnyitva.");

   

                IWebElement fullName = wait.Until(
                    d => d.FindElement(By.Id("fullname"))
                );

                fullName.SendKeys("Teszt Elek");

   

                IWebElement email = driver.FindElement(By.Id("email"));

                email.SendKeys("teszt@pelda.hu");

  

                IWebElement password = driver.FindElement(By.Id("password"));

                password.SendKeys("Titkos123");

                IWebElement maleRadio = driver.FindElement(
                    By.XPath("//input[@type='radio']")
                );

                maleRadio.Click();


                IWebElement country =
                driver.FindElement(By.Id("country"));

                country.Click();

                driver.FindElement(
                    By.XPath("//option[text()='Magyarország']")
                ).Click();

               

                IWebElement birthDate =
                    driver.FindElement(By.Id("birthdate"));

                birthDate.SendKeys("");


                IWebElement message =
                    driver.FindElement(By.Id("message"));

                message.SendKeys(
                    "Ez egy automatizált Selenium teszt modern űrlaphoz."
                );



                IWebElement subscribe =
                    driver.FindElement(By.Id("subscribe"));

                subscribe.Click();



                IWebElement submitButton =
                    driver.FindElement(By.TagName("button"));

                submitButton.Click();


                Console.WriteLine("Az űrlap beküldése megtörtént.");

                if (driver.PageSource.Contains("Sikeres"))
                {
                    Console.WriteLine(
                        "Teszt sikeres: Az űrlap megfelelően működik."
                    );
                }
                else
                {
                    Console.WriteLine(
                        "Teszt lefutott, de nincs sikeres visszajelzés."
                    );
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Hiba történt:");
                Console.WriteLine(ex.Message);
            }
            //finally
            //{
 
            //    System.Threading.Thread.Sleep(3000);

         
            //    driver.Quit();

            //    Console.WriteLine("Böngésző bezárva.");
            //}
        }
    }
}