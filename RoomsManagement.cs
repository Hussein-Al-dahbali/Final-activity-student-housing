using System;
using System.Data.Entity;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace StudentHousingMangemnt
{
    public partial class RoomsManagement : Form
    {
        private StudentHousingDBEntities context = new StudentHousingDBEntities();
        private BindingSource roomsBinding = new BindingSource();

        public RoomsManagement()
        {
            InitializeComponent();

            InitializeAddRoomGrid();
            SetupRoomGrid();

            LoadBuildings();
            LoadRooms();
    



            dataGridViewRooms.CellContentClick += dataGridViewRooms_CellContentClick;
            dataGridViewAddRooms.CellContentClick += dataGridViewAddRooms_CellContentClick;

            dataGridViewRooms.RightToLeft = RightToLeft.Yes;
            dataGridViewAddRooms.RightToLeft = RightToLeft.Yes;
        }

        private void LoadBuildings()
        {
            var buildingNames = context.Buildings.Select(b => b.BuildingName).ToList();

            // تحديث عمود ComboBox في AddRoomGrid
            foreach (DataGridViewRow row in dataGridViewAddRooms.Rows)
            {
                if (dataGridViewAddRooms.Columns["BuildingName"] is DataGridViewComboBoxColumn)
                {
                    var combo = row.Cells["BuildingName"] as DataGridViewComboBoxCell;
                    if (combo != null) combo.DataSource = buildingNames;
                }
            }
        }

        private void LoadRooms()
        {
            context.Rooms.Include(r => r.Buildings).Load();
            roomsBinding.DataSource = context.Rooms.Local.ToBindingList();
            dataGridViewRooms.DataSource = roomsBinding;

            // إضافة عمود المبنى إذا لم يكن موجود
            if (!dataGridViewRooms.Columns.Contains("BuildingName"))
                dataGridViewRooms.Columns.Add(new DataGridViewTextBoxColumn { Name = "BuildingName", HeaderText = "المبنى" });

            // تعبئة بيانات المبنى
            foreach (DataGridViewRow row in dataGridViewRooms.Rows)
            {
                var room = row.DataBoundItem as Rooms;
                if (room != null && room.Buildings != null)
                    row.Cells["BuildingName"].Value = room.Buildings.BuildingName;
            }

            // إعادة تسمية الأعمدة
            if (dataGridViewRooms.Columns.Contains("RoomID")) dataGridViewRooms.Columns["RoomID"].Visible = false;
            if (dataGridViewRooms.Columns.Contains("RoomNumber")) dataGridViewRooms.Columns["RoomNumber"].HeaderText = "رقم الغرفة";
            if (dataGridViewRooms.Columns.Contains("Capacity")) dataGridViewRooms.Columns["Capacity"].HeaderText = "السعة";
            if (dataGridViewRooms.Columns.Contains("Status")) dataGridViewRooms.Columns["Status"].HeaderText = "الحالة";

            foreach (DataGridViewColumn col in dataGridViewRooms.Columns)
            {
                col.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
                col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }
        }

        private void SetupRoomGrid()
        {
            dataGridViewRooms.Columns.Clear();
            dataGridViewRooms.AutoGenerateColumns = false;

            dataGridViewRooms.Columns.Add(new DataGridViewTextBoxColumn { Name = "RoomID", DataPropertyName = "RoomID", Visible = false });
            dataGridViewRooms.Columns.Add(new DataGridViewTextBoxColumn { Name = "RoomNumber", DataPropertyName = "RoomNumber", HeaderText = "رقم الغرفة" });
            dataGridViewRooms.Columns.Add(new DataGridViewTextBoxColumn { Name = "BuildingName", HeaderText = "المبنى" });
            dataGridViewRooms.Columns.Add(new DataGridViewTextBoxColumn { Name = "Capacity", DataPropertyName = "Capacity", HeaderText = "السعة" });
            dataGridViewRooms.Columns.Add(new DataGridViewTextBoxColumn { Name = "Status", DataPropertyName = "Status", HeaderText = "الحالة" });

            AddRoomGridButtons();

            // تنسيقات
            dataGridViewRooms.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewRooms.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewRooms.EnableHeadersVisualStyles = false;
            dataGridViewRooms.ColumnHeadersDefaultCellStyle.Font = new Font("Tahoma", 10, FontStyle.Bold);
            dataGridViewRooms.DefaultCellStyle.Font = new Font("Tahoma", 9);
            dataGridViewRooms.AlternatingRowsDefaultCellStyle.BackColor = Color.AliceBlue;
        }

        private void AddRoomGridButtons()
        {
            if (dataGridViewRooms.Columns["Edit"] == null)
            {
                dataGridViewRooms.Columns.Add(new DataGridViewButtonColumn { Name = "Edit", HeaderText = "تعديل", Text = "✏ تعديل", UseColumnTextForButtonValue = true });
                dataGridViewRooms.Columns.Add(new DataGridViewButtonColumn { Name = "Save", HeaderText = "حفظ", Text = "💾 حفظ", UseColumnTextForButtonValue = true });
                dataGridViewRooms.Columns.Add(new DataGridViewButtonColumn { Name = "Deactivate", HeaderText = "تعطيل", Text = "❌ تعطيل", UseColumnTextForButtonValue = true });
                dataGridViewRooms.Columns.Add(new DataGridViewButtonColumn { Name = "Activate", HeaderText = "تفعيل", Text = "✔ متاحة", UseColumnTextForButtonValue = true });
            }
        }

        private void dataGridViewRooms_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow row = dataGridViewRooms.Rows[e.RowIndex];
            var room = row.DataBoundItem as Rooms;
            if (row.Cells["BuildingName"].Value != null)
            {
                string buildingName = row.Cells["BuildingName"].Value.ToString();
                var building = context.Buildings.FirstOrDefault(b => b.BuildingName == buildingName);
                if (building != null) room.BuildingID = building.BuildingID;
            }
            if (room == null) return;

            string columnName = dataGridViewRooms.Columns[e.ColumnIndex].Name;

            if (columnName == "Edit")
            {
                foreach (DataGridViewCell cell in row.Cells)
                {
                    if (cell.OwningColumn.Name != "RoomID" && cell.OwningColumn.Name != "Edit" &&
                        cell.OwningColumn.Name != "Save" && cell.OwningColumn.Name != "Deactivate" &&
                        cell.OwningColumn.Name != "Activate")
                    {
                        cell.ReadOnly = false;
                        cell.Style.BackColor = Color.LightYellow;
                    }
                }
            }
            else if (columnName == "Save")
            {
                try
                {
                    // تحديث المبنى في الكائن Room
                    if (row.Cells["BuildingName"].Value != null)
                    {
                        string buildingName = row.Cells["BuildingName"].Value.ToString();
                        var building = context.Buildings.FirstOrDefault(b => b.BuildingName == buildingName);
                        if (building != null) room.BuildingID = building.BuildingID;
                    }

                    context.SaveChanges();
                    MessageBox.Show("✅ تم حفظ التعديلات بنجاح!");
                    LoadRooms();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("❌ خطأ أثناء الحفظ: " + ex.Message);
                }
            }
            else if (columnName == "Deactivate")
            {
                room.Status = "تحت الصيانة";
                context.SaveChanges();
                LoadRooms();
            }
            else if (columnName == "Activate")
            {
                room.Status = "متاحة";
                context.SaveChanges();
                LoadRooms();
            }
        }

        private void InitializeAddRoomGrid()
        {
            dataGridViewAddRooms.Columns.Clear();

            dataGridViewAddRooms.Columns.Add("RoomNumber", "رقم الغرفة");

            DataGridViewComboBoxColumn buildingColumn = new DataGridViewComboBoxColumn();
            buildingColumn.HeaderText = "المبنى";
            buildingColumn.Name = "BuildingName";
            buildingColumn.DataSource = context.Buildings.Select(b => b.BuildingName).ToList();
            dataGridViewAddRooms.Columns.Add(buildingColumn);

            dataGridViewAddRooms.Columns.Add("Capacity", "السعة");

            DataGridViewComboBoxColumn statusColumn = new DataGridViewComboBoxColumn();
            statusColumn.Name = "Status";
            statusColumn.HeaderText = "الحالة";
            statusColumn.Items.AddRange("متاحة", "مشغولة", "تحت الصيانة");
            dataGridViewAddRooms.Columns.Add(statusColumn);

            DataGridViewButtonColumn addButton = new DataGridViewButtonColumn();
            addButton.Name = "Add";
            addButton.HeaderText = "إضافة";
            addButton.Text = "➕ إضافة";
            addButton.UseColumnTextForButtonValue = true;
            addButton.DefaultCellStyle.BackColor = Color.LightGreen;
            dataGridViewAddRooms.Columns.Add(addButton);

            dataGridViewAddRooms.AllowUserToAddRows = true;
            dataGridViewAddRooms.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            foreach (DataGridViewColumn col in dataGridViewAddRooms.Columns)
            {
                col.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
                col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }
        }

        private void dataGridViewAddRooms_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (dataGridViewAddRooms.Columns[e.ColumnIndex].Name != "Add") return;

            DataGridViewRow row = dataGridViewAddRooms.Rows[e.RowIndex];

            string roomNumber = row.Cells["RoomNumber"].Value?.ToString()?.Trim();
            string buildingName = row.Cells["BuildingName"].Value?.ToString()?.Trim();
            string status = row.Cells["Status"].Value?.ToString() ?? "متاحة";

            // فحص السعة
            if (!int.TryParse(row.Cells["Capacity"].Value?.ToString(), out int capacity) || capacity <= 0)
            {
                MessageBox.Show("⚠ الرجاء إدخال سعة صحيحة أكبر من صفر!");
                return;
            }

            // فحص الحقول الأساسية
            if (string.IsNullOrWhiteSpace(roomNumber))
            {
                MessageBox.Show("⚠ الرجاء إدخال رقم الغرفة!");
                return;
            }

            if (string.IsNullOrWhiteSpace(buildingName))
            {
                MessageBox.Show("⚠ الرجاء اختيار المبنى!");
                return;
            }

            // التحقق من وجود المبنى
            var building = context.Buildings.FirstOrDefault(b => b.BuildingName == buildingName);
            if (building == null)
            {
                MessageBox.Show("⚠ المبنى المحدد غير موجود!");
                return;
            }

            // التحقق من تكرار الغرفة في نفس المبنى
            bool roomExists = context.Rooms.Any(r => r.RoomNumber == roomNumber && r.BuildingID == building.BuildingID);
            if (roomExists)
            {
                MessageBox.Show("⚠ هذه الغرفة موجودة مسبقاً في نفس المبنى!");
                return;
            }


            // إنشاء الغرفة وإضافتها
            Rooms newRoom = new Rooms
            {
                RoomNumber = roomNumber,
                Capacity = capacity,
                Status = status,
                BuildingID = building.BuildingID
            };

            context.Rooms.Add(newRoom);
            context.SaveChanges();

            MessageBox.Show("✅ تم إضافة الغرفة بنجاح!");
            LoadRooms();

            // إعادة تعيين القيم في الصف
            foreach (DataGridViewCell cell in row.Cells)
                cell.Value = null;
        }


        private void RoomsManagement_Load(object sender, EventArgs e)
        {
          
          
        }

        private void button1_Click(object sender, EventArgs e)
        {
            LoadRooms();
        }

        private void RoomsManagement_Load_1(object sender, EventArgs e)
        {
            refresh.PerformClick(); // يحاكي الضغط على الزر تلقائيًا
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
