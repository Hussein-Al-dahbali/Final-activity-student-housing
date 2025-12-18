namespace StudentHousingMangemnt
{
    partial class SignInForm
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
            this.chkShowPassword = new System.Windows.Forms.CheckBox();
            this.label3 = new System.Windows.Forms.Label();
            this.Bnlogin = new System.Windows.Forms.Button();
            this.panel2 = new System.Windows.Forms.Panel();
            this.Text_PassWord = new System.Windows.Forms.TextBox();
            this.Text_Email = new System.Windows.Forms.TextBox();
            this.lbl_GO_Sing_UP = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label2 = new System.Windows.Forms.Label();
            this.panel2.SuspendLayout();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // chkShowPassword
            // 
            this.chkShowPassword.AutoSize = true;
            this.chkShowPassword.Location = new System.Drawing.Point(50, 190);
            this.chkShowPassword.Name = "chkShowPassword";
            this.chkShowPassword.Size = new System.Drawing.Size(150, 21);
            this.chkShowPassword.TabIndex = 4;
            this.chkShowPassword.Text = "Show the password";
            this.chkShowPassword.UseVisualStyleBackColor = true;
            this.chkShowPassword.CheckedChanged += new System.EventHandler(this.chkShowPassword_CheckedChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Tahoma", 20F, System.Drawing.FontStyle.Bold);
            this.label3.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.label3.Location = new System.Drawing.Point(87, 28);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(111, 41);
            this.label3.TabIndex = 4;
            this.label3.Text = "Login";
            // 
            // Bnlogin
            // 
            this.Bnlogin.Location = new System.Drawing.Point(184, 512);
            this.Bnlogin.Name = "Bnlogin";
            this.Bnlogin.Size = new System.Drawing.Size(278, 61);
            this.Bnlogin.TabIndex = 1;
            this.Bnlogin.Text = "Login";
            this.Bnlogin.UseVisualStyleBackColor = true;
            this.Bnlogin.Click += new System.EventHandler(this.Bnlogin_Click);
            // 
            // panel2
            // 
            this.panel2.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel2.Controls.Add(this.Text_PassWord);
            this.panel2.Controls.Add(this.Text_Email);
            this.panel2.Controls.Add(this.chkShowPassword);
            this.panel2.Controls.Add(this.label3);
            this.panel2.Location = new System.Drawing.Point(184, 221);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(278, 285);
            this.panel2.TabIndex = 3;
            // 
            // Text_PassWord
            // 
            this.Text_PassWord.Location = new System.Drawing.Point(49, 159);
            this.Text_PassWord.Name = "Text_PassWord";
            this.Text_PassWord.Size = new System.Drawing.Size(176, 24);
            this.Text_PassWord.TabIndex = 6;
            this.Text_PassWord.Text = "PassWord";
            this.Text_PassWord.Enter += new System.EventHandler(this.Text_PassWord_Enter);
            this.Text_PassWord.Leave += new System.EventHandler(this.Text_PassWord_Leave);
            // 
            // Text_Email
            // 
            this.Text_Email.Location = new System.Drawing.Point(49, 104);
            this.Text_Email.Name = "Text_Email";
            this.Text_Email.Size = new System.Drawing.Size(176, 24);
            this.Text_Email.TabIndex = 5;
            this.Text_Email.Text = "Email";
            this.Text_Email.TextChanged += new System.EventHandler(this.Text_Email_TextChanged);
            this.Text_Email.Enter += new System.EventHandler(this.Text_Email_Enter);
            this.Text_Email.Leave += new System.EventHandler(this.Text_Email_Leave);
            // 
            // lbl_GO_Sing_UP
            // 
            this.lbl_GO_Sing_UP.AutoSize = true;
            this.lbl_GO_Sing_UP.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_GO_Sing_UP.ForeColor = System.Drawing.Color.Brown;
            this.lbl_GO_Sing_UP.Location = new System.Drawing.Point(396, 585);
            this.lbl_GO_Sing_UP.Name = "lbl_GO_Sing_UP";
            this.lbl_GO_Sing_UP.Size = new System.Drawing.Size(91, 24);
            this.lbl_GO_Sing_UP.TabIndex = 2;
            this.lbl_GO_Sing_UP.Text = "SIGNUP";
            this.lbl_GO_Sing_UP.Click += new System.EventHandler(this.lbl_GO_Sing_UP_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(163, 585);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(241, 24);
            this.label1.TabIndex = 1;
            this.label1.Text = "Dont have On Account ";
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.SteelBlue;
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.Bnlogin);
            this.panel1.Controls.Add(this.panel2);
            this.panel1.Controls.Add(this.lbl_GO_Sing_UP);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(670, 838);
            this.panel1.TabIndex = 1;
            this.panel1.Paint += new System.Windows.Forms.PaintEventHandler(this.panel1_Paint);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(181, 812);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(236, 17);
            this.label2.TabIndex = 4;
            this.label2.Text = "@hussein,hussam.hamza,abdo,ausan";
            // 
            // SignInForm
            // 
            this.AcceptButton = this.Bnlogin;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(670, 838);
            this.Controls.Add(this.panel1);
            this.Name = "SignInForm";
            this.Text = "SignInForm";
            this.Load += new System.EventHandler(this.SignInForm_Load);
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.CheckBox chkShowPassword;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button Bnlogin;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label lbl_GO_Sing_UP;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.TextBox Text_PassWord;
        private System.Windows.Forms.TextBox Text_Email;
        private System.Windows.Forms.Label label2;
    }
}