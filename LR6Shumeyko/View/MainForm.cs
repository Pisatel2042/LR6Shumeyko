using LR6Shumeyko.UsersClasses;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WFA_SendingEmail.UsersСlasses;
using static WFA_SendingEmail.UsersСlasses.InfoEmail;

namespace LR6Shumeyko
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
            textBoxEmail.Text = "task_code_development@list.ru";
            textBoxName.Text = "Антон Игоревич";
            comboBox1.SelectedIndex  = 0;
        }

        private void MainForm_Load(object sender, EventArgs e)
        {

        }

        private bool isNullOrWhiteSpaceTextBox()
        {
            if (string.IsNullOrEmpty(textBox3.Text) ||
                string.IsNullOrEmpty(textBox1.Text) ||
                string.IsNullOrEmpty(textBoxEmail.Text) ||
                string.IsNullOrEmpty(textBoxName.Text))
            {
                MessageBox.Show("Заполните все поля!");
                return true;
            }
                return false;
        }

        private void TextBoxIsCleaning()
        {
            DialogResult result = MessageBox.Show("Очистить поля ввода?",
                                                  "Сообщение",
              MessageBoxButtons.YesNo);
            if (DialogResult.Yes == result)
                foreach (TextBox textBox in Controls.OfType<TextBox>())
                    textBox.Text = "";
        }

        private InfoEmail SetInfoEmail(EmailTypes types)
        {
            StringPair toInfo = new StringPair(textBoxEmail.Text, textBoxName.Text);
            string subject = textBox3.Text;
            string body = $"{DateTime.Now} \n" +
            $"{Dns.GetHostName()} \n" +
            $"{Dns.GetHostAddresses(Dns.GetHostName()).First()} \n" +
            $"{textBox1.Text}";
            if (types == EmailTypes.GMail)
                return new InfoGMail(toInfo, subject, body);
            else
                return new InfoMailRu(toInfo, subject, body);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (isNullOrWhiteSpaceTextBox()) return; 
            
            try
            {
                SendingEmail sendingEmail = new SendingEmail(
                    SetInfoEmail(comboBox1.SelectedItem.ToString() == "Gmail" ? EmailTypes.GMail : EmailTypes.MailRu));
                sendingEmail.Send();

            }
            catch(Exception ex) 
            {
                MessageBox.Show(ex.Message);
                return;
            }
            MessageBox.Show("Письмо отправлено !");
            TextBoxIsCleaning();
        }
    }
}
