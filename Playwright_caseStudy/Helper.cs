using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlaywrightUI
{
    public class Helper
    {
        public static async Task WaitForTrueAsync(Func<Task<bool>> method, int cycles = 100, int sleepMs = 500)
        {
            var result = false;
            var count = 0;
            while (!result && count < cycles)
            {
                try
                {
                    result = await method.Invoke();
                }
                catch (Exception e)
                {
                    
                }
                count++;
                await Task.Delay(TimeSpan.FromMilliseconds(sleepMs));
            }
        }

    }
}
