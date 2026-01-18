using Microsoft.Playwright;
using PlaywrightUI;
using System.Reflection;
using System.Threading.Tasks;
using TestBot.Models;
using System.Text.Json;
using TestBot.Models;
using TestBot.Configurations;

namespace TestBot
{
    [TestFixture]
    public class BaseTest : WebAutomation
    {

        #region variables
        public WebAutomation Automation { get; set; }

        internal List<PromptResponse> TestData { get; set; }

        static BrowserTypeLaunchOptions LaunchOptions = new BrowserTypeLaunchOptions
        {
            Args = new[] { "--start-maximized" },
            HandleSIGINT = false,
            Headless = false,
            Timeout = 20000,
            DownloadsPath = Path.Combine(Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location), "BrowserDownloads"),
        };


        static BrowserNewContextOptions ContextOptions = new BrowserNewContextOptions
        {
            ViewportSize = ViewportSize.NoViewport,
            AcceptDownloads = true,
            JavaScriptEnabled = true
        };

        static WebAutomationParameters parameters => new WebAutomationParameters() { ContextOptions = ContextOptions, LaunchOptions = LaunchOptions , URL = Config.ServerUrl };

        #endregion

        public BaseTest() : base(parameters) { 
            Automation = this;
        }

        [OneTimeSetUp]
        public void LoadTestData()
        {
            var jsonPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "TestData", "test-data.json");
            var jsonContent = File.ReadAllText(jsonPath);
            var data = JsonSerializer.Deserialize<TestDataModel>(jsonContent) ?? new TestDataModel();
            TestData = data.TestData;
        }

    }
}