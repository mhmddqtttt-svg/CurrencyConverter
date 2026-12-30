using System;
using System.Windows.Forms;

namespace CurrencyConverter
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
            btnLogin.Click += Login_Click;
        }

        public static bool IsValidLogin(string username, string password)
        {
            return username == "Admin" && password == "123";
        }

        private void Login_Click(object sender, EventArgs e)
        {
            bool valid = IsValidLogin(txtUsername.Text, txtPassword.Text);
            txtPassword.Clear();
            if (!valid)
            {
                MessageBox.Show("اسم المستخدم أو كلمة المرور غير صحيحة.");
                txtPassword.Focus();
                return;
            }

            Hide();
            using (MainForm main = new MainForm())
            {
                main.ShowDialog();
                if (main.DialogResult != DialogResult.OK)
                {
                    Close();
                    return;
                }
            }
            txtUsername.Clear();
            Show();
            txtUsername.Focus();
        }
    }
}
