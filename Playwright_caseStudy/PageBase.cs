using Microsoft.Playwright;
using PlaywrightUI.PageClasses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlaywrightUI
{
    public class PageBase
    {
        public IPage Page { get; set; }

        /// <summary>
        /// webautomation instance 
        /// </summary>
        public WebAutomation WebAutomationInstance;

        public PageBase(WebAutomation automation)
        {
            this.WebAutomationInstance = automation;
            this.Page = automation.Page ?? throw new Exception("Page object is null");
        }

        public SideMenu SideMenu => new SideMenu(WebAutomationInstance);
    }
}
