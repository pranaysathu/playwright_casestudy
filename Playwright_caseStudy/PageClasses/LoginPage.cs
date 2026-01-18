using Microsoft.Playwright;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlaywrightUI.PageClasses
{
    public class LoginPage : PageBase
    {
        internal string _loginRootLocator = "#loginPage";
        internal ILocator _locator;

        /// <summary>
        /// ctor for login page
        /// </summary>
        /// <param name="container"></param>
        public LoginPage(WebAutomation container) : base(container)
        {
            _locator = this.Page.Locator(_loginRootLocator);
        }


        #region PageObjects

        public ILocator LogInLink => Page.Locator("//span[text()='Log in']/..");

        /// <summary>
        /// login page user name input
        /// </summary>
        //ILocator UserNameInput => this.Page.GetByPlaceholder("User Name");
        public ILocator UserNameInput => Page.Locator("id=email");

        /// <summary>
        /// password input
        /// </summary>
        public ILocator PasswordInput => Page.Locator("id=password");

        /// <summary>
        /// Login button
        /// </summary>
        public ILocator LogInButton => Page.Locator("//button[@type='submit']");

        #endregion

        public async Task<ChatPage> LoginAsync(string username, string password)
        {
            await this.LogInLink.ClickAsync();
            await this.UserNameInput.WaitForAsync(new LocatorWaitForOptions { Timeout = 5000});
            await this.UserNameInput.FillAsync(username);
            await this.PasswordInput.FillAsync(password);
            await this.LogInButton.ClickAsync();
            return new ChatPage(WebAutomationInstance);
            
        }

    }
}
