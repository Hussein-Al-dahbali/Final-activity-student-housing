namespace StudentHousingMangemnt
{
    partial class FinancialTransactionsForm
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.dataGridViewTransactions = new System.Windows.Forms.DataGridView();
            this.cmbFilterEmployee = new System.Windows.Forms.ComboBox();
            this.cmbFilterStudent = new System.Windows.Forms.ComboBox();
            this.cmbFilterType = new System.Windows.Forms.ComboBox();
            this.dtpFrom = new System.Windows.Forms.DateTimePicker();
            this.dtpTo = new System.Windows.Forms.DateTimePicker();
            this.btnSearch = new System.Windows.Forms.Button();
            this.btnReset = new System.Windows.Forms.Button();
            this.panel2 = new System.Windows.Forms.Panel();
            this.labelBalance = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.labelTotalMaintenance = new System.Windows.Forms.Label();
            this.labelTotalSalaries = new System.Windows.Forms.Label();
            this.labelTotalStudentFees = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.btnAdd = new System.Windows.Forms.Button();
            this.txtAddDesc = new System.Windows.Forms.TextBox();
            this.dtpAddDate = new System.Windows.Forms.DateTimePicker();
            this.cmbAddType = new System.Windows.Forms.ComboBox();
            this.txtAddAmount = new System.Windows.Forms.TextBox();
            this.cmbAddEmployee = new System.Windows.Forms.ComboBox();
            this.cmbAddStudent = new System.Windows.Forms.ComboBox();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewTransactions)).BeginInit();
            this.panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.dataGridViewTransactions);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel1.Location = new System.Drawing.Point(0, 271);
            this.panel1.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1357, 569);
            this.panel1.TabIndex = 0;
            // 
            // dataGridViewTransactions
            // 
            this.dataGridViewTransactions.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewTransactions.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridViewTransactions.Location = new System.Drawing.Point(0, 0);
            this.dataGridViewTransactions.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.dataGridViewTransactions.Name = "dataGridViewTransactions";
            this.dataGridViewTransactions.RowHeadersWidth = 51;
            this.dataGridViewTransactions.RowTemplate.Height = 26;
            this.dataGridViewTransactions.Size = new System.Drawing.Size(1357, 569);
            this.dataGridViewTransactions.TabIndex = 11;
            this.dataGridViewTransactions.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridViewTransactions_CellContentClick_2);
            // 
            // cmbFilterEmployee
            // 
            this.cmbFilterEmployee.FormattingEnabled = true;
            this.cmbFilterEmployee.Location = new System.Drawing.Point(961, 238);
            this.cmbFilterEmployee.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.cmbFilterEmployee.Name = "cmbFilterEmployee";
            this.cmbFilterEmployee.Size = new System.Drawing.Size(121, 24);
            this.cmbFilterEmployee.TabIndex = 5;
            // 
            // cmbFilterStudent
            // 
            this.cmbFilterStudent.FormattingEnabled = true;
            this.cmbFilterStudent.Location = new System.Drawing.Point(1165, 239);
            this.cmbFilterStudent.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.cmbFilterStudent.Name = "cmbFilterStudent";
            this.cmbFilterStudent.Size = new System.Drawing.Size(121, 24);
            this.cmbFilterStudent.TabIndex = 6;
            // 
            // cmbFilterType
            // 
            this.cmbFilterType.FormattingEnabled = true;
            this.cmbFilterType.Location = new System.Drawing.Point(763, 238);
            this.cmbFilterType.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.cmbFilterType.Name = "cmbFilterType";
            this.cmbFilterType.Size = new System.Drawing.Size(121, 24);
            this.cmbFilterType.TabIndex = 7;
            // 
            // dtpFrom
            // 
            this.dtpFrom.Location = new System.Drawing.Point(167, 241);
            this.dtpFrom.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.dtpFrom.Name = "dtpFrom";
            this.dtpFrom.Size = new System.Drawing.Size(200, 24);
            this.dtpFrom.TabIndex = 1;
            // 
            // dtpTo
            // 
            this.dtpTo.Location = new System.Drawing.Point(460, 239);
            this.dtpTo.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.dtpTo.Name = "dtpTo";
            this.dtpTo.Size = new System.Drawing.Size(200, 24);
            this.dtpTo.TabIndex = 8;
            // 
            // btnSearch
            // 
            this.btnSearch.Location = new System.Drawing.Point(84, 238);
            this.btnSearch.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(75, 27);
            this.btnSearch.TabIndex = 9;
            this.btnSearch.Text = "فلترة";
            this.btnSearch.UseVisualStyleBackColor = true;
            // 
            // btnReset
            // 
            this.btnReset.Location = new System.Drawing.Point(1, 239);
            this.btnReset.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(75, 26);
            this.btnReset.TabIndex = 10;
            this.btnReset.Text = "إلغاء";
            this.btnReset.UseVisualStyleBackColor = true;
            // 
            // panel2
            // 
            this.panel2.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(3)))), ((int)(((byte)(54)))), ((int)(((byte)(61)))));
            this.panel2.Controls.Add(this.labelBalance);
            this.panel2.Controls.Add(this.label11);
            this.panel2.Controls.Add(this.labelTotalMaintenance);
            this.panel2.Controls.Add(this.labelTotalSalaries);
            this.panel2.Controls.Add(this.labelTotalStudentFees);
            this.panel2.Controls.Add(this.label6);
            this.panel2.Controls.Add(this.label5);
            this.panel2.Controls.Add(this.label4);
            this.panel2.Controls.Add(this.label3);
            this.panel2.Controls.Add(this.label2);
            this.panel2.Controls.Add(this.label1);
            this.panel2.Controls.Add(this.btnAdd);
            this.panel2.Controls.Add(this.txtAddDesc);
            this.panel2.Controls.Add(this.dtpAddDate);
            this.panel2.Controls.Add(this.cmbAddType);
            this.panel2.Controls.Add(this.txtAddAmount);
            this.panel2.Controls.Add(this.cmbAddEmployee);
            this.panel2.Controls.Add(this.cmbAddStudent);
            this.panel2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(189)))), ((int)(((byte)(217)))), ((int)(((byte)(215)))));
            this.panel2.Location = new System.Drawing.Point(0, 0);
            this.panel2.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(1361, 233);
            this.panel2.TabIndex = 11;
            // 
            // labelBalance
            // 
            this.labelBalance.AutoSize = true;
            this.labelBalance.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelBalance.Location = new System.Drawing.Point(603, 176);
            this.labelBalance.Name = "labelBalance";
            this.labelBalance.Size = new System.Drawing.Size(73, 21);
            this.labelBalance.TabIndex = 17;
            this.labelBalance.Text = "label13";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.Location = new System.Drawing.Point(594, 155);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(157, 21);
            this.label11.TabIndex = 16;
            this.label11.Text = "---------------------";
            // 
            // labelTotalMaintenance
            // 
            this.labelTotalMaintenance.AutoSize = true;
            this.labelTotalMaintenance.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelTotalMaintenance.Location = new System.Drawing.Point(603, 134);
            this.labelTotalMaintenance.Name = "labelTotalMaintenance";
            this.labelTotalMaintenance.Size = new System.Drawing.Size(73, 21);
            this.labelTotalMaintenance.TabIndex = 15;
            this.labelTotalMaintenance.Text = "label11";
            // 
            // labelTotalSalaries
            // 
            this.labelTotalSalaries.AutoSize = true;
            this.labelTotalSalaries.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelTotalSalaries.Location = new System.Drawing.Point(603, 102);
            this.labelTotalSalaries.Name = "labelTotalSalaries";
            this.labelTotalSalaries.Size = new System.Drawing.Size(161, 21);
            this.labelTotalSalaries.TabIndex = 14;
            this.labelTotalSalaries.Text = "labelTotalSalaries";
            // 
            // labelTotalStudentFees
            // 
            this.labelTotalStudentFees.AutoSize = true;
            this.labelTotalStudentFees.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelTotalStudentFees.Location = new System.Drawing.Point(603, 69);
            this.labelTotalStudentFees.Name = "labelTotalStudentFees";
            this.labelTotalStudentFees.Size = new System.Drawing.Size(73, 21);
            this.labelTotalStudentFees.TabIndex = 13;
            this.labelTotalStudentFees.Text = "label11";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Tahoma", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(287, 36);
            this.label6.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(70, 17);
            this.label6.TabIndex = 12;
            this.label6.Text = ":   الوصف";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Tahoma", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(1287, 54);
            this.label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(67, 17);
            this.label5.TabIndex = 11;
            this.label5.Text = ":   موظف";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Tahoma", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(1040, 29);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(62, 17);
            this.label4.TabIndex = 10;
            this.label4.Text = ":   المبلغ";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Tahoma", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(817, 33);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(65, 17);
            this.label3.TabIndex = 9;
            this.label3.Text = ":   العملة";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Tahoma", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(592, 33);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(66, 17);
            this.label2.TabIndex = 8;
            this.label2.Text = ":   التاريخ";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Tahoma", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(1287, 17);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(60, 17);
            this.label1.TabIndex = 7;
            this.label1.Text = ":   طالب";
            // 
            // btnAdd
            // 
            this.btnAdd.ForeColor = System.Drawing.Color.Black;
            this.btnAdd.Location = new System.Drawing.Point(48, 22);
            this.btnAdd.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(79, 39);
            this.btnAdd.TabIndex = 6;
            this.btnAdd.Text = "إدخال";
            this.btnAdd.UseVisualStyleBackColor = true;
            // 
            // txtAddDesc
            // 
            this.txtAddDesc.Location = new System.Drawing.Point(165, 32);
            this.txtAddDesc.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.txtAddDesc.Name = "txtAddDesc";
            this.txtAddDesc.Size = new System.Drawing.Size(100, 24);
            this.txtAddDesc.TabIndex = 5;
            // 
            // dtpAddDate
            // 
            this.dtpAddDate.Location = new System.Drawing.Point(373, 29);
            this.dtpAddDate.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.dtpAddDate.Name = "dtpAddDate";
            this.dtpAddDate.Size = new System.Drawing.Size(200, 24);
            this.dtpAddDate.TabIndex = 4;
            // 
            // cmbAddType
            // 
            this.cmbAddType.FormattingEnabled = true;
            this.cmbAddType.Location = new System.Drawing.Point(666, 29);
            this.cmbAddType.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.cmbAddType.Name = "cmbAddType";
            this.cmbAddType.Size = new System.Drawing.Size(121, 24);
            this.cmbAddType.TabIndex = 3;
            // 
            // txtAddAmount
            // 
            this.txtAddAmount.Location = new System.Drawing.Point(932, 26);
            this.txtAddAmount.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.txtAddAmount.Name = "txtAddAmount";
            this.txtAddAmount.Size = new System.Drawing.Size(100, 24);
            this.txtAddAmount.TabIndex = 2;
            // 
            // cmbAddEmployee
            // 
            this.cmbAddEmployee.FormattingEnabled = true;
            this.cmbAddEmployee.Location = new System.Drawing.Point(1138, 51);
            this.cmbAddEmployee.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.cmbAddEmployee.Name = "cmbAddEmployee";
            this.cmbAddEmployee.Size = new System.Drawing.Size(121, 24);
            this.cmbAddEmployee.TabIndex = 1;
            // 
            // cmbAddStudent
            // 
            this.cmbAddStudent.FormattingEnabled = true;
            this.cmbAddStudent.Location = new System.Drawing.Point(1138, 14);
            this.cmbAddStudent.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.cmbAddStudent.Name = "cmbAddStudent";
            this.cmbAddStudent.Size = new System.Drawing.Size(121, 24);
            this.cmbAddStudent.TabIndex = 0;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Tahoma", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(900, 241);
            this.label7.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(48, 17);
            this.label7.TabIndex = 13;
            this.label7.Text = ":   نوع";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Tahoma", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(1298, 242);
            this.label8.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(60, 17);
            this.label8.TabIndex = 13;
            this.label8.Text = ":   طالب";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Tahoma", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(665, 246);
            this.label9.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(85, 17);
            this.label9.TabIndex = 13;
            this.label9.Text = ":    من تاريخ";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Tahoma", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.Location = new System.Drawing.Point(372, 245);
            this.label10.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(85, 17);
            this.label10.TabIndex = 13;
            this.label10.Text = ":   إلى تاريخ";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("Tahoma", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.Location = new System.Drawing.Point(1090, 243);
            this.label12.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(67, 17);
            this.label12.TabIndex = 14;
            this.label12.Text = ":   موظف";
            // 
            // FinancialTransactionsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1357, 840);
            this.Controls.Add(this.label12);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.btnReset);
            this.Controls.Add(this.btnSearch);
            this.Controls.Add(this.dtpTo);
            this.Controls.Add(this.dtpFrom);
            this.Controls.Add(this.cmbFilterType);
            this.Controls.Add(this.cmbFilterStudent);
            this.Controls.Add(this.cmbFilterEmployee);
            this.Controls.Add(this.panel1);
            this.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.Name = "FinancialTransactionsForm";
            this.Text = "FinancialTransactionsMangment";
            this.Activated += new System.EventHandler(this.FinancialTransactionsForm_Activated_1);
            this.Load += new System.EventHandler(this.FinancialTransactionsForm_Load);
            this.panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewTransactions)).EndInit();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.ComboBox cmbFilterEmployee;
        private System.Windows.Forms.ComboBox cmbFilterStudent;
        private System.Windows.Forms.ComboBox cmbFilterType;
        private System.Windows.Forms.DateTimePicker dtpFrom;
        private System.Windows.Forms.DateTimePicker dtpTo;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.DataGridView dataGridViewTransactions;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.TextBox txtAddDesc;
        private System.Windows.Forms.DateTimePicker dtpAddDate;
        private System.Windows.Forms.ComboBox cmbAddType;
        private System.Windows.Forms.TextBox txtAddAmount;
        private System.Windows.Forms.ComboBox cmbAddEmployee;
        private System.Windows.Forms.ComboBox cmbAddStudent;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label labelTotalStudentFees;
        private System.Windows.Forms.Label labelTotalSalaries;
        private System.Windows.Forms.Label labelTotalMaintenance;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label labelBalance;
    }
}