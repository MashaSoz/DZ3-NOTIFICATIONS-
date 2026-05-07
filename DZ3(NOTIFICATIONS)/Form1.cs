using DZ3_NOTIFICATIONS.Interfaces;
using DZ3_NOTIFICATIONS.Services;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace DZ3_NOTIFICATIONS_
{
    public partial class Form1 : Form
    {
        private IEnumerable<INotificationService> services;
        private Logger logger = new Logger();

        public Form1(IEnumerable<INotificationService> services)
        {
            InitializeComponent();
            this.services = services;
            this.Load += Form1_Load;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            comboBoxServices.SelectedIndex = 0;
            AddLog("Приложение запущено");
        }

        private void buttonSend_Click(object sender, EventArgs e)
        {
            string message = textMessage.Text;
            if (string.IsNullOrWhiteSpace(message))
            {
                logger.Error("Пустое сообщение");
                AddLog("[ОШИБКА] Пустое сообщение");
                MessageBox.Show("Введите сообщение", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Пасхалка
                if (message.ToLower() == "мем")
            {
                pictureBoxMeme.Visible = true;
            }
            else
            {
                pictureBoxMeme.Visible = false;
            }

            try
            {
                string selectedService = comboBoxServices.SelectedItem.ToString();
                INotificationService service = null;
                foreach (var item in services)
                {
                    if (item.Name == selectedService)
                    {
                        service = item;
                    }
                }
                NotificationSender senderService = new NotificationSender(service);
                senderService.Send(message);
                AddLog($"{selectedService}: отправляем: {message}");
                AddLog($"{selectedService}: отправлено");
            }
            catch (Exception ex)
            {
                logger.Error(ex.Message);
                AddLog($"[ОШИБКА] {ex.Message}");
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void AddLog(string text)
        {
            richTextBoxLogs.AppendText($"[{DateTime.Now:dd.MM HH:mm}] {text}\n");
        }

        private void buttonExit_Click(object sender, EventArgs e)
        {
            this.Close();       
        }
    }
}