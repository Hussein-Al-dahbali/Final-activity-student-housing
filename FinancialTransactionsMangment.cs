using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Windows.Forms;
using System.Drawing;

namespace StudentHousingMangemnt
{
    public partial class FinancialTransactionsForm : Form
    {
        public FinancialTransactionsForm()
        {
            InitializeComponent();

            SetupFilterControls();
            LoadCombos();
            LoadTransactions();
      
            dataGridViewTransactions.RightToLeft = RightToLeft.Yes;
            dataGridViewTransactions.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridViewTransactions.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

            this.RightToLeft = RightToLeft.Yes;
            this.RightToLeftLayout = true;


            btnSearch.Click += BtnSearch_Click;
            btnReset.Click += BtnReset_Click;
            btnAdd.Click += BtnAdd_Click;

   
     
        }


        private void SetupFilterControls()
        {
           
            cmbAddType.Items.Clear();
            cmbAddType.Items.AddRange(new object[] { "رسوم طالب", "راتب موظف", "مصاريف صيانة" });
            cmbAddType.SelectedIndex = 0;

            cmbFilterType.Items.Clear();
            cmbFilterType.Items.Add("الكل");
            cmbFilterType.Items.AddRange(new object[] { "رسوم طالب", "راتب موظف", "مصاريف صيانة" });
            cmbFilterType.SelectedIndex = 0;

            // تواريخ افتراضية
            dtpFrom.Value = DateTime.Today.AddMonths(-1);
            dtpTo.Value = DateTime.Today;
        }

        private void LoadCombos()
        {
            using (var ctx = new StudentHousingDBEntities())
            {
          
                var students = ctx.Students
                    .Select(s => new { s.StudentID, s.StudentName })
                    .OrderBy(s => s.StudentName)
                    .ToList();

                var studentItems = new List<ComboItem>();
                studentItems.Add(new ComboItem { Id = null, Text = "الكل" });
                foreach (var s in students)
                    studentItems.Add(new ComboItem { Id = s.StudentID, Text = $"{s.StudentID} - {s.StudentName}" });

                cmbFilterStudent.DataSource = studentItems.ToList();
                cmbFilterStudent.DisplayMember = "Text";
                cmbFilterStudent.ValueMember = "Id";

      
                var addStudentItems = new List<ComboItem>();
                addStudentItems.Add(new ComboItem { Id = null, Text = "غير محدد" });
                foreach (var s in students)
                    addStudentItems.Add(new ComboItem { Id = s.StudentID, Text = $"{s.StudentID} - {s.StudentName}" });

                cmbAddStudent.DataSource = addStudentItems;
                cmbAddStudent.DisplayMember = "Text";
                cmbAddStudent.ValueMember = "Id";

           
                var employees = ctx.Employees
                    .Select(e => new { e.EmployeeID, e.EmployeeName })
                    .OrderBy(e => e.EmployeeName)
                    .ToList();

                var empItems = new List<ComboItem>();
                empItems.Add(new ComboItem { Id = null, Text = "الكل" });
                foreach (var em in employees)
                    empItems.Add(new ComboItem { Id = em.EmployeeID, Text = $"{em.EmployeeID} - {em.EmployeeName}" });

                cmbFilterEmployee.DataSource = empItems.ToList();
                cmbFilterEmployee.DisplayMember = "Text";
                cmbFilterEmployee.ValueMember = "Id";

                // للإضافة
                var addEmpItems = new List<ComboItem>();
                addEmpItems.Add(new ComboItem { Id = null, Text = "غير محدد" });
                foreach (var em in employees)
                    addEmpItems.Add(new ComboItem { Id = em.EmployeeID, Text = $"{em.EmployeeID} - {em.EmployeeName}" });

                cmbAddEmployee.DataSource = addEmpItems;
                cmbAddEmployee.DisplayMember = "Text";
                cmbAddEmployee.ValueMember = "Id";
            }
        }

   
        private void LoadTransactions()
        {
            using (var ctx = new StudentHousingDBEntities())
            {
       
                var data = ctx.FinancialTransactions
                    .Select(t => new
                    {
                        TransactionID = t.TransactionID,
                        StudentID = t.StudentID,
                        StudentName = t.StudentID != null ? t.Students.StudentName : null,
                        EmployeeID = t.EmployeeID,
                        EmployeeName = t.EmployeeID != null ? t.Employees.EmployeeName : null,
                        Amount = t.Amount,
                        TransactionType = t.TransactionType,
                        TransactionDate = t.TransactionDate,
                        Description = t.Description
                    })
                    .OrderByDescending(t => t.TransactionDate)
                    .ToList();

              
                dataGridViewTransactions.DataSource = data;

                FormatTransactionsGrid();
            }
        }

        private void FormatTransactionsGrid()

        {


            dataGridViewTransactions.RightToLeft = RightToLeft.Yes;

          
            dataGridViewTransactions.ColumnHeadersDefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleRight;

         
            dataGridViewTransactions.DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleRight;

         
            dataGridViewTransactions.AlternatingRowsDefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleRight;
        
            dataGridViewTransactions.AllowUserToAddRows = false;
            dataGridViewTransactions.RowHeadersVisible = false;
            dataGridViewTransactions.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewTransactions.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewTransactions.EnableHeadersVisualStyles = false;
            dataGridViewTransactions.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(20, 25, 72);
            dataGridViewTransactions.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dataGridViewTransactions.ColumnHeadersDefaultCellStyle.Font = new Font("Tahoma", 9, FontStyle.Bold);
            dataGridViewTransactions.DefaultCellStyle.Font = new Font("Tahoma", 9);
            dataGridViewTransactions.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(240, 248, 255);

      
            if (dataGridViewTransactions.Columns.Contains("Edit") == false)
            {
            
                var editCol = new DataGridViewButtonColumn() { HeaderText = "تعديل", Name = "Edit", Text = "✏️ تعديل", UseColumnTextForButtonValue = true };
                var saveCol = new DataGridViewButtonColumn() { HeaderText = "حفظ", Name = "Save", Text = "💾 حفظ", UseColumnTextForButtonValue = true };
                var deleteCol = new DataGridViewButtonColumn() { HeaderText = "حذف", Name = "Delete", Text = "🗑 حذف", UseColumnTextForButtonValue = true };

                dataGridViewTransactions.Columns.Add(editCol);
                dataGridViewTransactions.Columns.Add(saveCol);
                dataGridViewTransactions.Columns.Add(deleteCol);
            }

         
            if (dataGridViewTransactions.Columns.Contains("TransactionID"))
                dataGridViewTransactions.Columns["TransactionID"].HeaderText = "رقم العملية";
            if (dataGridViewTransactions.Columns.Contains("StudentName"))
                dataGridViewTransactions.Columns["StudentName"].HeaderText = "اسم الطالب";
            if (dataGridViewTransactions.Columns.Contains("EmployeeName"))
                dataGridViewTransactions.Columns["EmployeeName"].HeaderText = "اسم الموظف";
            if (dataGridViewTransactions.Columns.Contains("Amount"))
                dataGridViewTransactions.Columns["Amount"].HeaderText = "المبلغ";
            if (dataGridViewTransactions.Columns.Contains("TransactionType"))
                dataGridViewTransactions.Columns["TransactionType"].HeaderText = "نوع العملية";
            if (dataGridViewTransactions.Columns.Contains("TransactionDate"))
                dataGridViewTransactions.Columns["TransactionDate"].HeaderText = "التاريخ";
            if (dataGridViewTransactions.Columns.Contains("Description"))
                dataGridViewTransactions.Columns["Description"].HeaderText = "الوصف";

           
            if (dataGridViewTransactions.Columns.Contains("TransactionID"))
                dataGridViewTransactions.Columns["TransactionID"].ReadOnly = true;
            if (dataGridViewTransactions.Columns.Contains("TransactionDate"))
                dataGridViewTransactions.Columns["TransactionDate"].ReadOnly = true;

            // محاذاة وأشكال رقمية
            if (dataGridViewTransactions.Columns.Contains("Amount"))
                dataGridViewTransactions.Columns["Amount"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            foreach (DataGridViewColumn col in dataGridViewTransactions.Columns)
            {
                col.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
                col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }

        }

        // ====== إضافة معاملة جديدة ======
        private void BtnAdd_Click(object sender, EventArgs e)
        {
           
            decimal amount;
            if (!decimal.TryParse(txtAddAmount.Text.Trim(), out amount) || amount <= 0)
            {
                MessageBox.Show("الرجاء إدخال مبلغ صالح أكبر من صفر.", "تحقق من المبلغ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string txType = cmbAddType.Text;
            if (string.IsNullOrEmpty(txType))
            {
                MessageBox.Show("اختر نوع العملية.", "تحقق", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int? studentId = (cmbAddStudent.SelectedItem as ComboItem)?.Id;
            int? employeeId = (cmbAddEmployee.SelectedItem as ComboItem)?.Id;

            // قواعد: رسوم طالب -> يجب اختيار طالب، راتب موظف -> يجب اختيار موظف
            if (txType == "رسوم طالب" && studentId == null)
            {
                MessageBox.Show("الرجاء اختيار طالب لهذه العملية.", "تحقق", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (txType == "راتب موظف" && employeeId == null)
            {
                MessageBox.Show("الرجاء اختيار موظف لهذه العملية.", "تحقق", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (var ctx = new StudentHousingDBEntities())
                {
                    var t = new FinancialTransactions
                    {
                        StudentID = studentId,
                        EmployeeID = employeeId,
                        Amount = amount,
                        TransactionType = txType,
                        TransactionDate = dtpAddDate.Value,
                        Description = txtAddDesc.Text?.Trim()
                    };

                    ctx.FinancialTransactions.Add(t);
                    ctx.SaveChanges();
                }

                MessageBox.Show("تم إضافة المعاملة بنجاح!", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearAddForm();
                LoadCombos();   
                LoadTransactions(); // إعادة تحميل الجدول
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ أثناء الإضافة: " + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearAddForm()
        {
            cmbAddStudent.SelectedIndex = 0;
            cmbAddEmployee.SelectedIndex = 0;
            txtAddAmount.Clear();
            cmbAddType.SelectedIndex = 0;
            dtpAddDate.Value = DateTime.Now;
            txtAddDesc.Clear();
        }

        // ====== فلترة وبحث ======
        private void BtnSearch_Click(object sender, EventArgs e)
        {
            ApplyFilters();
        }

        private void BtnReset_Click(object sender, EventArgs e)
        {
            cmbFilterType.SelectedIndex = 0;
            cmbFilterStudent.SelectedIndex = 0;
            cmbFilterEmployee.SelectedIndex = 0;
            dtpFrom.Value = DateTime.Today.AddMonths(-1);
            dtpTo.Value = DateTime.Today;
            LoadTransactions();
        }

        private void ApplyFilters()
        {
            using (var ctx = new StudentHousingDBEntities())
            {
                var q = ctx.FinancialTransactions.AsQueryable();

                // نوع العملية
                if (cmbFilterType.Text != "الكل")
                    q = q.Where(t => t.TransactionType == cmbFilterType.Text);

                // طالب
                int? selStudent = (cmbFilterStudent.SelectedItem as ComboItem)?.Id;
                if (selStudent != null)
                    q = q.Where(t => t.StudentID == selStudent);

                // موظف
                int? selEmployee = (cmbFilterEmployee.SelectedItem as ComboItem)?.Id;
                if (selEmployee != null)
                    q = q.Where(t => t.EmployeeID == selEmployee);

                // نطاق التاريخ
                DateTime from = dtpFrom.Value.Date;
                DateTime to = dtpTo.Value.Date.AddDays(1).AddSeconds(-1);
                q = q.Where(t => t.TransactionDate >= from && t.TransactionDate <= to);

                var data = q.Select(t => new
                {
                    TransactionID = t.TransactionID,
                    StudentID = t.StudentID,
                    StudentName = t.StudentID != null ? t.Students.StudentName : null,
                    EmployeeID = t.EmployeeID,
                    EmployeeName = t.EmployeeID != null ? t.Employees.EmployeeName : null,
                    Amount = t.Amount,
                    TransactionType = t.TransactionType,
                    TransactionDate = t.TransactionDate,
                    Description = t.Description
                }).OrderByDescending(t => t.TransactionDate).ToList();

                dataGridViewTransactions.DataSource = data;
                FormatTransactionsGrid();
            }
        }

      


        private bool TryExtractId(string text, out int id)
        {
            id = 0;
            if (string.IsNullOrEmpty(text)) return false;
            var parts = text.Split(new[] { '-' }, 2);
            int x;
            if (parts.Length >= 1 && int.TryParse(parts[0].Trim(), out x))
            {
                id = x;
                return true;
            }
            return false;
        }

        // ===== فئة مساعدة للقوائم المنسدلة =====
        private class ComboItem
        {
            public int? Id { get; set; }
            public string Text { get; set; }
            public override string ToString() => Text;
        }

        private void btnAdd_Click_1(object sender, EventArgs e)
        {

        }

        private void cmbAddEmployee_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void btnSearch_Click_1(object sender, EventArgs e)
        {

        }

        private void cmbFilterType_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void dtpTo_ValueChanged(object sender, EventArgs e)
        {

        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void dtpFrom_ValueChanged(object sender, EventArgs e)
        {

        }

        private void cmbFilterEmployee_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void label10_Click(object sender, EventArgs e)
        {

        }

        private void btnReset_Click_1(object sender, EventArgs e)
        {

        }

        private void FinancialTransactionsForm_Load(object sender, EventArgs e)
        {

        }
      

        private void labelTotalStudentFees_Click(object sender, EventArgs e)
        {

        }
       
        private void labelTotalSalaries_Click(object sender, EventArgs e)
        {

        }

        private void labelTotalMaintenance_Click(object sender, EventArgs e)
        {

        }

        private void label11_Click(object sender, EventArgs e)
        {

        }

        private void label13_Click(object sender, EventArgs e)
        {

        }
        private void LoadFinancialTotals()
        {
            using (var context = new StudentHousingDBEntities())
            {
                // إجمالي رسوم الطلاب
                decimal totalStudentFees = context.FinancialTransactions
                    .Where(t => t.TransactionType == "رسوم طالب")
                    .Sum(t => (decimal?)t.Amount) ?? 0;
                labelTotalStudentFees.Text = "إجمالي رسوم الطلاب: " + totalStudentFees.ToString("N2") + " ريال";

                // إجمالي الرواتب
                decimal totalSalaries = context.FinancialTransactions
                    .Where(t => t.TransactionType == "راتب موظف")
                    .Sum(t => (decimal?)t.Amount) ?? 0;
                labelTotalSalaries.Text = "إجمالي الرواتب: " + totalSalaries.ToString("N2") + " ريال";

                // إجمالي مصاريف الصيانة
                decimal totalMaintenance = context.FinancialTransactions
                    .Where(t => t.TransactionType == "مصاريف صيانة")
                    .Sum(t => (decimal?)t.Amount) ?? 0;
                labelTotalMaintenance.Text = "إجمالي مصاريف الصيانة: " + totalMaintenance.ToString("N2") + " ريال";

                // الباقي = إجمالي رسوم الطلاب - (الرواتب + مصاريف الصيانة)
                decimal balance = totalStudentFees - (totalSalaries + totalMaintenance);
                labelBalance.Text = "الباقي: " + balance.ToString("N2") + " ريال";
            }
        }

     

        private void FinancialTransactionsForm_Activated_1(object sender, EventArgs e)
        {
            LoadFinancialTotals();
        }

        private void dataGridViewTransactions_CellContentClick_2(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            string colName = dataGridViewTransactions.Columns[e.ColumnIndex].Name;
            var row = dataGridViewTransactions.Rows[e.RowIndex];

            int txId = Convert.ToInt32(row.Cells["TransactionID"].Value);

            using (var ctx = new StudentHousingDBEntities())
            {
                var tx = ctx.FinancialTransactions.FirstOrDefault(t => t.TransactionID == txId);
                if (tx == null) return;

               
                if (colName == "Edit")
                {
                    foreach (DataGridViewCell cell in row.Cells)
                    {
                        // أسماء أعمدة العرض
                        var col = cell.OwningColumn.Name;
                        if (col != "TransactionID" && col != "TransactionDate" && col != "Edit" && col != "Save" && col != "Delete")
                        {
                            cell.ReadOnly = false;
                            cell.Style.BackColor = Color.LightYellow;
                        }
                    }
                    row.Cells["Save"].Value = "💾 حفظ";
                    row.Cells["Save"].Style.BackColor = Color.LightGreen;
                }
                // ================== حفظ التعديلات ==================
                else if (colName == "Save")
                {
                    try
                    {

                        string studentName = row.Cells["StudentName"].Value?.ToString();
                        string employeeName = row.Cells["EmployeeName"].Value?.ToString();

                        // محاولة العثور على الـ StudentID الجديد (إن غير)
                        if (!string.IsNullOrEmpty(studentName))
                        {
                            // إذا الخلية تحتوي "ID - Name" نحاول استخراج id
                            int parsedId;
                            if (TryExtractId(studentName, out parsedId))
                                tx.StudentID = parsedId;
                            else
                            {
                                // محاولة البحث بالاسم
                                var s = ctx.Students.FirstOrDefault(st => st.StudentName == studentName);
                                tx.StudentID = s != null ? (int?)s.StudentID : null;
                            }
                        }
                        else tx.StudentID = null;

                        if (!string.IsNullOrEmpty(employeeName))
                        {
                            int parsedEmp;
                            if (TryExtractId(employeeName, out parsedEmp))
                                tx.EmployeeID = parsedEmp;
                            else
                            {
                                var em = ctx.Employees.FirstOrDefault(emp => emp.EmployeeName == employeeName);
                                tx.EmployeeID = em != null ? (int?)em.EmployeeID : null;
                            }
                        }
                        else tx.EmployeeID = null;

                        // مبلغ
                        decimal amount;
                        if (!decimal.TryParse(row.Cells["Amount"].Value?.ToString(), out amount) || amount <= 0)
                        {
                            MessageBox.Show("المبلغ غير صالح.", "تحقق", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                        tx.Amount = amount;

                        // نوع العملية - تحقق
                        string type = row.Cells["TransactionType"].Value?.ToString();
                        if (string.IsNullOrEmpty(type) || !(type == "رسوم طالب" || type == "راتب موظف" || type == "مصاريف صيانة"))
                        {
                            MessageBox.Show("نوع العملية غير صالح. استخدم: رسوم طالب، راتب موظف، مصاريف صيانة", "تحقق", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                        tx.TransactionType = type;

                        // الوصف
                        tx.Description = row.Cells["Description"].Value?.ToString();

                        // لا نغيّر التاريخ هنا (قراءة فقط)، إن أردت تعديله أضف دعم له

                        ctx.SaveChanges();
                        MessageBox.Show("تم حفظ التعديلات بنجاح.", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        // إعادة تلوين وإقفال خلايا الصف
                        foreach (DataGridViewCell cell in row.Cells)
                        {
                            cell.ReadOnly = true;
                            cell.Style.BackColor = Color.White;
                        }
                        row.Cells["Save"].Value = "";
                        LoadTransactions();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("خطأ أثناء الحفظ: " + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                // ================== حذف السجل ==================
                else if (colName == "Delete")
                {
                    var confirm = MessageBox.Show("هل تريد حذف هذه المعاملة نهائياً؟", "تأكيد", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (confirm == DialogResult.Yes)
                    {
                        try
                        {
                            ctx.FinancialTransactions.Remove(tx);
                            ctx.SaveChanges();
                            MessageBox.Show("تم حذف المعاملة.", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            LoadTransactions();
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show("حدث خطأ أثناء الحذف: " + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
        }
    }
}
