using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestBot.Configurations
{
    public class Config
    {
        private static readonly string AppConfigFilePath = Path.Combine(Directory.GetCurrentDirectory(), "TestBot.dll.config");

        private static readonly ExeConfigurationFileMap FileMap = new()
        {
            ExeConfigFilename = AppConfigFilePath
        };

        private static readonly System.Configuration.Configuration Conf = ConfigurationManager.OpenMappedExeConfiguration(FileMap, ConfigurationUserLevel.None);

        public static string ServerUrl => Conf.AppSettings.Settings["ServerURL"].Value;

        public static string UserName => Conf.AppSettings.Settings["userName"].Value;

        public static string Password => Conf.AppSettings.Settings["Password"].Value;
    }
}
