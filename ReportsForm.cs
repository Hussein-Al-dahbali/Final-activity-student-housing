using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.IO;
using System.Drawing.Printing;

namespace StudentHousingMangemnt
{
    public partial class ReportsForm : Form
    {
        private StudentHousingDBEntities context = new StudentHousingDBEntities();

        private DataGridView gridToPrint;
        private int printRowIndex = 0;

        public ReportsForm()
        {
            InitializeComponent();

            // ضبط اتجاه الصفحة كامل
            this.RightToLeft = RightToLeft.Yes;
            this.RightToLeftLayout = true;

            // تحميل أولي
            LoadStudents();
            LoadEmployees();
            LoadRooms();
            LoadFinancials();
            LoadFaculties();
            LoadLevels();
            LoadEmployeeRoles();
            LoadEmployeeBuildings();
            LoadRoomStatuses();
            LoadRoomBuildings();

            // أزرار التقارير

            btnExportCsvStudents.Click += (s, e) => ExportGridCsv(dgvStudents, "students_export.csv");
            btnExportPdfStudents.Click += (s, e) => ExportGridToPdfByPrint(dgvStudents, "students_export.pdf");

        
            btnExportCsvEmployees.Click += (s, e) => ExportGridCsv(dgvEmployees, "employees_export.csv");
            btnExportPdfEmployees.Click += (s, e) => ExportGridToPdfByPrint(dgvEmployees, "employees_export.pdf");

   
            btnExportCsvRooms.Click += (s, e) => ExportGridCsv(dgvRooms, "rooms_export.csv");
            btnExportPdfRooms.Click += (s, e) => ExportGridToPdfByPrint(dgvRooms, "rooms_export.pdf");

       
            btnExportCsvFinancial.Click += (s, e) => ExportGridCsv(dgvFinancials, "financials_export.csv");
            btnExportPdfFinancial.Click += (s, e) => ExportGridToPdfByPrint(dgvFinancials, "financials_export.pdf");

            // فلاتر
            txtStudentNameFilter.TextChanged += (s, e) => LoadStudents();
            cmbStudentFaculty.SelectedIndexChanged += (s, e) => LoadStudents();
          

            txtEmpNameFilter.TextChanged += (s, e) => LoadEmployees();
            cmbEmpRole.SelectedIndexChanged += (s, e) => LoadEmployees();
            cmbEmpBuilding.SelectedIndexChanged += (s, e) => LoadEmployees();

            txtRoomNumberFilter.TextChanged += (s, e) => LoadRooms();
            cmbRoomBuilding.SelectedIndexChanged += (s, e) => LoadRooms();
            cmbRoomStatus.SelectedIndexChanged += (s, e) => LoadRooms();

            dtpFinFrom.ValueChanged += (s, e) => LoadFinancials();
            dtpFinTo.ValueChanged += (s, e) => LoadFinancials();
    
            txtFinSearch.TextChanged += (s, e) => LoadFinancials();
        }

        // ============================================================
        // تحميل بيانات الطلاب
        // ============================================================
        private void LoadStudents()
        {
 
            string name = txtStudentNameFilter.Text.Trim();
            string faculty = cmbStudentFaculty.Text;

            var q = context.Students.AsQueryable();

            if (!string.IsNullOrEmpty(name))
                q = q.Where(s => s.StudentName.Contains(name));

            if (!string.IsNullOrEmpty(faculty) && faculty != "الكل")
                q = q.Where(s => s.Faculty == faculty);

            var list = q.Select(s => new
            {
                رقم_الطالب = s.StudentID,
                الاسم = s.StudentName,
                الكلية = s.Faculty,
                القسم = s.Department,
                المستوى = s.Level,
                الحالة = s.Status,
                الهاتف = s.Phone,
                المبنى = s.Rooms != null ? s.Rooms.Buildings.BuildingName : "غير محدد",
                الغرفة = s.Rooms != null ? s.Rooms.RoomNumber : ""
            }).ToList();

            dgvStudents.DataSource = list;
            StyleGrid(dgvStudents);
        }

        // ============================================================
        // تحميل الموظفين
        // ============================================================
        private void LoadEmployees()
        {
            string name = txtEmpNameFilter.Text.Trim();
            string role = cmbEmpRole.Text;
            string building = cmbEmpBuilding.Text;

            var q = context.Employees.AsQueryable();

            if (!string.IsNullOrEmpty(name))
                q = q.Where(e => e.EmployeeName.Contains(name));

            if (!string.IsNullOrEmpty(role) && role != "الكل")
                q = q.Where(e => e.Role == role);

            if (!string.IsNullOrEmpty(building) && building != "الكل")
                q = q.Where(e => e.Buildings.BuildingName == building);

            var list = q.Select(e => new
            {
                رقم_الموظف = e.EmployeeID,
                الاسم = e.EmployeeName,
                الدور = e.Role,
                الهاتف = e.Phone,
                البريد = e.Email,
                الحالة = e.Status,
                المبنى = e.Buildings != null ? e.Buildings.BuildingName : "غير محدد"
            }).ToList();

            dgvEmployees.DataSource = list;
            StyleGrid(dgvEmployees);
        }

        // ============================================================
        // تحميل الغرف
        // ============================================================
        private void LoadRooms()
        {
            string roomNo = txtRoomNumberFilter.Text.Trim();
            string building = cmbRoomBuilding.Text;
            string status = cmbRoomStatus.Text;

            var q = context.Rooms.AsQueryable();

            if (!string.IsNullOrEmpty(roomNo))
                q = q.Where(r => r.RoomNumber.Contains(roomNo));

            if (!string.IsNullOrEmpty(building) && building != "الكل")
                q = q.Where(r => r.Buildings.BuildingName == building);

            if (!string.IsNullOrEmpty(status) && status != "الكل")
                q = q.Where(r => r.Status == status);

            var list = q.Select(r => new
            {
                رقم_الغرفة = r.RoomNumber,
                المبنى = r.Buildings != null ? r.Buildings.BuildingName : "غير محدد",
                السعة = r.Capacity,
                الحالة = r.Status
            }).ToList();

            dgvRooms.DataSource = list;
            StyleGrid(dgvRooms);
        }

        // ============================================================
        // تحميل المعاملات المالية
        // ============================================================
        private void LoadFinancials()

        {
            DateTime from = dtpFinFrom.Value.Date;
            DateTime to = dtpFinTo.Value.Date.AddDays(1).AddTicks(-1);
       
            string search = txtFinSearch.Text.Trim();

            var q = context.FinancialTransactions.Where(t => t.TransactionDate >= from && t.TransactionDate <= to);

          

            if (!string.IsNullOrEmpty(search))
                q = q.Where(t =>
                    (t.Description != null && t.Description.Contains(search)) ||
                    (t.Students != null && t.Students.StudentName.Contains(search)) ||
                    (t.Employees != null && t.Employees.EmployeeName.Contains(search))
                );

            var list = q.Select(t => new
            {
                رقم_المعاملة = t.TransactionID,
                التاريخ = t.TransactionDate,
                النوع = t.TransactionType,
                المبلغ = t.Amount,
                الطالب = t.Students != null ? t.Students.StudentName : "",
                الموظف = t.Employees!= null ? t.Employees.EmployeeName : "",
                البيان = t.Description
            }).ToList();

            dgvFinancials.DataSource = list;
            StyleGrid(dgvFinancials);
        }

        // ============================================================
        // تنسيق DataGridView RTL كامل
        // ============================================================
        private void StyleGrid(DataGridView dgv)
        {
          
            dgv.RightToLeft = RightToLeft.Yes;

   
            dgv.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

      
            dgv.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

          
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(30, 144, 255);
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Tahoma", 10, FontStyle.Bold);

            dgv.EnableHeadersVisualStyles = false;
            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(240, 248, 255);
            dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(173, 216, 230);
            dgv.DefaultCellStyle.SelectionForeColor = Color.Black;

            dgv.RowHeadersVisible = false;
            dgv.ReadOnly = true;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        }

        // ============================================================
        // تصدير CSV
        // ============================================================
        private void ExportGridCsv(DataGridView dgv, string defaultFileName)
        {
            if (dgv.DataSource == null)
            {
                MessageBox.Show("لا توجد بيانات للتصدير.");
                return;
            }

            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "CSV files (*.csv)|*.csv|All files (*.*)|*.*";
                sfd.FileName = defaultFileName;
                if (sfd.ShowDialog() != DialogResult.OK) return;

                try
                {
                    var sb = new StringBuilder();
                    var headers = dgv.Columns.Cast<DataGridViewColumn>()
                        .Where(c => c.Visible)
                        .Select(c => EscapeCsv(c.HeaderText));
                    sb.AppendLine(string.Join(",", headers));

                    foreach (DataGridViewRow row in dgv.Rows)
                    {
                        if (row.IsNewRow) continue;
                        var cells = row.Cells.Cast<DataGridViewCell>()
                            .Where(c => c.OwningColumn.Visible)
                            .Select(c => EscapeCsv(c.Value?.ToString() ?? ""));
                        sb.AppendLine(string.Join(",", cells));
                    }

                    File.WriteAllText(sfd.FileName, sb.ToString(), Encoding.UTF8);
                    MessageBox.Show("تم التصدير بنجاح.");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("خطأ أثناء التصدير: " + ex.Message);
                }
            }
        }

        private string EscapeCsv(string s)
        {
            if (s.Contains(",") || s.Contains("\"") || s.Contains("\n"))
                return $"\"{s.Replace("\"", "\"\"")}\"";
            return s;
        }

        // ============================================================
        // طباعة PDF عبر PrintDocument
        // ============================================================
        private void ExportGridToPdfByPrint(DataGridView dgv, string filename)
        {
            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "PDF file (*.pdf)|*.pdf";
                sfd.FileName = filename;
                if (sfd.ShowDialog() != DialogResult.OK) return;

                gridToPrint = dgv;
                printRowIndex = 0;

                try
                {
                    var pd = new PrintDocument();
                    pd.PrintPage += PrintDocument1_PrintPage;

                    var ps = new PrinterSettings();
                    var pdfPrinter = PrinterSettings.InstalledPrinters.Cast<string>()
                        .FirstOrDefault(p => p.Contains("Microsoft Print to PDF"));

                    if (pdfPrinter == null)
                    {
                        MessageBox.Show("لم يتم العثور على طابعة PDF.");
                        return;
                    }

                    ps.PrinterName = pdfPrinter;
                    ps.PrintToFile = true;

                    var pi = typeof(PrinterSettings).GetProperty("PrintFileName");
                    pi?.SetValue(ps, sfd.FileName, null);

                    pd.PrinterSettings = ps;

                    pd.Print();
                    MessageBox.Show("تم حفظ PDF بنجاح.");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("خطأ PDF: " + ex.Message);
                }
            }
        }

        private void PrintDocument1_PrintPage(object sender, PrintPageEventArgs e)
        {
            if (gridToPrint == null) return;

            int left = e.MarginBounds.Left;
            int top = e.MarginBounds.Top;
            int rowHeight = 25;
            var font = new Font("Tahoma", 9);

            int x = left;

            foreach (DataGridViewColumn col in gridToPrint.Columns)
            {
                if (!col.Visible) continue;
                int colWidth = col.Width;
                Rectangle r = new Rectangle(x, top, colWidth, rowHeight);
                e.Graphics.FillRectangle(Brushes.LightGray, r);
                e.Graphics.DrawRectangle(Pens.Black, r);
                e.Graphics.DrawString(col.HeaderText, font, Brushes.Black, r);
                x += colWidth;
            }

            top += rowHeight;

            while (printRowIndex < gridToPrint.Rows.Count)
            {
                if (gridToPrint.Rows[printRowIndex].IsNewRow) { printRowIndex++; continue; }

                x = left;
                foreach (DataGridViewColumn col in gridToPrint.Columns)
                {
                    if (!col.Visible) continue;
                    int colWidth = col.Width;
                    Rectangle r = new Rectangle(x, top, colWidth, rowHeight);
                    e.Graphics.DrawRectangle(Pens.Black, r);
                    string text = gridToPrint.Rows[printRowIndex].Cells[col.Index].Value?.ToString() ?? "";
                    e.Graphics.DrawString(text, font, Brushes.Black, r);
                    x += colWidth;
                }

                top += rowHeight;
                printRowIndex++;

                if (top > e.MarginBounds.Bottom)
                {
                    e.HasMorePages = true;
                    return;
                }
            }

            e.HasMorePages = false;
            printRowIndex = 0;
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);
            context.Dispose();
        }

        private void ReportsForm_Load(object sender, EventArgs e)
        {
       
        }

        private void cmbStudentFaculty_SelectedIndexChanged(object sender, EventArgs e)
        {
            FilterStudentsByFaculty();
        }
        private void LoadFaculties()
        {
            using (var context = new StudentHousingDBEntities())
            {
                var faculties = context.Students
                    .Where(s => s.Faculty != null)
                    .Select(s => s.Faculty)
                    .Distinct()
                    .ToList();

                faculties.Insert(0, "الكل");

                cmbStudentFaculty.DataSource = faculties;
            }
        }
        private void FilterStudentsByFaculty()
        {
            using (var context = new StudentHousingDBEntities())
            {
                var query = context.Students.AsQueryable();

           
                if (cmbStudentFaculty.SelectedIndex > 0)
                {
                    string faculty = cmbStudentFaculty.SelectedItem.ToString();
                    query = query.Where(s => s.Faculty == faculty);
                }

                dgvStudents.DataSource = query
                    .Select(s => new
                    {
                        رقم_الطالب = s.StudentID,
                        الاسم = s.StudentName,
                        الجامعة = s.University,
                        الكلية = s.Faculty,
                        القسم = s.Department,
                        المستوى = s.Level,
                        الهاتف = s.Phone,
                        البريد = s.Email,
                        الحالة = s.Status
                    })
                    .ToList();
            }
        }
        private void LoadLevels()
        {
            // المستويات ثابتة: من الأول إلى الخامس
            List<string> levels = new List<string>()
    {
        "الكل",
        "المستوى الأول",
        "المستوى الثاني",
        "المستوى الثالث",
        "المستوى الرابع",
        "المستوى الخامس"
    };

            cmbStudentLevel.DataSource = levels;
        }
        private void FilterStudentsByLevel()
        {
            using (var context = new StudentHousingDBEntities())
            {
                var query = context.Students.AsQueryable();


                if (cmbStudentLevel.SelectedIndex > 0) 
                {
                    string level = cmbStudentLevel.SelectedItem.ToString();
                    query = query.Where(s => s.Level == level);
                }

                dgvStudents.DataSource = query
                    .Select(s => new
                    {
                        رقم_الطالب = s.StudentID,
                        الاسم = s.StudentName,
                        الكلية = s.Faculty,
                        القسم = s.Department,
                        المستوى = s.Level,
                        الحالة = s.Status,
                        الهاتف = s.Phone,
                        المبنى = s.Rooms != null ? s.Rooms.Buildings.BuildingName : "غير محدد",
                        الغرفة = s.Rooms != null ? s.Rooms.RoomNumber : ""
                    })
                    .ToList();
            }
        }

        private void cmbStudentLevel_SelectedIndexChanged(object sender, EventArgs e)
        {
            FilterStudentsByLevel();

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void txtEmpNameFilter_TextChanged(object sender, EventArgs e)
        {

        }

        private void cmbEmpBuilding_SelectedIndexChanged(object sender, EventArgs e)
        {
            FilterEmployeesByBuilding();
        }
        private void LoadEmployeeRoles()
        {

            var roles = context.Employees
                               .Select(e => e.Role)
                               .Distinct()
                               .ToList();

            roles.Insert(0, "الكل"); 

            cmbEmpRole.DataSource = roles;
        }
        private void FilterEmployeesByRole()
        {
            var q = context.Employees.AsQueryable();

       
            if (cmbEmpRole.SelectedIndex > 0) 
            {
                string role = cmbEmpRole.SelectedItem.ToString();
                q = q.Where(e => e.Role == role);
            }

            dgvEmployees.DataSource = q.Select(e => new
            {
                رقم_الموظف = e.EmployeeID,
                الاسم = e.EmployeeName,
                الدور = e.Role,
                الهاتف = e.Phone,
                البريد = e.Email,
                الحالة = e.Status,
                المبنى = e.Buildings != null ? e.Buildings.BuildingName : "غير محدد"
            })
            .ToList();
        }

        private void cmbEmpRole_SelectedIndexChanged(object sender, EventArgs e)
        {
            FilterEmployeesByRole();
        }

        private void LoadEmployeeBuildings()
        {
            var buildings = context.Buildings
                                   .Select(b => b.BuildingName)
                                   .Distinct()
                                   .ToList();

            buildings.Insert(0, "الكل"); 

            cmbEmpBuilding.DataSource = buildings;
        }
        private void FilterEmployeesByBuilding()
        {
            var q = context.Employees.AsQueryable();

            if (cmbEmpBuilding.SelectedIndex > 0) 
            {
                string buildingName = cmbEmpBuilding.SelectedItem.ToString();
                q = q.Where(e => e.Buildings.BuildingName == buildingName);
            }

            dgvEmployees.DataSource = q.Select(e => new
            {
                رقم_الموظف = e.EmployeeID,
                الاسم = e.EmployeeName,
                الدور = e.Role,
                الهاتف = e.Phone,
                البريد = e.Email,
                الحالة = e.Status,
                المبنى = e.Buildings != null ? e.Buildings.BuildingName : "غير محدد"
            }).ToList();
        }

        private void cmbRoomBuilding_SelectedIndexChanged(object sender, EventArgs e)
        {
            FilterRoomsByBuilding();
        }

        private void LoadRoomStatuses()
        {
            var statuses = context.Rooms
                                  .Select(r => r.Status)
                                  .Distinct()
                                  .ToList();

            statuses.Insert(0, "الكل"); // خيار عرض كل الغرف
            cmbRoomStatus.DataSource = statuses;
        }

     
        private void FilterRooms()
        {
            var q = context.Rooms.AsQueryable();

        
            if (cmbRoomStatus.SelectedIndex > 0) 
            {
                string status = cmbRoomStatus.SelectedItem.ToString();
                q = q.Where(r => r.Status == status);
            }

            dgvRooms.DataSource = q.Select(r => new
            {
                رقم_الغرفة = r.RoomNumber,
                المبنى = r.Buildings != null ? r.Buildings.BuildingName : "غير محدد",
                السعة = r.Capacity,
                الحالة = r.Status
            }).ToList();
        }

        private void cmbRoomStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            FilterRooms();
        }
     
        private void LoadRoomBuildings()
        {
            var buildings = context.Buildings
                                   .Select(b => b.BuildingName)
                                   .ToList();

            buildings.Insert(0, "الكل"); 
            cmbRoomBuilding.DataSource = buildings;
        }

   
        private void FilterRoomsByBuilding()
        {
            var q = context.Rooms.AsQueryable();

            if (cmbRoomBuilding.SelectedIndex > 0) 
            {
                string buildingName = cmbRoomBuilding.SelectedItem.ToString();
                q = q.Where(r => r.Buildings.BuildingName == buildingName);
            }

            dgvRooms.DataSource = q.Select(r => new
            {
                رقم_الغرفة = r.RoomNumber,
                المبنى = r.Buildings != null ? r.Buildings.BuildingName : "غير محدد",
                السعة = r.Capacity,
                الحالة = r.Status
            }).ToList();
        }

        private void dgvFinancials_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dgvRooms_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
