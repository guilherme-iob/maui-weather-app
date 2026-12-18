using System;
using System.Collections.Generic;
using System.Text;
using WeatherApp.Interfaces;

namespace WeatherApp.Services
{
    public class DialogService : IDialogService
    {
        public Task ShowAlertAsync(string title, string message, string cancel = "OK")
        {
            return MainThread.InvokeOnMainThreadAsync(async () =>
            {
                if(Shell.Current?.CurrentPage is Page page)
                {
                    await page.DisplayAlertAsync(title, message, cancel);
                }
            });
        }
    }
}
