using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;

namespace StudentHousingMangemnt
{
    public partial class RequestManegerForm : Form
    {
        private StudentHousingDBEntities context = new StudentHousingDBEntities();

        public RequestManegerForm()
        {
            InitializeComponent();
            this.RightToLeft = RightToLeft.Yes;
            this.RightToLeftLayout = true;

            SetupDataGridView();
            LoadRequests();
        }
        private void RequestManegerForm_Load(object sender, EventArgs e)
        {
            LoadRequests(); // يمكنك استدعاء الدالة لتحميل البيانات عند فتح الفورم
        }


        // ===================== إعداد DataGridView =====================
        private void SetupDataGridView()
        {
            dataGridViewRequests.Columns.Clear();
            dataGridViewRequests.AutoGenerateColumns = false;
            dataGridViewRequests.AllowUserToAddRows = false;

            // أعمدة البيانات
            dataGridViewRequests.Columns.Add(CreateTextColumn("RequestID", "رقم الطلب"));
            dataGridViewRequests.Columns.Add(CreateTextColumn("Type", "النوع"));
            dataGridViewRequests.Columns.Add(CreateTextColumn("Description", "الوصف"));
            dataGridViewRequests.Columns.Add(CreateTextColumn("Status", "الحالة"));
            dataGridViewRequests.Columns.Add(CreateTextColumn("RequestDate", "تاريخ الطلب"));
            dataGridViewRequests.Columns.Add(CreateTextColumn("StudentName", "اسم الطالب"));
            dataGridViewRequests.Columns.Add(CreateTextColumn("University", "الجامعة"));
            dataGridViewRequests.Columns.Add(CreateTextColumn("Faculty", "الكلية"));
            dataGridViewRequests.Columns.Add(CreateTextColumn("Department", "القسم"));
            dataGridViewRequests.Columns.Add(CreateTextColumn("Major", "التخصص"));
            dataGridViewRequests.Columns.Add(CreateTextColumn("Level", "المستوى"));
            dataGridViewRequests.Columns.Add(CreateTextColumn("Phone", "الهاتف"));
            dataGridViewRequests.Columns.Add(CreateTextColumn("Email", "البريد الإلكتروني"));

            // زر الموافقة
            DataGridViewButtonColumn approveButton = new DataGridViewButtonColumn();
            approveButton.HeaderText = "الموافقة";
            approveButton.Name = "btnApprove";
            approveButton.Text = "قبول";
            approveButton.UseColumnTextForButtonValue = true;
            dataGridViewRequests.Columns.Add(approveButton);

            // زر الرفض
            DataGridViewButtonColumn rejectButton = new DataGridViewButtonColumn();
            rejectButton.HeaderText = "الرفض";
            rejectButton.Name = "btnReject";
            rejectButton.Text = "رفض";
            rejectButton.UseColumnTextForButtonValue = true;
            dataGridViewRequests.Columns.Add(rejectButton);

            dataGridViewRequests.CellClick += DataGridViewRequests_CellClick;

            // تنسيق الأعمدة
            dataGridViewRequests.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewRequests.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewRequests.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewRequests.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewRequests.MultiSelect = false;
            dataGridViewRequests.ReadOnly = true;
        }

        // ===================== إنشاء عمود نصي =====================
        private DataGridViewTextBoxColumn CreateTextColumn(string dataProperty, string headerText)
        {
            return new DataGridViewTextBoxColumn
            {
                DataPropertyName = dataProperty,
                HeaderText = headerText,
                ReadOnly = true,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            };
        }

        // ===================== تحميل الطلبات =====================
        private void LoadRequests()
        {
            var requests = context.RequestsComplaints.ToList();
            dataGridViewRequests.DataSource = requests;
        }

        // ===================== التعامل مع نقر الأزرار =====================
        private void DataGridViewRequests_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var request = dataGridViewRequests.Rows[e.RowIndex].DataBoundItem as RequestsComplaints;
            if (request == null) return;

            // زر الموافقة
            if (dataGridViewRequests.Columns[e.ColumnIndex].Name == "btnApprove")
            {
                request.Status = "مقبول";
                context.SaveChanges();
                LoadRequests();

            }

            // زر الرفض
            if (dataGridViewRequests.Columns[e.ColumnIndex].Name == "btnReject")
            {
                request.Status = "مرفوض";
                context.SaveChanges();
                LoadRequests();
            }
        }

        private void dataGridViewRequests_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
