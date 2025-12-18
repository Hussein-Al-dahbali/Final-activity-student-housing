using System;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using System.Drawing;

namespace StudentHousingMangemnt
{
    public partial class SignUpForm : Form
    {
        public SignUpForm()
        {
            InitializeComponent();
        }

        private void SignUpForm_Load(object sender, EventArgs e)
        {

        }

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

        private void text_ConfirmPassword_Enter(object sender, EventArgs e)
        {
            if (text_ConfirmPassword.Text == "Confirm Password")
            {
                text_ConfirmPassword.Text = "";
                text_ConfirmPassword.ForeColor = Color.Black;
                text_ConfirmPassword.UseSystemPasswordChar = true;
            }
        }

        private void text_ConfirmPassword_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(text_ConfirmPassword.Text))
            {
                text_ConfirmPassword.Text = "Confirm Password";
                text_ConfirmPassword.ForeColor = Color.Gray;
                text_ConfirmPassword.UseSystemPasswordChar = false;
            }
        }

     
        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            if (chkShowPassword.Checked)
            {
                Text_PassWord.UseSystemPasswordChar = false;
                text_ConfirmPassword.UseSystemPasswordChar = false;
            }
            else
            {
                Text_PassWord.UseSystemPasswordChar = true;
                text_ConfirmPassword.UseSystemPasswordChar = true;
            }
        }

 
        private bool IsValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return false;

            string pattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
            return Regex.IsMatch(email, pattern);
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


        private void Bnsignup_Click(object sender, EventArgs e)
        {
            string email = Text_Email.Text.Trim();
            string password = Text_PassWord.Text.Trim();
            string confirmPassword = text_ConfirmPassword.Text.Trim();

         
            if (string.IsNullOrWhiteSpace(email) || email == "Email")
            {
                MessageBox.Show("الرجاء إدخال البريد الإلكتروني!", "خطأ",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!IsValidEmail(email))
            {
                MessageBox.Show("صيغة البريد الإلكتروني غير صحيحة!", "خطأ",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // التحقق من كلمة المرور
            if (string.IsNullOrWhiteSpace(password) || password == "PassWord")
            {
                MessageBox.Show("الرجاء إدخال كلمة المرور!", "خطأ",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (password.Length < 6)
            {
                MessageBox.Show("كلمة المرور يجب أن تكون 6 أحرف على الأقل.", "خطأ",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

       
            if (password != confirmPassword)
            {
                MessageBox.Show("كلمة المرور غير متطابقة", "خطأ",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // تشفير كلمة المرور
            string passwordHash = ComputeSha256Hash(password);

          
            using (StudentHousingDBEntities db = new StudentHousingDBEntities())
            {
                var existingAccount = db.Accounts.FirstOrDefault(a => a.Username == email);
                if (existingAccount != null)
                {
                    MessageBox.Show("البريد الإلكتروني مستخدم مسبقًا!", "خطأ",
                                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                Accounts newAccount = new Accounts
                {
                    Username = email,
                    PasswordHash = passwordHash,
                    Role = "طالب", 
                    StudentID = null,
                    EmployeeID = null
                };

                db.Accounts.Add(newAccount);
                db.SaveChanges();
            }

            MessageBox.Show("تم التسجيل بنجاح ✅", "نجاح",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);

            new SignInForm().Show();
            this.Hide();
        }

        private void label2_Click(object sender, EventArgs e)
        {
            new SignInForm().Show();
            this.Hide();
        }
    }
}
