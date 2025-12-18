using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using System.Data.Entity; // مهم للـ Include() و Local
using System.Data.Entity.Infrastructure;

namespace StudentHousingMangemnt
{
    public partial class EmployeeForm : Form
    {
         StudentHousingDBEntities context = new StudentHousingDBEntities();
      

        public EmployeeForm()
        {
            InitializeComponent();

            InitializeAddEmployeeGrid();

            dataGridViewEmployees.RightToLeft = RightToLeft.Yes;
            dataGridViewAddEmployee.RightToLeft = RightToLeft.Yes;

            FillStatusCombo();
            FillBuildingCombo();

            // ربط الفلاتر
            txtNameFilter.TextChanged += FilterEmployeesChanged;
            cmbStatusFilter.SelectedIndexChanged += FilterEmployeesChanged;
            cmbBuildingFilter.SelectedIndexChanged += FilterEmployeesChanged;

     
       
                this.RightToLeft = RightToLeft.Yes;
                this.RightToLeftLayout = true;
      



        }

        private void EmployeeForm_Load(object sender, EventArgs e)
        {
            LoadEmployees();
        }

        private void FillStatusCombo()
        {
            cmbStatusFilter.Items.Clear();
            cmbStatusFilter.Items.Add("الكل");
            cmbStatusFilter.Items.Add("نشط");
            cmbStatusFilter.Items.Add("غير نشط");
            cmbStatusFilter.SelectedIndex = 0;
        }

        private void FillBuildingCombo()
        {
            var buildings = context.Buildings.Select(b => b.BuildingName).ToList();
            cmbBuildingFilter.Items.Clear();
            cmbBuildingFilter.Items.Add("الكل");
            cmbBuildingFilter.Items.AddRange(buildings.ToArray());
            cmbBuildingFilter.SelectedIndex = 0;
        }

        private void LoadEmployees()
        {
            context.Employees.Include(e => e.Buildings).Load();  
            dataGridViewEmployees.DataSource = context.Employees.Local.ToBindingList();

            // إعادة تسمية الأعمدة
            if (dataGridViewEmployees.Columns.Contains("EmployeeID"))
            {
                dataGridViewEmployees.Columns["EmployeeID"].HeaderText = "رقم_الموظف";
                dataGridViewEmployees.Columns["EmployeeID"].ReadOnly = true;
            }
            if (dataGridViewEmployees.Columns.Contains("EmployeeName"))
                dataGridViewEmployees.Columns["EmployeeName"].HeaderText = "الاسم";
            if (dataGridViewEmployees.Columns.Contains("Role"))
                dataGridViewEmployees.Columns["Role"].HeaderText = "الدور";
            if (dataGridViewEmployees.Columns.Contains("Phone"))
                dataGridViewEmployees.Columns["Phone"].HeaderText = "الهاتف";
            if (dataGridViewEmployees.Columns.Contains("Email"))
                dataGridViewEmployees.Columns["Email"].HeaderText = "البريد";
            if (dataGridViewEmployees.Columns.Contains("Status"))
                dataGridViewEmployees.Columns["Status"].HeaderText = "الحالة";

            // إضافة عمود المبنى إذا لم يكن موجودًا
            if (!dataGridViewEmployees.Columns.Contains("المبنى"))
                dataGridViewEmployees.Columns.Add(new DataGridViewTextBoxColumn { Name = "المبنى", HeaderText = "المبنى" });

            // تعبئة بيانات المبنى
            foreach (DataGridViewRow r in dataGridViewEmployees.Rows)
            {
                var emp = r.DataBoundItem as Employees;
                if (emp != null)
                    r.Cells["المبنى"].Value = emp.Buildings?.BuildingName ?? "غير محدد";
            }

            // إضافة أزرار إذا لم تكن موجودة
            if (dataGridViewEmployees.Columns["Edit"] == null)
                SetupDataGridViewButtons();

            // تنسيقات و RTL
            dataGridViewEmployees.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewEmployees.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewEmployees.EnableHeadersVisualStyles = false;
            dataGridViewEmployees.ColumnHeadersDefaultCellStyle.BackColor = Color.LightSteelBlue;
            dataGridViewEmployees.ColumnHeadersDefaultCellStyle.Font = new Font("Tahoma", 10, FontStyle.Bold);
            dataGridViewEmployees.DefaultCellStyle.Font = new Font("Tahoma", 9);
            dataGridViewEmployees.AlternatingRowsDefaultCellStyle.BackColor = Color.AliceBlue;
            dataGridViewEmployees.RightToLeft = RightToLeft.Yes;

            // إخفاء الأعمدة غير المرغوبة
            string[] allowedColumns = { "EmployeeID", "EmployeeName", "Role", "Phone", "Email", "Status", "المبنى", "Edit", "Save", "Deactivate", "Activate" };
            foreach (DataGridViewColumn col in dataGridViewEmployees.Columns.Cast<DataGridViewColumn>().ToList())
            {
                if (!allowedColumns.Contains(col.Name))
                    dataGridViewEmployees.Columns.Remove(col);
            }

            foreach (DataGridViewColumn col in dataGridViewEmployees.Columns)
                col.ReadOnly = true;
        }

        private void SetupDataGridViewButtons()
        {
            var editButton = new DataGridViewButtonColumn
            {
                HeaderText = "تعديل",
                Name = "Edit",
                Text = "✏️ تعديل",
                UseColumnTextForButtonValue = true
            };
            var saveButton = new DataGridViewButtonColumn
            {
                HeaderText = "حفظ",
                Name = "Save",
                Text = "💾 حفظ",
                UseColumnTextForButtonValue = true
            };
          
      

            dataGridViewEmployees.Columns.Add(editButton);
            dataGridViewEmployees.Columns.Add(saveButton);
      

            dataGridViewEmployees.ReadOnly = false;
        }
        public bool IsValidEmail(string email)
        {
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }



        private void dataGridViewEmployees_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridView dgv = sender as DataGridView;
            string columnName = dgv.Columns[e.ColumnIndex].Name;
            DataGridViewRow row = dgv.Rows[e.RowIndex];

            var emp = row.DataBoundItem as Employees;
            if (emp == null) return;

            if (columnName == "Edit")
            {
                foreach (DataGridViewCell cell in row.Cells)
                {
                    string col = cell.OwningColumn.Name;
                    if (col == "EmployeeName" || col == "Role" || col == "Phone" || col == "Email" || col == "Status" || col == "المبنى")
                    {
                        cell.ReadOnly = false;
                        cell.Style.BackColor = Color.LightYellow;
                    }
                }
           
                row.Cells["Save"].Style.BackColor = Color.LightGreen;
                return;
            }
            if (columnName == "Save")
            {
                if (e.RowIndex < 0) return;
                try
                {
                    // قراءة وتطهير القيم
                    string name = row.Cells["EmployeeName"].Value?.ToString().Trim();
                    string role = row.Cells["Role"].Value?.ToString().Trim();
                    string phone = row.Cells["Phone"].Value?.ToString().Trim();
                    string email = row.Cells["Email"].Value?.ToString().Trim();
                    string status = row.Cells["Status"].Value?.ToString().Trim();
                    string buildingName = row.Cells["المبنى"].Value?.ToString().Trim();

                    // Validation بسيطة
                    if (string.IsNullOrWhiteSpace(name))
                    {
                        MessageBox.Show("اسم الموظف مطلوب.");
                        return;
                    }
                    if (!string.IsNullOrEmpty(email) && !IsValidEmail(email))
                    {
                        MessageBox.Show("البريد الإلكتروني غير صحيح.");
                        return;
                    }

                    // تحديث الكائن
                    emp.EmployeeName = name ?? emp.EmployeeName;
                    emp.Role = role ?? emp.Role;
                    emp.Phone = phone ?? emp.Phone;
                    emp.Email = email ?? emp.Email;
                    emp.Status = status ?? emp.Status;

                    if (!string.IsNullOrEmpty(buildingName))
                    {
                        var building = context.Buildings.FirstOrDefault(b => b.BuildingName == buildingName);
                        if (building == null)
                        {
                            MessageBox.Show("المبنى غير موجود. الرجاء اختياره من القائمة.");
                            return;
                        }
                        emp.BuildingID = building.BuildingID;
                    }

                    // حفظ مع معالجة تعارض التزامن
                    context.SaveChanges();

                    // إعادة جعل الخلايا غير قابلة للتحرير وإزالة اللون 
                    foreach (DataGridViewCell cell in row.Cells)
                    {
                        cell.ReadOnly = true;
                        cell.Style.BackColor = dataGridViewEmployees.DefaultCellStyle.BackColor;
                    }
                    MessageBox.Show("تم حفظ التعديلات بنجاح!");
                
                }
                catch (DbUpdateConcurrencyException)
                {
                    MessageBox.Show("حدث تعارض عند حفظ البيانات — تم تحديث السجل من قِبل مستخدم آخر. أعد تحميل البيانات.");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("خطأ أثناء الحفظ: " + ex.Message);
                }
                return;
            }


        }

        private void InitializeAddEmployeeGrid()
        {
            dataGridViewAddEmployee.AllowUserToAddRows = false;
            dataGridViewAddEmployee.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewAddEmployee.RowHeadersVisible = false;

            dataGridViewAddEmployee.Columns.Clear();

            dataGridViewAddEmployee.Columns.Add("EmployeeName", "الاسم");
            var roleColumn = new DataGridViewComboBoxColumn
            {
                HeaderText = "الدور",
                Name = "Role",
                DataSource = new string[] { "مدير", "فني صيانة", "مشرف", "إداري" }
            };
            dataGridViewAddEmployee.Columns.Add(roleColumn);
            dataGridViewAddEmployee.Columns.Add("Phone", "الهاتف");
            dataGridViewAddEmployee.Columns.Add("Email", "البريد");

            var buildingColumn = new DataGridViewComboBoxColumn
            {
                HeaderText = "المبنى",
                Name = "Building",
                DataSource = context.Buildings.Select(b => b.BuildingName).ToList()
            };
            dataGridViewAddEmployee.Columns.Add(buildingColumn);

            var statusColumn = new DataGridViewComboBoxColumn
            {
                HeaderText = "الحالة",
                Name = "Status",
                DataSource = new string[] { "نشط", "غير نشط" }
            };
            dataGridViewAddEmployee.Columns.Add(statusColumn);

            var addButton = new DataGridViewButtonColumn
            {
                HeaderText = "إضافة",
                Name = "Add",
                Text = "➕ إضافة",
                UseColumnTextForButtonValue = true,
                DefaultCellStyle = { BackColor = Color.LightGreen }
            };
            dataGridViewAddEmployee.Columns.Add(addButton);

            dataGridViewAddEmployee.Rows.Add();

            foreach (DataGridViewColumn col in dataGridViewAddEmployee.Columns)
            {
                col.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
                col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }
        }

     

        private void FilterEmployeesChanged(object sender, EventArgs e)
        {
            string name = txtNameFilter.Text.Trim();
            string status = cmbStatusFilter.Text;
            string building = cmbBuildingFilter.Text;

            var query = context.Employees.Include(emp => emp.Buildings).AsQueryable();

            if (!string.IsNullOrEmpty(name))
                query = query.Where(emp => emp.EmployeeName.Contains(name));
            if (!string.IsNullOrEmpty(status) && status != "الكل")
                query = query.Where(emp => emp.Status == status);
            if (!string.IsNullOrEmpty(building) && building != "الكل")
                query = query.Where(emp => emp.Buildings.BuildingName == building);

            dataGridViewEmployees.DataSource = query.ToList();
            string[] allowedColumns = { "EmployeeID", "EmployeeName", "Role", "Phone", "Email", "Status", "المبنى", "Edit", "Save", "Deactivate", "Activate" };
            foreach (DataGridViewColumn col in dataGridViewEmployees.Columns.Cast<DataGridViewColumn>().ToList())
            {
                if (!allowedColumns.Contains(col.Name))
                    dataGridViewEmployees.Columns.Remove(col);
            }


            foreach (DataGridViewRow r in dataGridViewEmployees.Rows)
            {
                var emp = r.DataBoundItem as Employees;
                if (emp != null)
                    r.Cells["المبنى"].Value = emp.Buildings?.BuildingName ?? "غير محدد";
            }


        }

        private void dataGridViewAddEmployee_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

            if (e.RowIndex < 0) return;
            if (dataGridViewAddEmployee.Columns[e.ColumnIndex].Name != "Add") return;

            DataGridViewRow row = dataGridViewAddEmployee.Rows[e.RowIndex];

            string name = row.Cells["EmployeeName"].Value?.ToString();
            string role = row.Cells["Role"].Value?.ToString();
            string phone = row.Cells["Phone"].Value?.ToString();
            string email = row.Cells["Email"].Value?.ToString();
            string status = row.Cells["Status"].Value?.ToString();
            string buildingName = row.Cells["Building"].Value?.ToString();

            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(role) || string.IsNullOrWhiteSpace(buildingName))
            {
                MessageBox.Show("يرجى ملء جميع الحقول الأساسية (الاسم، الدور، المبنى).");
                return;
            }

            if (!string.IsNullOrEmpty(email) && !IsValidEmail(email))
            {
                MessageBox.Show("البريد الإلكتروني غير صحيح.");
                return;
            }

            var building = context.Buildings.FirstOrDefault(b => b.BuildingName == buildingName);
            if (building == null)
            {
                MessageBox.Show("المبنى المحدد غير موجود.");
                return;
            }

            Employees emp = new Employees
            {
                EmployeeName = name,
                Role = role,
                Phone = phone,
                Email = email,
                Status = status,
                BuildingID = building.BuildingID
            };

            if (String.IsNullOrWhiteSpace(phone) || !phone.All(Char.IsDigit))
            {

                MessageBox.Show("الرجاء إدخال رقم فقط في خانة رقم الجول!");
                return;

            }


            context.Employees.Add(emp);
            context.SaveChanges();
            MessageBox.Show("تم إضافة الموظف بنجاح!");
            LoadEmployees();

            // إعادة تهيئة الصف للإضافة الجديد
            foreach (DataGridViewCell cell in row.Cells)
            {
                cell.Value = null;
            }
        }

        private void EmployeeForm_Activated(object sender, EventArgs e)
        {
            LoadEmployees();

        }
    }
}
