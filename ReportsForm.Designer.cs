namespace StudentHousingMangemnt
{
    partial class ReportsForm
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
            this.tabControlReports = new System.Windows.Forms.TabControl();
            this.tabStudents = new System.Windows.Forms.TabPage();
            this.panel3 = new System.Windows.Forms.Panel();
            this.cmbStudentLevel = new System.Windows.Forms.ComboBox();
            this.label4 = new System.Windows.Forms.Label();
            this.cmbStudentFaculty = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.txtStudentNameFilter = new System.Windows.Forms.TextBox();
            this.panel2 = new System.Windows.Forms.Panel();
            this.dgvStudents = new System.Windows.Forms.DataGridView();
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnExportCsvStudents = new System.Windows.Forms.Button();
            this.btnExportPdfStudents = new System.Windows.Forms.Button();
            this.tabEmployees = new System.Windows.Forms.TabPage();
            this.panel6 = new System.Windows.Forms.Panel();
            this.dgvEmployees = new System.Windows.Forms.DataGridView();
            this.panel5 = new System.Windows.Forms.Panel();
            this.btnExportCsvEmployees = new System.Windows.Forms.Button();
            this.btnExportPdfEmployees = new System.Windows.Forms.Button();
            this.panel4 = new System.Windows.Forms.Panel();
            this.label8 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.txtEmpNameFilter = new System.Windows.Forms.TextBox();
            this.cmbEmpRole = new System.Windows.Forms.ComboBox();
            this.cmbEmpBuilding = new System.Windows.Forms.ComboBox();
            this.tabRooms = new System.Windows.Forms.TabPage();
            this.panel9 = new System.Windows.Forms.Panel();
            this.label12 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.cmbRoomBuilding = new System.Windows.Forms.ComboBox();
            this.cmbRoomStatus = new System.Windows.Forms.ComboBox();
            this.label9 = new System.Windows.Forms.Label();
            this.txtRoomNumberFilter = new System.Windows.Forms.TextBox();
            this.panel8 = new System.Windows.Forms.Panel();
            this.dgvRooms = new System.Windows.Forms.DataGridView();
            this.panel7 = new System.Windows.Forms.Panel();
            this.btnExportCsvRooms = new System.Windows.Forms.Button();
            this.btnExportPdfRooms = new System.Windows.Forms.Button();
            this.tabFinancials = new System.Windows.Forms.TabPage();
            this.panel12 = new System.Windows.Forms.Panel();
            this.label16 = new System.Windows.Forms.Label();
            this.label15 = new System.Windows.Forms.Label();
            this.label14 = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.dtpFinTo = new System.Windows.Forms.DateTimePicker();
            this.txtFinSearch = new System.Windows.Forms.TextBox();
            this.dtpFinFrom = new System.Windows.Forms.DateTimePicker();
            this.panel11 = new System.Windows.Forms.Panel();
            this.dgvFinancials = new System.Windows.Forms.DataGridView();
            this.panel10 = new System.Windows.Forms.Panel();
            this.btnExportPdfFinancial = new System.Windows.Forms.Button();
            this.btnExportCsvFinancial = new System.Windows.Forms.Button();
            this.entityCommand1 = new System.Data.Entity.Core.EntityClient.EntityCommand();
            this.tabControlReports.SuspendLayout();
            this.tabStudents.SuspendLayout();
            this.panel3.SuspendLayout();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvStudents)).BeginInit();
            this.panel1.SuspendLayout();
            this.tabEmployees.SuspendLayout();
            this.panel6.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvEmployees)).BeginInit();
            this.panel5.SuspendLayout();
            this.panel4.SuspendLayout();
            this.tabRooms.SuspendLayout();
            this.panel9.SuspendLayout();
            this.panel8.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRooms)).BeginInit();
            this.panel7.SuspendLayout();
            this.tabFinancials.SuspendLayout();
            this.panel12.SuspendLayout();
            this.panel11.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvFinancials)).BeginInit();
            this.panel10.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabControlReports
            // 
            this.tabControlReports.Controls.Add(this.tabStudents);
            this.tabControlReports.Controls.Add(this.tabEmployees);
            this.tabControlReports.Controls.Add(this.tabRooms);
            this.tabControlReports.Controls.Add(this.tabFinancials);
            this.tabControlReports.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControlReports.Font = new System.Drawing.Font("Tahoma", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tabControlReports.Location = new System.Drawing.Point(0, 0);
            this.tabControlReports.Name = "tabControlReports";
            this.tabControlReports.SelectedIndex = 0;
            this.tabControlReports.Size = new System.Drawing.Size(1378, 726);
            this.tabControlReports.TabIndex = 0;
            // 
            // tabStudents
            // 
            this.tabStudents.AccessibleName = "tabStudents";
            this.tabStudents.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(3)))), ((int)(((byte)(54)))), ((int)(((byte)(61)))));
            this.tabStudents.Controls.Add(this.panel3);
            this.tabStudents.Controls.Add(this.panel2);
            this.tabStudents.Controls.Add(this.panel1);
            this.tabStudents.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(189)))), ((int)(((byte)(217)))), ((int)(((byte)(215)))));
            this.tabStudents.Location = new System.Drawing.Point(4, 25);
            this.tabStudents.Name = "tabStudents";
            this.tabStudents.Padding = new System.Windows.Forms.Padding(3);
            this.tabStudents.Size = new System.Drawing.Size(1370, 697);
            this.tabStudents.TabIndex = 0;
            this.tabStudents.Text = "Student";
            // 
            // panel3
            // 
            this.panel3.Controls.Add(this.cmbStudentLevel);
            this.panel3.Controls.Add(this.label4);
            this.panel3.Controls.Add(this.cmbStudentFaculty);
            this.panel3.Controls.Add(this.label2);
            this.panel3.Controls.Add(this.label3);
            this.panel3.Controls.Add(this.label1);
            this.panel3.Controls.Add(this.txtStudentNameFilter);
            this.panel3.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel3.ForeColor = System.Drawing.Color.Black;
            this.panel3.Location = new System.Drawing.Point(3, 3);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(1364, 63);
            this.panel3.TabIndex = 14;
            // 
            // cmbStudentLevel
            // 
            this.cmbStudentLevel.FormattingEnabled = true;
            this.cmbStudentLevel.Location = new System.Drawing.Point(324, 15);
            this.cmbStudentLevel.Name = "cmbStudentLevel";
            this.cmbStudentLevel.Size = new System.Drawing.Size(121, 24);
            this.cmbStudentLevel.TabIndex = 13;
            this.cmbStudentLevel.SelectedIndexChanged += new System.EventHandler(this.cmbStudentLevel_SelectedIndexChanged);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Tahoma", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(189)))), ((int)(((byte)(217)))), ((int)(((byte)(215)))));
            this.label4.Location = new System.Drawing.Point(451, 18);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(82, 17);
            this.label4.TabIndex = 14;
            this.label4.Text = ":  المستوى";
            // 
            // cmbStudentFaculty
            // 
            this.cmbStudentFaculty.FormattingEnabled = true;
            this.cmbStudentFaculty.Location = new System.Drawing.Point(535, 15);
            this.cmbStudentFaculty.Name = "cmbStudentFaculty";
            this.cmbStudentFaculty.Size = new System.Drawing.Size(121, 24);
            this.cmbStudentFaculty.TabIndex = 2;
            this.cmbStudentFaculty.SelectedIndexChanged += new System.EventHandler(this.cmbStudentFaculty_SelectedIndexChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Tahoma", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(189)))), ((int)(((byte)(217)))), ((int)(((byte)(215)))));
            this.label2.Location = new System.Drawing.Point(663, 15);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(57, 17);
            this.label2.TabIndex = 11;
            this.label2.Text = ":  الكلية";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Tahoma", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(189)))), ((int)(((byte)(217)))), ((int)(((byte)(215)))));
            this.label3.Location = new System.Drawing.Point(844, 15);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(60, 17);
            this.label3.TabIndex = 12;
            this.label3.Text = ":  الإسم";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Tahoma", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(189)))), ((int)(((byte)(217)))), ((int)(((byte)(215)))));
            this.label1.Location = new System.Drawing.Point(910, 15);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(116, 17);
            this.label1.TabIndex = 10;
            this.label1.Text = ":    الفلترة حسب";
            // 
            // txtStudentNameFilter
            // 
            this.txtStudentNameFilter.Location = new System.Drawing.Point(738, 12);
            this.txtStudentNameFilter.Name = "txtStudentNameFilter";
            this.txtStudentNameFilter.Size = new System.Drawing.Size(100, 23);
            this.txtStudentNameFilter.TabIndex = 1;
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.dgvStudents);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel2.ForeColor = System.Drawing.Color.Black;
            this.panel2.Location = new System.Drawing.Point(3, 72);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(1364, 544);
            this.panel2.TabIndex = 13;
            // 
            // dgvStudents
            // 
            this.dgvStudents.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvStudents.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvStudents.Location = new System.Drawing.Point(0, 0);
            this.dgvStudents.Name = "dgvStudents";
            this.dgvStudents.RowHeadersWidth = 51;
            this.dgvStudents.RowTemplate.Height = 26;
            this.dgvStudents.Size = new System.Drawing.Size(1364, 544);
            this.dgvStudents.TabIndex = 0;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.btnExportCsvStudents);
            this.panel1.Controls.Add(this.btnExportPdfStudents);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel1.ForeColor = System.Drawing.Color.Black;
            this.panel1.Location = new System.Drawing.Point(3, 616);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1364, 78);
            this.panel1.TabIndex = 12;
            // 
            // btnExportCsvStudents
            // 
            this.btnExportCsvStudents.ForeColor = System.Drawing.Color.Black;
            this.btnExportCsvStudents.Location = new System.Drawing.Point(380, 20);
            this.btnExportCsvStudents.Name = "btnExportCsvStudents";
            this.btnExportCsvStudents.Size = new System.Drawing.Size(143, 37);
            this.btnExportCsvStudents.TabIndex = 6;
            this.btnExportCsvStudents.Text = "exl تصدير";
            this.btnExportCsvStudents.UseVisualStyleBackColor = true;
            // 
            // btnExportPdfStudents
            // 
            this.btnExportPdfStudents.ForeColor = System.Drawing.Color.Black;
            this.btnExportPdfStudents.Location = new System.Drawing.Point(828, 20);
            this.btnExportPdfStudents.Name = "btnExportPdfStudents";
            this.btnExportPdfStudents.Size = new System.Drawing.Size(137, 37);
            this.btnExportPdfStudents.TabIndex = 5;
            this.btnExportPdfStudents.Text = "bdf تصدير";
            this.btnExportPdfStudents.UseVisualStyleBackColor = true;
            // 
            // tabEmployees
            // 
            this.tabEmployees.AccessibleName = "tabEmployees";
            this.tabEmployees.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(3)))), ((int)(((byte)(54)))), ((int)(((byte)(61)))));
            this.tabEmployees.Controls.Add(this.panel6);
            this.tabEmployees.Controls.Add(this.panel5);
            this.tabEmployees.Controls.Add(this.panel4);
            this.tabEmployees.Location = new System.Drawing.Point(4, 25);
            this.tabEmployees.Name = "tabEmployees";
            this.tabEmployees.Padding = new System.Windows.Forms.Padding(3);
            this.tabEmployees.Size = new System.Drawing.Size(1370, 697);
            this.tabEmployees.TabIndex = 1;
            this.tabEmployees.Text = "Employees";
            // 
            // panel6
            // 
            this.panel6.Controls.Add(this.dgvEmployees);
            this.panel6.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel6.Location = new System.Drawing.Point(3, 68);
            this.panel6.Name = "panel6";
            this.panel6.Size = new System.Drawing.Size(1364, 547);
            this.panel6.TabIndex = 16;
            // 
            // dgvEmployees
            // 
            this.dgvEmployees.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvEmployees.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvEmployees.Location = new System.Drawing.Point(0, 0);
            this.dgvEmployees.Name = "dgvEmployees";
            this.dgvEmployees.RowHeadersWidth = 51;
            this.dgvEmployees.RowTemplate.Height = 26;
            this.dgvEmployees.Size = new System.Drawing.Size(1364, 547);
            this.dgvEmployees.TabIndex = 0;
            // 
            // panel5
            // 
            this.panel5.Controls.Add(this.btnExportCsvEmployees);
            this.panel5.Controls.Add(this.btnExportPdfEmployees);
            this.panel5.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel5.Location = new System.Drawing.Point(3, 615);
            this.panel5.Name = "panel5";
            this.panel5.Size = new System.Drawing.Size(1364, 79);
            this.panel5.TabIndex = 15;
            // 
            // btnExportCsvEmployees
            // 
            this.btnExportCsvEmployees.Location = new System.Drawing.Point(420, 27);
            this.btnExportCsvEmployees.Name = "btnExportCsvEmployees";
            this.btnExportCsvEmployees.Size = new System.Drawing.Size(131, 29);
            this.btnExportCsvEmployees.TabIndex = 11;
            this.btnExportCsvEmployees.Text = "exl تصدير";
            this.btnExportCsvEmployees.UseVisualStyleBackColor = true;
            // 
            // btnExportPdfEmployees
            // 
            this.btnExportPdfEmployees.Location = new System.Drawing.Point(861, 27);
            this.btnExportPdfEmployees.Name = "btnExportPdfEmployees";
            this.btnExportPdfEmployees.Size = new System.Drawing.Size(117, 29);
            this.btnExportPdfEmployees.TabIndex = 10;
            this.btnExportPdfEmployees.Text = "bdf تصدير";
            this.btnExportPdfEmployees.UseVisualStyleBackColor = true;
            // 
            // panel4
            // 
            this.panel4.Controls.Add(this.label8);
            this.panel4.Controls.Add(this.label7);
            this.panel4.Controls.Add(this.label6);
            this.panel4.Controls.Add(this.label5);
            this.panel4.Controls.Add(this.txtEmpNameFilter);
            this.panel4.Controls.Add(this.cmbEmpRole);
            this.panel4.Controls.Add(this.cmbEmpBuilding);
            this.panel4.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel4.Location = new System.Drawing.Point(3, 3);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(1364, 59);
            this.panel4.TabIndex = 14;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(189)))), ((int)(((byte)(217)))), ((int)(((byte)(215)))));
            this.label8.Location = new System.Drawing.Point(790, 17);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(60, 17);
            this.label8.TabIndex = 16;
            this.label8.Text = ": المبنى";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(189)))), ((int)(((byte)(217)))), ((int)(((byte)(215)))));
            this.label7.Location = new System.Drawing.Point(991, 17);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(51, 17);
            this.label7.TabIndex = 15;
            this.label7.Text = ":  الدور";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(189)))), ((int)(((byte)(217)))), ((int)(((byte)(215)))));
            this.label6.Location = new System.Drawing.Point(1177, 17);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(64, 17);
            this.label6.TabIndex = 14;
            this.label6.Text = ":  الإسم ";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(189)))), ((int)(((byte)(217)))), ((int)(((byte)(215)))));
            this.label5.Location = new System.Drawing.Point(1247, 17);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(112, 17);
            this.label5.TabIndex = 13;
            this.label5.Text = ":  الفلترة حسب ";
            this.label5.Click += new System.EventHandler(this.label5_Click);
            // 
            // txtEmpNameFilter
            // 
            this.txtEmpNameFilter.Location = new System.Drawing.Point(1071, 14);
            this.txtEmpNameFilter.Name = "txtEmpNameFilter";
            this.txtEmpNameFilter.Size = new System.Drawing.Size(100, 23);
            this.txtEmpNameFilter.TabIndex = 1;
            this.txtEmpNameFilter.TextChanged += new System.EventHandler(this.txtEmpNameFilter_TextChanged);
            // 
            // cmbEmpRole
            // 
            this.cmbEmpRole.FormattingEnabled = true;
            this.cmbEmpRole.Location = new System.Drawing.Point(861, 14);
            this.cmbEmpRole.Name = "cmbEmpRole";
            this.cmbEmpRole.Size = new System.Drawing.Size(121, 24);
            this.cmbEmpRole.TabIndex = 2;
            this.cmbEmpRole.SelectedIndexChanged += new System.EventHandler(this.cmbEmpRole_SelectedIndexChanged);
            // 
            // cmbEmpBuilding
            // 
            this.cmbEmpBuilding.FormattingEnabled = true;
            this.cmbEmpBuilding.Location = new System.Drawing.Point(654, 14);
            this.cmbEmpBuilding.Name = "cmbEmpBuilding";
            this.cmbEmpBuilding.Size = new System.Drawing.Size(121, 24);
            this.cmbEmpBuilding.TabIndex = 3;
            this.cmbEmpBuilding.SelectedIndexChanged += new System.EventHandler(this.cmbEmpBuilding_SelectedIndexChanged);
            // 
            // tabRooms
            // 
            this.tabRooms.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(3)))), ((int)(((byte)(54)))), ((int)(((byte)(61)))));
            this.tabRooms.Controls.Add(this.panel9);
            this.tabRooms.Controls.Add(this.panel8);
            this.tabRooms.Controls.Add(this.panel7);
            this.tabRooms.Location = new System.Drawing.Point(4, 25);
            this.tabRooms.Name = "tabRooms";
            this.tabRooms.Size = new System.Drawing.Size(1370, 697);
            this.tabRooms.TabIndex = 2;
            this.tabRooms.Text = "Rooms";
            // 
            // panel9
            // 
            this.panel9.Controls.Add(this.label12);
            this.panel9.Controls.Add(this.label11);
            this.panel9.Controls.Add(this.label10);
            this.panel9.Controls.Add(this.cmbRoomBuilding);
            this.panel9.Controls.Add(this.cmbRoomStatus);
            this.panel9.Controls.Add(this.label9);
            this.panel9.Controls.Add(this.txtRoomNumberFilter);
            this.panel9.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel9.Location = new System.Drawing.Point(0, 0);
            this.panel9.Name = "panel9";
            this.panel9.Size = new System.Drawing.Size(1370, 67);
            this.panel9.TabIndex = 20;
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(189)))), ((int)(((byte)(217)))), ((int)(((byte)(215)))));
            this.label12.Location = new System.Drawing.Point(772, 25);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(66, 17);
            this.label12.TabIndex = 6;
            this.label12.Text = ": المباني";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(189)))), ((int)(((byte)(217)))), ((int)(((byte)(215)))));
            this.label11.Location = new System.Drawing.Point(976, 25);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(64, 17);
            this.label11.TabIndex = 5;
            this.label11.Text = ":  الحالة ";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(189)))), ((int)(((byte)(217)))), ((int)(((byte)(215)))));
            this.label10.Location = new System.Drawing.Point(1157, 25);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(90, 17);
            this.label10.TabIndex = 4;
            this.label10.Text = ":  رقم الغرفة";
            // 
            // cmbRoomBuilding
            // 
            this.cmbRoomBuilding.FormattingEnabled = true;
            this.cmbRoomBuilding.Location = new System.Drawing.Point(645, 22);
            this.cmbRoomBuilding.Name = "cmbRoomBuilding";
            this.cmbRoomBuilding.Size = new System.Drawing.Size(121, 24);
            this.cmbRoomBuilding.TabIndex = 1;
            this.cmbRoomBuilding.SelectedIndexChanged += new System.EventHandler(this.cmbRoomBuilding_SelectedIndexChanged);
            // 
            // cmbRoomStatus
            // 
            this.cmbRoomStatus.FormattingEnabled = true;
            this.cmbRoomStatus.Location = new System.Drawing.Point(849, 22);
            this.cmbRoomStatus.Name = "cmbRoomStatus";
            this.cmbRoomStatus.Size = new System.Drawing.Size(121, 24);
            this.cmbRoomStatus.TabIndex = 2;
            this.cmbRoomStatus.SelectedIndexChanged += new System.EventHandler(this.cmbRoomStatus_SelectedIndexChanged);
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(189)))), ((int)(((byte)(217)))), ((int)(((byte)(215)))));
            this.label9.Location = new System.Drawing.Point(1250, 25);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(112, 17);
            this.label9.TabIndex = 0;
            this.label9.Text = ":  الفلترة حسب ";
            // 
            // txtRoomNumberFilter
            // 
            this.txtRoomNumberFilter.Location = new System.Drawing.Point(1054, 22);
            this.txtRoomNumberFilter.Name = "txtRoomNumberFilter";
            this.txtRoomNumberFilter.Size = new System.Drawing.Size(100, 23);
            this.txtRoomNumberFilter.TabIndex = 3;
            // 
            // panel8
            // 
            this.panel8.Controls.Add(this.dgvRooms);
            this.panel8.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel8.Location = new System.Drawing.Point(0, 73);
            this.panel8.Name = "panel8";
            this.panel8.Size = new System.Drawing.Size(1370, 543);
            this.panel8.TabIndex = 19;
            // 
            // dgvRooms
            // 
            this.dgvRooms.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvRooms.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvRooms.Location = new System.Drawing.Point(0, 0);
            this.dgvRooms.Name = "dgvRooms";
            this.dgvRooms.RowHeadersWidth = 51;
            this.dgvRooms.RowTemplate.Height = 26;
            this.dgvRooms.Size = new System.Drawing.Size(1370, 543);
            this.dgvRooms.TabIndex = 0;
            this.dgvRooms.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvRooms_CellContentClick);
            // 
            // panel7
            // 
            this.panel7.Controls.Add(this.btnExportCsvRooms);
            this.panel7.Controls.Add(this.btnExportPdfRooms);
            this.panel7.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel7.Location = new System.Drawing.Point(0, 616);
            this.panel7.Name = "panel7";
            this.panel7.Size = new System.Drawing.Size(1370, 81);
            this.panel7.TabIndex = 18;
            // 
            // btnExportCsvRooms
            // 
            this.btnExportCsvRooms.Location = new System.Drawing.Point(318, 28);
            this.btnExportCsvRooms.Name = "btnExportCsvRooms";
            this.btnExportCsvRooms.Size = new System.Drawing.Size(152, 34);
            this.btnExportCsvRooms.TabIndex = 16;
            this.btnExportCsvRooms.Text = "exl تصدير";
            this.btnExportCsvRooms.UseVisualStyleBackColor = true;
            // 
            // btnExportPdfRooms
            // 
            this.btnExportPdfRooms.Location = new System.Drawing.Point(833, 28);
            this.btnExportPdfRooms.Name = "btnExportPdfRooms";
            this.btnExportPdfRooms.Size = new System.Drawing.Size(121, 34);
            this.btnExportPdfRooms.TabIndex = 15;
            this.btnExportPdfRooms.Text = "bdf تصدير";
            this.btnExportPdfRooms.UseVisualStyleBackColor = true;
            // 
            // tabFinancials
            // 
            this.tabFinancials.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(3)))), ((int)(((byte)(54)))), ((int)(((byte)(61)))));
            this.tabFinancials.Controls.Add(this.panel12);
            this.tabFinancials.Controls.Add(this.panel11);
            this.tabFinancials.Controls.Add(this.panel10);
            this.tabFinancials.ForeColor = System.Drawing.Color.Black;
            this.tabFinancials.Location = new System.Drawing.Point(4, 25);
            this.tabFinancials.Name = "tabFinancials";
            this.tabFinancials.Size = new System.Drawing.Size(1370, 697);
            this.tabFinancials.TabIndex = 3;
            this.tabFinancials.Text = "Financials";
            // 
            // panel12
            // 
            this.panel12.Controls.Add(this.label16);
            this.panel12.Controls.Add(this.label15);
            this.panel12.Controls.Add(this.label14);
            this.panel12.Controls.Add(this.label13);
            this.panel12.Controls.Add(this.dtpFinTo);
            this.panel12.Controls.Add(this.txtFinSearch);
            this.panel12.Controls.Add(this.dtpFinFrom);
            this.panel12.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel12.Location = new System.Drawing.Point(0, 0);
            this.panel12.Name = "panel12";
            this.panel12.Size = new System.Drawing.Size(1370, 60);
            this.panel12.TabIndex = 24;
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(189)))), ((int)(((byte)(217)))), ((int)(((byte)(215)))));
            this.label16.Location = new System.Drawing.Point(707, 17);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(41, 17);
            this.label16.TabIndex = 28;
            this.label16.Text = ": إلى";
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(189)))), ((int)(((byte)(217)))), ((int)(((byte)(215)))));
            this.label15.Location = new System.Drawing.Point(961, 16);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(86, 17);
            this.label15.TabIndex = 27;
            this.label15.Text = ": التاريخ من ";
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(189)))), ((int)(((byte)(217)))), ((int)(((byte)(215)))));
            this.label14.Location = new System.Drawing.Point(1165, 17);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(60, 17);
            this.label14.TabIndex = 26;
            this.label14.Text = ": الإسم ";
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(189)))), ((int)(((byte)(217)))), ((int)(((byte)(215)))));
            this.label13.Location = new System.Drawing.Point(1234, 17);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(112, 17);
            this.label13.TabIndex = 25;
            this.label13.Text = ":  الفلترة حسب ";
            // 
            // dtpFinTo
            // 
            this.dtpFinTo.Location = new System.Drawing.Point(494, 15);
            this.dtpFinTo.Name = "dtpFinTo";
            this.dtpFinTo.Size = new System.Drawing.Size(200, 23);
            this.dtpFinTo.TabIndex = 4;
            // 
            // txtFinSearch
            // 
            this.txtFinSearch.Location = new System.Drawing.Point(1059, 14);
            this.txtFinSearch.Name = "txtFinSearch";
            this.txtFinSearch.Size = new System.Drawing.Size(100, 23);
            this.txtFinSearch.TabIndex = 2;
            // 
            // dtpFinFrom
            // 
            this.dtpFinFrom.Location = new System.Drawing.Point(755, 14);
            this.dtpFinFrom.Name = "dtpFinFrom";
            this.dtpFinFrom.Size = new System.Drawing.Size(200, 23);
            this.dtpFinFrom.TabIndex = 3;
            // 
            // panel11
            // 
            this.panel11.Controls.Add(this.dgvFinancials);
            this.panel11.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel11.Location = new System.Drawing.Point(0, 66);
            this.panel11.Name = "panel11";
            this.panel11.Size = new System.Drawing.Size(1370, 542);
            this.panel11.TabIndex = 23;
            // 
            // dgvFinancials
            // 
            this.dgvFinancials.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvFinancials.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvFinancials.Location = new System.Drawing.Point(0, 0);
            this.dgvFinancials.Name = "dgvFinancials";
            this.dgvFinancials.RowHeadersWidth = 51;
            this.dgvFinancials.RowTemplate.Height = 26;
            this.dgvFinancials.Size = new System.Drawing.Size(1370, 542);
            this.dgvFinancials.TabIndex = 0;
            this.dgvFinancials.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvFinancials_CellContentClick);
            // 
            // panel10
            // 
            this.panel10.Controls.Add(this.btnExportPdfFinancial);
            this.panel10.Controls.Add(this.btnExportCsvFinancial);
            this.panel10.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel10.Location = new System.Drawing.Point(0, 608);
            this.panel10.Name = "panel10";
            this.panel10.Size = new System.Drawing.Size(1370, 89);
            this.panel10.TabIndex = 22;
            // 
            // btnExportPdfFinancial
            // 
            this.btnExportPdfFinancial.Location = new System.Drawing.Point(846, 27);
            this.btnExportPdfFinancial.Name = "btnExportPdfFinancial";
            this.btnExportPdfFinancial.Size = new System.Drawing.Size(126, 32);
            this.btnExportPdfFinancial.TabIndex = 20;
            this.btnExportPdfFinancial.Text = "bdf تصدير";
            this.btnExportPdfFinancial.UseVisualStyleBackColor = true;
            // 
            // btnExportCsvFinancial
            // 
            this.btnExportCsvFinancial.Location = new System.Drawing.Point(285, 27);
            this.btnExportCsvFinancial.Name = "btnExportCsvFinancial";
            this.btnExportCsvFinancial.Size = new System.Drawing.Size(111, 32);
            this.btnExportCsvFinancial.TabIndex = 21;
            this.btnExportCsvFinancial.Text = "exl تصدير";
            this.btnExportCsvFinancial.UseVisualStyleBackColor = true;
            // 
            // entityCommand1
            // 
            this.entityCommand1.CommandTimeout = 0;
            this.entityCommand1.CommandTree = null;
            this.entityCommand1.Connection = null;
            this.entityCommand1.EnablePlanCaching = true;
            this.entityCommand1.Transaction = null;
            // 
            // ReportsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(3)))), ((int)(((byte)(54)))), ((int)(((byte)(61)))));
            this.ClientSize = new System.Drawing.Size(1378, 726);
            this.Controls.Add(this.tabControlReports);
            this.Name = "ReportsForm";
            this.Text = "ReportsForm";
            this.Load += new System.EventHandler(this.ReportsForm_Load);
            this.tabControlReports.ResumeLayout(false);
            this.tabStudents.ResumeLayout(false);
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            this.panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvStudents)).EndInit();
            this.panel1.ResumeLayout(false);
            this.tabEmployees.ResumeLayout(false);
            this.panel6.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvEmployees)).EndInit();
            this.panel5.ResumeLayout(false);
            this.panel4.ResumeLayout(false);
            this.panel4.PerformLayout();
            this.tabRooms.ResumeLayout(false);
            this.panel9.ResumeLayout(false);
            this.panel9.PerformLayout();
            this.panel8.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvRooms)).EndInit();
            this.panel7.ResumeLayout(false);
            this.tabFinancials.ResumeLayout(false);
            this.panel12.ResumeLayout(false);
            this.panel12.PerformLayout();
            this.panel11.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvFinancials)).EndInit();
            this.panel10.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabControlReports;
        private System.Windows.Forms.TabPage tabStudents;
        private System.Windows.Forms.DataGridView dgvStudents;
        private System.Windows.Forms.TabPage tabEmployees;
        private System.Windows.Forms.TabPage tabRooms;
        private System.Windows.Forms.TabPage tabFinancials;
        private System.Windows.Forms.ComboBox cmbStudentFaculty;
        private System.Windows.Forms.TextBox txtStudentNameFilter;
        private System.Windows.Forms.ComboBox cmbEmpBuilding;
        private System.Windows.Forms.ComboBox cmbEmpRole;
        private System.Windows.Forms.TextBox txtEmpNameFilter;
        private System.Windows.Forms.DataGridView dgvEmployees;
        private System.Windows.Forms.ComboBox cmbRoomStatus;
        private System.Windows.Forms.ComboBox cmbRoomBuilding;
        private System.Windows.Forms.DataGridView dgvRooms;
        private System.Windows.Forms.Button btnExportCsvStudents;
        private System.Windows.Forms.Button btnExportPdfStudents;
        private System.Windows.Forms.TextBox txtRoomNumberFilter;
        private System.Windows.Forms.TextBox txtFinSearch;
        private System.Data.Entity.Core.EntityClient.EntityCommand entityCommand1;
        private System.Windows.Forms.Button btnExportCsvEmployees;
        private System.Windows.Forms.Button btnExportPdfEmployees;
        private System.Windows.Forms.Button btnExportCsvRooms;
        private System.Windows.Forms.Button btnExportPdfRooms;
        private System.Windows.Forms.Button btnExportCsvFinancial;
        private System.Windows.Forms.Button btnExportPdfFinancial;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.ComboBox cmbStudentLevel;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Panel panel6;
        private System.Windows.Forms.Panel panel5;
        private System.Windows.Forms.Panel panel9;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Panel panel8;
        private System.Windows.Forms.Panel panel7;
        private System.Windows.Forms.Panel panel12;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Panel panel11;
        private System.Windows.Forms.Panel panel10;
        private System.Windows.Forms.DataGridView dgvFinancials;
        private System.Windows.Forms.DateTimePicker dtpFinTo;
        private System.Windows.Forms.DateTimePicker dtpFinFrom;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.Label label15;
    }
}