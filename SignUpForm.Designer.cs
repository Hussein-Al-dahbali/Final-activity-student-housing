namespace StudentHousingMangemnt
{
    partial class SignUpForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.label3 = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.text_ConfirmPassword = new System.Windows.Forms.TextBox();
            this.Text_PassWord = new System.Windows.Forms.TextBox();
            this.Text_Email = new System.Windows.Forms.TextBox();
            this.chkShowPassword = new System.Windows.Forms.CheckBox();
            this.label2 = new System.Windows.Forms.Label();
            this.Bnsignup = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Tahoma", 20F, System.Drawing.FontStyle.Bold);
            this.label3.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.label3.Location = new System.Drawing.Point(78, 43);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(118, 41);
            this.label3.TabIndex = 9;
            this.label3.Text = "SinUp";
            // 
            // panel2
            // 
            this.panel2.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel2.Controls.Add(this.text_ConfirmPassword);
            this.panel2.Controls.Add(this.Text_PassWord);
            this.panel2.Controls.Add(this.Text_Email);
            this.panel2.Controls.Add(this.label3);
            this.panel2.Controls.Add(this.chkShowPassword);
            this.panel2.Location = new System.Drawing.Point(207, 154);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(278, 342);
            this.panel2.TabIndex = 12;
            // 
            // text_ConfirmPassword
            // 
            this.text_ConfirmPassword.Location = new System.Drawing.Point(38, 219);
            this.text_ConfirmPassword.Name = "text_ConfirmPassword";
            this.text_ConfirmPassword.Size = new System.Drawing.Size(198, 24);
            this.text_ConfirmPassword.TabIndex = 12;
            this.text_ConfirmPassword.Text = "Confirm Password";
            this.text_ConfirmPassword.Enter += new System.EventHandler(this.text_ConfirmPassword_Enter);
            this.text_ConfirmPassword.Leave += new System.EventHandler(this.text_ConfirmPassword_Leave);
            // 
            // Text_PassWord
            // 
            this.Text_PassWord.Location = new System.Drawing.Point(38, 177);
            this.Text_PassWord.Name = "Text_PassWord";
            this.Text_PassWord.Size = new System.Drawing.Size(198, 24);
            this.Text_PassWord.TabIndex = 11;
            this.Text_PassWord.Text = "PassWord";
            this.Text_PassWord.Enter += new System.EventHandler(this.Text_PassWord_Enter);
            this.Text_PassWord.Leave += new System.EventHandler(this.Text_PassWord_Leave);
            // 
            // Text_Email
            // 
            this.Text_Email.Location = new System.Drawing.Point(38, 131);
            this.Text_Email.Name = "Text_Email";
            this.Text_Email.Size = new System.Drawing.Size(198, 24);
            this.Text_Email.TabIndex = 10;
            this.Text_Email.Text = "Email";
            this.Text_Email.Enter += new System.EventHandler(this.Text_Email_Enter);
            this.Text_Email.Leave += new System.EventHandler(this.Text_Email_Leave);
            // 
            // chkShowPassword
            // 
            this.chkShowPassword.AutoSize = true;
            this.chkShowPassword.Location = new System.Drawing.Point(38, 249);
            this.chkShowPassword.Name = "chkShowPassword";
            this.chkShowPassword.Size = new System.Drawing.Size(150, 21);
            this.chkShowPassword.TabIndex = 4;
            this.chkShowPassword.Text = "Show the password";
            this.chkShowPassword.UseVisualStyleBackColor = true;
            this.chkShowPassword.CheckedChanged += new System.EventHandler(this.chkShowPassword_CheckedChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Tahoma", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.Brown;
            this.label2.Location = new System.Drawing.Point(343, 577);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(90, 23);
            this.label2.TabIndex = 11;
            this.label2.Text = "SIGN IN";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // Bnsignup
            // 
            this.Bnsignup.Location = new System.Drawing.Point(207, 502);
            this.Bnsignup.Name = "Bnsignup";
            this.Bnsignup.Size = new System.Drawing.Size(278, 61);
            this.Bnsignup.TabIndex = 9;
            this.Bnsignup.Text = "Create acounyt";
            this.Bnsignup.UseVisualStyleBackColor = true;
            this.Bnsignup.Click += new System.EventHandler(this.Bnsignup_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Tahoma", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(263, 577);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(87, 23);
            this.label1.TabIndex = 10;
            this.label1.Text = "Back to ";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold);
            this.label4.Location = new System.Drawing.Point(263, 577);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(91, 24);
            this.label4.TabIndex = 10;
            this.label4.Text = "Back to ";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold);
            this.label5.ForeColor = System.Drawing.Color.Brown;
            this.label5.Location = new System.Drawing.Point(343, 577);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(94, 24);
            this.label5.TabIndex = 11;
            this.label5.Text = "SIGN IN";
            this.label5.Click += new System.EventHandler(this.label2_Click);
            // 
            // SignUpForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.SteelBlue;
            this.ClientSize = new System.Drawing.Size(670, 838);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.Bnsignup);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label1);
            this.Name = "SignUpForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "SignUpForm";
            this.Load += new System.EventHandler(this.SignUpForm_Load);
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.CheckBox chkShowPassword;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button Bnsignup;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox text_ConfirmPassword;
        private System.Windows.Forms.TextBox Text_PassWord;
        private System.Windows.Forms.TextBox Text_Email;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
    }
}