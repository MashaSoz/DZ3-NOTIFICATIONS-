using DZ3_NOTIFICATIONS.Interfaces;
using DZ3_NOTIFICATIONS.Services;
using DZ3_NOTIFICATIONS_;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Windows.Forms;

namespace DZ3_NOTIFICATIONS
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            var services = new ServiceCollection();

            services.AddSingleton<ILogger, Logger>();

            services.AddTransient<INotificationService, EmailService>();
            services.AddTransient<INotificationService, SmsService>();
            services.AddTransient<INotificationService, PushNotificationService>();

            services.AddTransient<Form1>();

            var serviceProvider = services.BuildServiceProvider();

            var form = serviceProvider.GetService<Form1>();

            Application.Run(form);
        }
    }
}
