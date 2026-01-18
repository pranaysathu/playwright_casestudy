using Microsoft.Playwright;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlaywrightUI.PageClasses
{
    public class ChatPage : PageBase
    {
        public ChatPage(WebAutomation container) : base(container)
        {
            
        }

        public async Task<string> GetQueryAsync(string prompt)
        {
            var currentResponse = await LikeButton.CountAsync();
            await ChatInput.FillAsync(prompt);
            await SendMessageButton.ClickAsync();
            await WavesSpeakButton.WaitForAsync(new LocatorWaitForOptions { Timeout= 30000});
            var latestResponse = await LikeButton.CountAsync();
            await Helper.WaitForTrueAsync(async () =>
            {
                latestResponse = await LikeButton.CountAsync();
                return latestResponse > currentResponse;
            });
            return await Response.Last.TextContentAsync();
        }

        #region PageObjects

        public ILocator ChatInput => Page.Locator("//*[@id='chat-input']");
        public ILocator Response => Page.Locator("#response-content-container");
        public ILocator WavesSpeakButton => Page.Locator("#waves-button");
        public ILocator SendMessageButton => Page.Locator("#send-message-button");
        public ILocator LikeButton => Page.Locator("//button[@aria-label='Good Response' or @aria-label='استجابة جيدة']");

        #endregion
    }
}
