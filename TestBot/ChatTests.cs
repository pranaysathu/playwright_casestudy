using Allure.NUnit;
using Allure.NUnit.Attributes;
using Microsoft.Playwright;
using PlaywrightUI.PageClasses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TestBot.Configurations;

namespace TestBot
{
    [Category("ChatTests")]
    [AllureNUnit]    
    public class ChatTests : BaseTest
    {
        ChatPage chatPage;

        [OneTimeSetUp]
        public async Task Setup()
        {
            chatPage = await Automation.LoginPage.LoginAsync(Config.UserName, Config.Password);
        }


        [Test, Order(1)]
        [AllureStep("Verify UI Elements Load")]
        public async Task VerifyUIElements()
        {
            await chatPage.ChatInput.WaitForAsync(new() { State = WaitForSelectorState.Visible, Timeout = 30000 });
            await chatPage.WavesSpeakButton.WaitForAsync(new() { State = WaitForSelectorState.Visible, Timeout = 30000 });
            Assert.Pass("Required elements loaded");
        }

        [Test, Order(2)]
        [AllureStep("Verify Prompt Response")]
        public async Task VerifyPromptResponse()
        {
            var content = await chatPage.GetQueryAsync("Hello!!");
            Assert.True(content.ToLower().Contains("hello"));
        }

        [Test, Order(3)]
        [AllureStep("Verify Input Clear")]
        public async Task VerifyInputClearAsync()
        {
            var inputValue = await chatPage.ChatInput.TextContentAsync();
            Assert.True(inputValue == string.Empty);
        }

        [Test, Order(4)]
        [AllureStep("Multilanguage Support")]
        public async Task MultilanguageTest()
        {
            await chatPage.SideMenu.SwitchLanguage(PlaywrightUI.Language.Arabic);
            var placeholder = chatPage.Page.Locator("//*[@data-placeholder='أرسل رسالة']");
            await placeholder.WaitForAsync();
            Assert.True(await placeholder.CountAsync() > 0, "Language switch successful");
            var content = await chatPage.GetQueryAsync("أرسل رسالة");
            Assert.True(content != null);
        }
    }
}
