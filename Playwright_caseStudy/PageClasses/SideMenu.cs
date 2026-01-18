using Microsoft.Playwright;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlaywrightUI.PageClasses
{
    public class SideMenu : PageBase
    {
        public SideMenu(WebAutomation container): base(container)
        {
                
        }

        public async Task SwitchLanguage(Language language)
        {
            await UserIcon.ClickAsync();
            if (language == Language.English)
            {
                await EnglishSwitch.ClickAsync();
            }
            else
            {
                await ArabicSwitch.ClickAsync();
            }

        }


        public ILocator UserIcon => Page.Locator("//div[text()='QA User']/../..");
        public ILocator ArabicSwitch => Page.Locator("(//*[text()='Switch to Arabic']/..)/following-sibling::*");
        public ILocator EnglishSwitch => Page.Locator("(//*[text()='التبديل إلى اللغة الإنجليزية']/..)/following-sibling::*");
    }
}
