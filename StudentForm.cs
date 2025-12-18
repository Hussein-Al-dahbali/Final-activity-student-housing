using System;
using System.Data.Entity;
using System.Linq;
using System.Windows.Forms;

namespace StudentHousingMangemnt
{
    public partial class StudentForm : Form
    {
        private StudentHousingDBEntities db = new StudentHousingDBEntities();
        bool sidbarExpand = true;

        public StudentForm()
        {
            InitializeComponent();
        }

        private void StudentForm_Load(object sender, EventArgs e)
        {
            // ضبط DataGridView
            FormatDataGrid();

            try
            {
                var buildings = db.Buildings
                                 .Select(b => b.BuildingName)
                                 .ToList();

                comboBuildings.DataSource = buildings;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading buildings: " + ex.Message);
            }

            // تحميل الطلبات الخاصة بالطالب
            if (!string.IsNullOrWhiteSpace(SignInForm.LoggedInEmail))
                LoadStudentRequests();
        }

      
        private void sidebarTimar_Tick(object sender, EventArgs e)
        {
            if (sidbarExpand)
            {
                sidebar.Width += 10;
                if (sidebar.Width >= 270)
                {
                    sidbarExpand = false;
                    sidebarTimar.Stop();
                }
            }
            else
            {
                sidebar.Width -= 10;
                if (sidebar.Width <= 57)
                {
                    sidbarExpand = true;
                    sidebarTimar.Stop();
                }
            }
        }

        private void button9_Click(object sender, EventArgs e)
        {
            sidebarTimar.Start();
        }

        // ===================== إرسال الطلب =====================
        private void btnSubmit_Click_1(object sender, EventArgs e)
        {
            // التحقق من تعبئة الحقول الأساسية
            if (string.IsNullOrWhiteSpace(txtStudentName.Text) ||
                string.IsNullOrWhiteSpace(txtUniversity.Text) ||
                string.IsNullOrWhiteSpace(txtFaculty.Text) ||
                string.IsNullOrWhiteSpace(txtDepartment.Text) ||
                string.IsNullOrWhiteSpace(txtMajor.Text) ||
                string.IsNullOrWhiteSpace(txtLevel.Text) ||
                string.IsNullOrWhiteSpace(txtPhone.Text) ||
                comboBuildings.SelectedItem == null)
            {
                MessageBox.Show("يرجى تعبئة جميع الحقول قبل إرسال الطلب.", "تحذير", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                RequestsComplaints req = new RequestsComplaints
                {
                    Type = "طلب",
                    Status = "قيد المراجعة",
                    Description = comboBuildings.SelectedItem.ToString().Trim(),
                    StudentName = txtStudentName.Text.Trim(),
                    University = txtUniversity.Text.Trim(),
                    Faculty = txtFaculty.Text.Trim(),
                    Department = txtDepartment.Text.Trim(),
                    Major = txtMajor.Text.Trim(),
                    Level = txtLevel.Text.Trim(),
                    Phone = txtPhone.Text.Trim(),
                    Email = SignInForm.LoggedInEmail, // البريد العام
                    RequestDate = DateTime.Now
                };

                db.RequestsComplaints.Add(req);
                db.SaveChanges();

                MessageBox.Show("تم إرسال الطلب بنجاح!", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // تصفير الحقول بعد الإرسال
                ClearFormFields();

                // إعادة تحميل الطلبات الخاصة بهذا الطالب
                LoadStudentRequests();
            }
            catch (Exception ex)
            {
                string error = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
                MessageBox.Show("خطأ: " + error, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ===================== تحميل جميع طلبات الطالب حسب البريد =====================
        private void LoadStudentRequests()
        {
            if (string.IsNullOrWhiteSpace(SignInForm.LoggedInEmail))
                return;

            string email = SignInForm.LoggedInEmail;

            var data = db.RequestsComplaints
                         .Where(r => r.Email == email)
                         .OrderByDescending(r => r.RequestDate)
                         .ToList()
                         .Select(r => new
                         {
                             رقم_الطلب = r.RequestID,
                             النوع = r.Type,
                             الوصف = r.Description,
                             الحالة = r.Status,
                             التاريخ = r.RequestDate.HasValue ? r.RequestDate.Value.ToString("yyyy/MM/dd HH:mm") : "",
                             الاسم = r.StudentName,
                             الجامعة = r.University,
                             الكلية = r.Faculty,
                             القسم = r.Department,
                             التخصص = r.Major,
                             المستوى = r.Level,
                             الهاتف = r.Phone,
                             الايميل = r.Email
                         })
                         .ToList();

            dataGridViewRequests.DataSource = data;

            FormatDataGrid();
        }

        // ===================== تنسيق DataGridView =====================
        private void FormatDataGrid()
        {
            dataGridViewRequests.RightToLeft = RightToLeft.Yes;
            dataGridViewRequests.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewRequests.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewRequests.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            foreach (DataGridViewColumn col in dataGridViewRequests.Columns)
            {
                col.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
                col.SortMode = DataGridViewColumnSortMode.NotSortable;
            }

            dataGridViewRequests.AllowUserToAddRows = false;
            dataGridViewRequests.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewRequests.MultiSelect = false;
            dataGridViewRequests.ReadOnly = true;
        }

        // ===================== تصفير الحقول =====================
        private void ClearFormFields()
        {
            txtStudentName.Text = "";
            txtUniversity.Text = "";
            txtFaculty.Text = "";
            txtDepartment.Text = "";
            txtMajor.Text = "";
            txtLevel.Text = "";
            txtPhone.Text = "";
          

            if (comboBuildings.Items.Count > 0)
                comboBuildings.SelectedIndex = 0;
        }

        private void StudentForm_Activated(object sender, EventArgs e)
        {
            // إعادة تحميل الطلبات عند تنشيط الفورم
            LoadStudentRequests();
        }

        private void dataGridViewRequests_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void label11_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void txtStudentName_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtMajor_TextChanged(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void txtDepartment_TextChanged(object sender, EventArgs e)
        {

        }

        private void label10_Click(object sender, EventArgs e)
        {

        }

        private void button14_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
