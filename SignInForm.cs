using System;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using System.Drawing;

namespace StudentHousingMangemnt
{
    public partial class SignInForm : Form
    {
        public SignInForm()
        {
            InitializeComponent();

        }
        public static string LoggedInEmail; 


        private void Text_Email_Enter(object sender, EventArgs e)
        {
            if (Text_Email.Text == "Email")
            {
                Text_Email.Text = "";
                Text_Email.ForeColor = Color.Black;
            }
        }

        private void Text_Email_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(Text_Email.Text))
            {
                Text_Email.Text = "Email";
                Text_Email.ForeColor = Color.Gray;
            }
        }

  
        private void Text_PassWord_Enter(object sender, EventArgs e)
        {
            if (Text_PassWord.Text == "PassWord")
            {
                Text_PassWord.Text = "";
                Text_PassWord.ForeColor = Color.Black;
                Text_PassWord.UseSystemPasswordChar = true;
            }
        }

        private void Text_PassWord_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(Text_PassWord.Text))
            {
                Text_PassWord.UseSystemPasswordChar = false;
                Text_PassWord.Text = "PassWord";
                Text_PassWord.ForeColor = Color.Gray;
            }
        }


        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            if (Text_PassWord.Text != "PassWord")
            {
                Text_PassWord.UseSystemPasswordChar = !chkShowPassword.Checked;
            }
        }


        private bool IsValidEmail(string email)
        {
            string pattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
            return Regex.IsMatch(email, pattern);
        }


        private bool IsValidPassword(string password)
        {
            return !string.IsNullOrEmpty(password) && password.Length >= 6;
        }

        // تشفير SHA256
        private string ComputeSha256Hash(string rawData)
        {
            using (SHA256 sha256Hash = SHA256.Create())
            {
                byte[] bytes = sha256Hash.ComputeHash(Encoding.UTF8.GetBytes(rawData));
                StringBuilder builder = new StringBuilder();
                foreach (var b in bytes)
                    builder.Append(b.ToString("x2"));
                return builder.ToString();
            }
        }

        // زر تسجيل الدخول
        private void Bnlogin_Click(object sender, EventArgs e)
        {
            string username = Text_Email.Text.Trim();
            string password = Text_PassWord.Text.Trim();

            if (!IsValidEmail(username))
            {
                MessageBox.Show("صيغة البريد الإلكتروني غير صحيحة!");
                return;
            }

            if (!IsValidPassword(password))
            {
                MessageBox.Show("كلمة المرور يجب أن تكون 6 أحرف أو أكثر!");
                return;
            }

            string passwordHash = ComputeSha256Hash(password);

            using (StudentHousingDBEntities db = new StudentHousingDBEntities())
            {
        
                var account = db.Accounts.FirstOrDefault(a => a.Username == username && a.PasswordHash == passwordHash);

                if (account == null)
                {
                    MessageBox.Show("البريد الإلكتروني أو كلمة المرور غير صحيحة!");
                    return;
                }

                string role = account.Role;

                if (role == "طالب")
                {
               

                    MessageBox.Show("تم تسجيل الدخول كطالب.");
                    LoggedInEmail = Text_Email.Text;
                    new StudentForm().Show();
                    this.Hide();
                    return;
                }

       
                if (role == "موظف")
                {
                    MessageBox.Show("تم تسجيل الدخول كموظف.");
                    new DashboardForm().Show();
                    this.Hide();
                    return;
                }

     
                if (role == "مدير")
                {
                    MessageBox.Show("تم تسجيل الدخول كمدير.");
                    new DashboardForm().Show();
                    this.Hide();
                    return;
                }
            }
        }


        private void lbl_GO_Sing_UP_Click(object sender, EventArgs e)
        {
            new SignUpForm().Show();
            this.Hide();
        }

        private void Text_Email_TextChanged(object sender, EventArgs e)
        {
           

    }

        private void SignInForm_Load(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
