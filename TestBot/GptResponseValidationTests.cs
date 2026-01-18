using Allure.NUnit;
using Allure.NUnit.Attributes;
using PlaywrightUI.PageClasses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TestBot.Configurations;

namespace TestBot
{
    [Category("GptResponseValidation")]
    [AllureNUnit]
    public class GptResponseValidationTests : BaseTest
    {
        ChatPage chatPage;

        [OneTimeSetUp]
        public async Task Setup()
        {
            chatPage = await Automation.LoginPage.LoginAsync(Config.UserName, Config.Password);
        }

        [Test]
        [AllureStep("Verify consistency of prompt response")]
        public async Task VerifyConsistencyOfPrompt_multiple()
        {
            foreach (var _ in Enumerable.Range(0, 2))
            {
                var content = await chatPage.GetQueryAsync(TestData[0].Prompt);
                Assert.True(content.ToLower().Contains(TestData[0].Response.ToLower()));
            }
        }

        [Test]
        [AllureStep("Verify consistency of prompt response Arabic")]
        public async Task VerifyConsistencyOfPrompt_multipleArabic()
        {
            await chatPage.SideMenu.SwitchLanguage(PlaywrightUI.Language.Arabic);
            foreach (var _ in Enumerable.Range(0, 2))
            {
                var content = await chatPage.GetQueryAsync(TestData[1].Prompt);
                Assert.True(content.ToLower().Contains(TestData[1].Response.ToLower()));
            }
        }
    }
}
