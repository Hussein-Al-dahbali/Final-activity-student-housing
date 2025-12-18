using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.Entity; 

namespace StudentHousingMangemnt
{
    public partial class StudentsForm : Form
    {
      
        StudentHousingDBEntities context = new StudentHousingDBEntities();
     

        public StudentsForm()
        {
            InitializeComponent();

            InitializeAddStudentGrid();

            // 🔹 تفعيل RTL للواجهات
            dataGridViewStudents.RightToLeft = RightToLeft.Yes;
            dataGridViewAddStudent.RightToLeft = RightToLeft.Yes;

            LoadFaculties();
            LoadBuildings();

            // ربط الفلاتر
            txtNameFilter.TextChanged += FilterChanged;
            txtLevelFilter.TextChanged += FilterChanged;
            txtRoomFilter.TextChanged += FilterChanged;
            cmbFacultyFilter.SelectedIndexChanged += FilterChanged;
            cmbBuildingFilter.SelectedIndexChanged += FilterChanged;


            this.RightToLeft = RightToLeft.Yes;
            this.RightToLeftLayout = true;


        }

        private void StudentsForm_Load(object sender, EventArgs e)
        {
            LoadStudents();
        }
        /// <summary>
        /// ///////*************************************************************************
        /// </summary>
        private void LoadFaculties()
        {
            cmbFacultyFilter.Items.Clear();
            cmbFacultyFilter.Items.Add("الكل");
            cmbFacultyFilter.Items.AddRange(new object[]
            {
                "الهندسة", "الطب", "الآداب", "التربية", "الشريعة والقانون", "العلوم الإدارية"
            });
            cmbFacultyFilter.SelectedIndex = 0;
        }
        /// <summary>
        /// //////////////////////////////////////////////////******************
        /// </summary>
        private void LoadBuildings()
        {
            cmbBuildingFilter.Items.Clear();
            cmbBuildingFilter.Items.Add("الكل");

            var buildings = context.Buildings
                .Select(b => b.BuildingName)
                .ToList();

            cmbBuildingFilter.Items.AddRange(buildings.ToArray());
            cmbBuildingFilter.SelectedIndex = 0;
        }
        /**************************************************************************/

        // هذه الدالة الآن تربط DataGridView بمصدر بيانات قابل للتعديل
        private void LoadStudents()
        {
            // تحميل الطلاب مع الغرفة والمبنى
            context.Students.Include(s => s.Rooms).Include("Rooms.Buildings").Load();

        
            dataGridViewStudents.DataSource = context.Students.Local.ToBindingList();

            // إعادة تسمية الأعمدة للعرض بالعربية
            if (dataGridViewStudents.Columns.Contains("StudentID"))
            {
                dataGridViewStudents.Columns["StudentID"].HeaderText = "رقم_الطالب";
                dataGridViewStudents.Columns["StudentID"].ReadOnly = true;
            }
            if (dataGridViewStudents.Columns.Contains("StudentName"))
                dataGridViewStudents.Columns["StudentName"].HeaderText = "الاسم";
            if (dataGridViewStudents.Columns.Contains("Faculty"))
                dataGridViewStudents.Columns["Faculty"].HeaderText = "الكلية";
            if (dataGridViewStudents.Columns.Contains("Department"))
                dataGridViewStudents.Columns["Department"].HeaderText = "القسم";
            if (dataGridViewStudents.Columns.Contains("Level"))
                dataGridViewStudents.Columns["Level"].HeaderText = "المستوى";
            if (dataGridViewStudents.Columns.Contains("Status"))
                dataGridViewStudents.Columns["Status"].HeaderText = "الحالة";
            if (dataGridViewStudents.Columns.Contains("Phone"))
                dataGridViewStudents.Columns["Phone"].HeaderText = "الهاتف";

            // إضافة أعمدة "المبنى" و"الغرفة" إذا لم تكن موجودة
            if (!dataGridViewStudents.Columns.Contains("المبنى"))
                dataGridViewStudents.Columns.Add(new DataGridViewTextBoxColumn { Name = "المبنى", HeaderText = "المبنى" });
            if (!dataGridViewStudents.Columns.Contains("الغرفة"))
                dataGridViewStudents.Columns.Add(new DataGridViewTextBoxColumn { Name = "الغرفة", HeaderText = "الغرفة" });

            // تعبئة بيانات المبنى والغرفة
            foreach (DataGridViewRow r in dataGridViewStudents.Rows)
            {
                var s = r.DataBoundItem as Students;
                if (s != null)
                {
                    r.Cells["المبنى"].Value = s.Rooms?.Buildings?.BuildingName;
                    r.Cells["الغرفة"].Value = s.Rooms?.RoomNumber;
                }
            }

            // تنسيقات وRTL
            dataGridViewStudents.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewStudents.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewStudents.EnableHeadersVisualStyles = false;
            dataGridViewStudents.ColumnHeadersDefaultCellStyle.BackColor = Color.LightSteelBlue;
            dataGridViewStudents.ColumnHeadersDefaultCellStyle.Font = new Font("Tahoma", 10, FontStyle.Bold);
            dataGridViewStudents.DefaultCellStyle.Font = new Font("Tahoma", 9);
            dataGridViewStudents.AlternatingRowsDefaultCellStyle.BackColor = Color.AliceBlue;
            dataGridViewStudents.RightToLeft = RightToLeft.Yes;

            // إخفاء الأعمدة غير المرغوبة
            string[] allowedColumns =
            {
        "StudentID", "StudentName", "Faculty", "Department", "Level", "Status", "Phone",
        "المبنى", "الغرفة", "Edit", "Save", "Deactivate", "Activate"
    };
            foreach (DataGridViewColumn col in dataGridViewStudents.Columns.Cast<DataGridViewColumn>().ToList())
            {
                if (!allowedColumns.Contains(col.Name))
                    dataGridViewStudents.Columns.Remove(col);
            }

            // إضافة أزرار إذا لم تكن موجودة
            if (dataGridViewStudents.Columns["Edit"] == null)
                SetupDataGridViewButtons();

            // اجعل كل الأعمدة ReadOnly افتراضياً
            foreach (DataGridViewColumn col in dataGridViewStudents.Columns)
                col.ReadOnly = true;
        }
        /// <summary>
        /// ////////////************************************
        /// </summary>

        private void FormatDataGrid()
        {
            // لا حاجة لأن معظم التنسيقات تمت في LoadStudents
            dataGridViewStudents.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void FilterChanged(object sender, EventArgs e)
        {
            // استعلام أساسي يشمل الغرفة والمبنى
            var query = context.Students.Include(s => s.Rooms.Buildings).AsQueryable();

            // قراءة القيم من الفلاتر
            string name = txtNameFilter.Text.Trim();
            string faculty = cmbFacultyFilter.Text;
            string level = txtLevelFilter.Text.Trim();
            string building = cmbBuildingFilter.Text;
            string room = txtRoomFilter.Text.Trim();

            // تطبيق الفلاتر
            if (!string.IsNullOrEmpty(name))
                query = query.Where(s => s.StudentName.Contains(name));

            if (faculty != "الكل" && !string.IsNullOrEmpty(faculty))
                query = query.Where(s => s.Faculty == faculty);

            if (!string.IsNullOrEmpty(level))
                query = query.Where(s => s.Level.Contains(level));

            if (building != "الكل" && !string.IsNullOrEmpty(building))
                query = query.Where(s => s.Rooms.Buildings.BuildingName == building);

            if (!string.IsNullOrEmpty(room))
                query = query.Where(s => s.Rooms.RoomNumber.Contains(room));

            
            dataGridViewStudents.DataSource = query.ToList();

            // إعادة إضافة أعمدة "المبنى" و "الغرفة"
            if (!dataGridViewStudents.Columns.Contains("المبنى"))
                dataGridViewStudents.Columns.Add(new DataGridViewTextBoxColumn { Name = "المبنى", HeaderText = "المبنى" });
            if (!dataGridViewStudents.Columns.Contains("الغرفة"))
                dataGridViewStudents.Columns.Add(new DataGridViewTextBoxColumn { Name = "الغرفة", HeaderText = "الغرفة" });

            foreach (DataGridViewRow r in dataGridViewStudents.Rows)
            {
                var s = r.DataBoundItem as Students;
                if (s != null)
                {
                    r.Cells["المبنى"].Value = s.Rooms?.Buildings?.BuildingName;
                    r.Cells["الغرفة"].Value = s.Rooms?.RoomNumber;
                }
            }

            // محاذاة RTL
            foreach (DataGridViewColumn col in dataGridViewStudents.Columns)
            {
                col.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
                col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }

            // إخفاء الأعمدة غير المرغوبة
            string[] allowedColumns =
            {
        "StudentID", "StudentName", "Faculty", "Department", "Level", "Status", "Phone",
        "المبنى", "الغرفة", "Edit", "Save", "Deactivate", "Activate"
    };
            foreach (DataGridViewColumn col in dataGridViewStudents.Columns.Cast<DataGridViewColumn>().ToList())
            {
                if (!allowedColumns.Contains(col.Name))
                    dataGridViewStudents.Columns.Remove(col);
            }
        }


        /********************************************/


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

            var deactivateButton = new DataGridViewButtonColumn
            {
                HeaderText = "تعطيل",
                Name = "Deactivate",
                Text = "🚫 غادر",
                UseColumnTextForButtonValue = true,
                DefaultCellStyle = { BackColor = Color.LightCoral }
            };

            var activateButton = new DataGridViewButtonColumn
            {
                HeaderText = "تفعيل",
                Name = "Activate",
                Text = "✅ مقيم",
                UseColumnTextForButtonValue = true,
                DefaultCellStyle = { BackColor = Color.LightGreen }
            };

            dataGridViewStudents.Columns.Add(editButton);
            dataGridViewStudents.Columns.Add(saveButton);
            dataGridViewStudents.Columns.Add(deactivateButton);
            dataGridViewStudents.Columns.Add(activateButton);

            // نجعل DataGridView قابلاً للتحرير عمومًا، لكن الأعمدة مغلقة افتراضيًا
            dataGridViewStudents.ReadOnly = false;
        }



        /// <summary>
        /// //////////******************************************
        /// </summary>



        /// <summary>
        /// ///////////*******************
        /// </summary>
        private void InitializeAddStudentGrid()
        {
            dataGridViewAddStudent.AllowUserToAddRows = false;
            dataGridViewAddStudent.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewAddStudent.RowHeadersVisible = false;

            dataGridViewAddStudent.RightToLeft = RightToLeft.Yes;

            dataGridViewAddStudent.Columns.Add("الاسم", "الاسم");
            dataGridViewAddStudent.Columns.Add("الكلية", "الكلية");
            dataGridViewAddStudent.Columns.Add("القسم", "القسم");
            dataGridViewAddStudent.Columns.Add("المستوى", "المستوى");
            dataGridViewAddStudent.Columns.Add("الهاتف", "الهاتف");
            dataGridViewAddStudent.Columns.Add("الحالة", "الحالة");

            DataGridViewComboBoxColumn buildingColumn = new DataGridViewComboBoxColumn();
            buildingColumn.HeaderText = "المبنى";
            buildingColumn.Name = "المبنى";
            buildingColumn.DataSource = GetBuildings();
            dataGridViewAddStudent.Columns.Add(buildingColumn);

            DataGridViewComboBoxColumn roomColumn = new DataGridViewComboBoxColumn();
            roomColumn.HeaderText = "الغرفة";
            roomColumn.Name = "الغرفة";
            roomColumn.DataSource = GetRooms();
            dataGridViewAddStudent.Columns.Add(roomColumn);

            DataGridViewButtonColumn addButton = new DataGridViewButtonColumn();
            addButton.HeaderText = "إضافة";
            addButton.Name = "Add";
            addButton.Text = "➕ إضافة";
            addButton.UseColumnTextForButtonValue = true;
            addButton.DefaultCellStyle.BackColor = Color.LightGreen;
            dataGridViewAddStudent.Columns.Add(addButton);

            dataGridViewAddStudent.Rows.Add();

            // 🔹 محاذاة
            foreach (DataGridViewColumn col in dataGridViewAddStudent.Columns)
            {
                col.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
                col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }
        }


        /// <summary>
        /// //////////*****************************
        /// </summary>
        /// <returns></returns>
        private object GetBuildings()
        {
            using (var context = new StudentHousingDBEntities())
            {
                return context.Buildings.Select(b => b.BuildingName).ToList();
            }
        }
        /// <summary>
        /// /////////
        /// </summary>
        /// <returns></returns>
        private object GetRooms()
        {
            using (var context = new StudentHousingDBEntities())
            {
                return context.Rooms.Select(r => r.RoomNumber).ToList();
            }
        }
        /// <summary>
        /// ////////////
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void dataGridViewAddStudent_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        {
            if (dataGridViewAddStudent.CurrentCell.OwningColumn.Name == "المبنى" && e.Control is ComboBox comboBox)
            {
                comboBox.SelectedIndexChanged -= BuildingChanged;
                comboBox.SelectedIndexChanged += BuildingChanged;
            }
        }
        /// <summary>
        /// //////////////
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void BuildingChanged(object sender, EventArgs e)
        {
            ComboBox buildingCombo = sender as ComboBox;
            if (buildingCombo == null) return;

            string selectedBuilding = buildingCombo.SelectedItem?.ToString();
            if (string.IsNullOrEmpty(selectedBuilding)) return;

            using (var context = new StudentHousingDBEntities())
            {
                var rooms = context.Rooms
                    .Where(r => r.Buildings.BuildingName == selectedBuilding)
                    .Select(r => r.RoomNumber)
                    .ToList();

                var roomColumn = (DataGridViewComboBoxCell)dataGridViewAddStudent.CurrentRow.Cells["الغرفة"];
                roomColumn.DataSource = rooms;
            }
        }
        /// <summary>
        /// //////////////////////////////////
        /// </summary>

        private void StudentsForm_Activated(object sender, EventArgs e)
        {
            LoadFaculties();
            LoadBuildings();
            LoadStudents();
        }


        /// <summary>
        /// ///////////////////////////////////////////////////////////////////////////
        /// </summary>



        private void dataGridViewAddStudent_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            // التأكد أن المستخدم ضغط زر الإضافة
            if (dataGridViewAddStudent.Columns[e.ColumnIndex].Name != "Add") return;

            DataGridViewRow row = dataGridViewAddStudent.Rows[e.RowIndex];

            string name = row.Cells["الاسم"].Value?.ToString();
            string faculty = row.Cells["الكلية"].Value?.ToString();
            string department = row.Cells["القسم"].Value?.ToString();
            string level = row.Cells["المستوى"].Value?.ToString();
            string phone = row.Cells["الهاتف"].Value?.ToString();
            string status = row.Cells["الحالة"].Value?.ToString();
            string buildingName = row.Cells["المبنى"].Value?.ToString();
            string roomNumber = row.Cells["الغرفة"].Value?.ToString();

            // التحقق من البيانات
            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(faculty) ||
                string.IsNullOrWhiteSpace(department) || string.IsNullOrWhiteSpace(level) ||
                string.IsNullOrWhiteSpace(phone) || string.IsNullOrWhiteSpace(status) ||
                string.IsNullOrWhiteSpace(buildingName) || string.IsNullOrWhiteSpace(roomNumber))
            {
                MessageBox.Show("يرجى إدخال جميع البيانات قبل الإضافة!");
                return;
            }

            // التأكد من أن الحالة صحيحة لتجنب قيد CHECK
            if (status != "مقيم" && status != "غادر")
            {
                MessageBox.Show("الحالة يجب أن تكون إما 'مقيم' أو 'غادر'!");
                return;
            }

            try
            {
                // البحث عن الغرفة الصحيحة ضمن المبنى
                var room = context.Rooms.Include(r => r.Buildings)
                    .FirstOrDefault(r => r.RoomNumber == roomNumber && r.Buildings.BuildingName == buildingName);

                if (room == null)
                {
                    MessageBox.Show("الغرفة غير موجودة ضمن المبنى المحدد!");
                    return;
                }

                // إنشاء الطالب الجديد
                Students student = new Students
                {
                    StudentName = name,
                    Faculty = faculty,
                    Department = department,
                    Level = level,
                    Phone = phone,
                    Status = status,
                    RoomID = room.RoomID
                };
                if (String.IsNullOrWhiteSpace(phone) || !phone.All(Char.IsDigit)) {

                    MessageBox.Show("الرجاء إدخال رقم فقط في خانة رقم الجول!");
                    return;

                }

                context.Students.Add(student);
                context.SaveChanges();

                MessageBox.Show("تمت إضافة الطالب بنجاح!");

                // إعادة تحميل الطلاب
                LoadStudents();

                // تفريغ الصف بعد الإضافة
                foreach (DataGridViewCell cell in row.Cells)
                {
                    if (cell is DataGridViewTextBoxCell)
                        cell.Value = "";
                    else if (cell is DataGridViewComboBoxCell)
                        cell.Value = null;
                }
            }
            catch (Exception ex)
            {
                // عرض رسالة الخطأ للمستخدم بدون توقف البرنامج
                MessageBox.Show("حدث خطأ أثناء الإضافة: " + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void StudentsForm_Activated_1(object sender, EventArgs e)
        {
            LoadStudents();
        }

        private void dataGridViewStudents_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {

            if (e.RowIndex < 0) return;

            DataGridView dgv = sender as DataGridView;
            string columnName = dgv.Columns[e.ColumnIndex].Name;
            DataGridViewRow row = dgv.Rows[e.RowIndex];

            // نحصل على كائن الطالب المرتبط (إن كانت الـ DataSource هو قائمة Student أو BindingList<Student>)
            var studentObj = row.DataBoundItem as Students;

            // إذا لم يكن DataBoundItem من نوع Student (مثلاً عند نتائج FilterChanged) نحاول استخراج الـ ID
            Students studentEntity = null;
            if (studentObj != null)
            {
                // هذا هو الكائن المرتبط بنفس الـ context (في حال Local binding)
                studentEntity = studentObj;
            }
            else
            {
                // حاول استخراج ID من العمود Transaction style - fallback
                if (dgv.Columns.Contains("StudentID") && row.Cells["StudentID"].Value != null)
                {
                    int id = Convert.ToInt32(row.Cells["StudentID"].Value);
                    studentEntity = context.Students.FirstOrDefault(s => s.StudentID == id);
                }
                else if (dgv.Columns.Contains("رقم_الطالب") && row.Cells["رقم_الطالب"].Value != null)
                {
                    int id = Convert.ToInt32(row.Cells["رقم_الطالب"].Value);
                    studentEntity = context.Students.FirstOrDefault(s => s.StudentID == id);
                }
            }

            if (studentEntity == null) return;

            // ----------- عند الضغط Edit -----------
            if (columnName == "Edit")
            {
                // افتح الخلايا القابلة للتعديل للصف الحالي
                foreach (DataGridViewCell cell in row.Cells)
                {
                    var colName = cell.OwningColumn.Name;
                    // السماح بتحرير خصائص الطلاب (أسماء الخصائص بالإنجليزي لأنها خصائص الـ Entity)
                    if (colName == "StudentName" || colName == "Faculty" || colName == "Department" ||
                        colName == "Level" || colName == "Status" || colName == "Phone" ||
                        colName == "المبنى" || colName == "الغرفة")
                    {
                        cell.ReadOnly = false;
                        cell.Style.BackColor = Color.LightYellow;
                    }
                }

              
                    row.Cells["Save"].Style.BackColor = Color.LightGreen;
                

                return;
            }

            // ----------- عند الضغط Save -----------
            if (columnName == "Save")
            {
                try
                {
                    // قراءة القيم من خلايا الصف وتحديث الكائن studentEntity
                    // قد تكون الخلايا بأسماء الخصائص (StudentName, Faculty, ...) لذلك نتحقق من وجودها
                    if (dgv.Columns.Contains("StudentName"))
                        studentEntity.StudentName = row.Cells["StudentName"].Value?.ToString() ?? studentEntity.StudentName;

                    if (dgv.Columns.Contains("Faculty"))
                        studentEntity.Faculty = row.Cells["Faculty"].Value?.ToString() ?? studentEntity.Faculty;

                    if (dgv.Columns.Contains("Department"))
                        studentEntity.Department = row.Cells["Department"].Value?.ToString() ?? studentEntity.Department;

                    if (dgv.Columns.Contains("Level"))
                        studentEntity.Level = row.Cells["Level"].Value?.ToString() ?? studentEntity.Level;

                    if (dgv.Columns.Contains("Status"))
                        studentEntity.Status = row.Cells["Status"].Value?.ToString() ?? studentEntity.Status;

                    if (dgv.Columns.Contains("Phone"))
                        studentEntity.Phone = row.Cells["Phone"].Value?.ToString() ?? studentEntity.Phone;

                    // معالجة الغرفة: قراءة عمود "الغرفة" و (اختياري) "المبنى" ثم تحديث RoomID
                    string roomNumber = row.Cells["الغرفة"].Value?.ToString();
                    string buildingName = row.Cells["المبنى"].Value?.ToString();

                    if (!string.IsNullOrEmpty(roomNumber))
                    {
                        var room = context.Rooms.Include(r => r.Buildings)
                            .FirstOrDefault(r => r.RoomNumber == roomNumber &&
                                                (string.IsNullOrEmpty(buildingName) || r.Buildings.BuildingName == buildingName));
                        if (room != null)
                        {
                            studentEntity.RoomID = room.RoomID;
                        }
                        else
                        {
                            MessageBox.Show("الغرفة غير موجودة ضمن المبنى المحدد!", "تحقق", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                    }

                    context.SaveChanges();
                    MessageBox.Show("تم حفظ التعديلات بنجاح!");
                    // تحديث العرض
                    LoadStudents();

                    // إعادة قفل خلايا الصف وتلوينها
                    foreach (DataGridViewCell cell in row.Cells)
                    {
                        cell.ReadOnly = true;
                        cell.Style.BackColor = Color.White;
                    }

  


                }
                catch (Exception ex)
                {
                    MessageBox.Show("خطأ أثناء الحفظ: " + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

                return;
            }

            // ----------- تعطيل / تفعيل -----------
            if (columnName == "Deactivate")
            {
                var confirm = MessageBox.Show("هل تريد تغيير حالة هذا الطالب إلى غير مقيم؟", "تأكيد", MessageBoxButtons.YesNo);
                if (confirm == DialogResult.Yes)
                {
                    studentEntity.Status = "غادر";
                    context.SaveChanges();
                    LoadStudents();
                    MessageBox.Show("تم تغيير الحالة إلى غادر!");
                    LoadStudents();
                }
                return;
            }

            if (columnName == "Activate")
            {
                var confirm = MessageBox.Show("هل تريد تغيير حالة هذا الطالب إلى مقيم؟", "تأكيد", MessageBoxButtons.YesNo);
                if (confirm == DialogResult.Yes)
                {
                    studentEntity.Status = "مقيم";
                    context.SaveChanges();
                    LoadStudents();
                    MessageBox.Show("تم تغيير الحالة إلى مقيم!");
                    LoadStudents();
                }
                return;
            }
        }

   

    }
}
