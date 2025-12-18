using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace StudentHousingMangemnt
{
    public partial class Buildings_Management : Form
    {
        StudentHousingDBEntities db = new StudentHousingDBEntities();

        public Buildings_Management()
        {
            InitializeComponent();

            this.RightToLeft = RightToLeft.Yes;
            this.RightToLeftLayout = true;

            dataGridViewBuildings.RightToLeft = RightToLeft.Yes;

            SetupBuildingGrid();
            FormatDataGrid();
            SetupGrid();
        }

        private void Buildings_Management_Load(object sender, EventArgs e)
        {
            LoadBuildings();
        }

        // ============================================================
        // تحميل البيانات وربطها بالأعمدة العربية
        // ============================================================
        private void LoadBuildings()
        {
            var buildings = db.Buildings.ToList();

            dataGridViewBuildings.Rows.Clear();
            foreach (var b in buildings)
            {
                dataGridViewBuildings.Rows.Add(
                    b.BuildingID,
                    b.BuildingName,
                    b.Floors,
                    b.Capacity,
                    b.Location,
                    b.Status,
                    "✏ تعديل",
                    "",
                    "🚫 تعطيل",
                    "✔ تنشيط"
                );
            }
        }

        // ============================================================
        // إنشاء أعمدة عربية فقط
        // ============================================================
        private void SetupBuildingGrid()
        {
            dataGridViewBuildings.Columns.Clear();
            dataGridViewBuildings.AllowUserToAddRows = false;

            // الأعمدة المخفية
            dataGridViewBuildings.Columns.Add("BuildingID", "BuildingID");
            dataGridViewBuildings.Columns["BuildingID"].Visible = false;

            // الأعمدة العربية
            dataGridViewBuildings.Columns.Add("اسم_المبنى", "اسم المبنى");
            dataGridViewBuildings.Columns.Add("عدد_الطوابق", "عدد الطوابق");
            dataGridViewBuildings.Columns.Add("السعة", "السعة");
            dataGridViewBuildings.Columns.Add("الموقع", "الموقع");
            dataGridViewBuildings.Columns.Add("الحالة", "الحالة");

            // زر تعديل
            DataGridViewButtonColumn edit = new DataGridViewButtonColumn();
            edit.Name = "Edit";
            edit.HeaderText = "تعديل";
            edit.Text = "✏ تعديل";
            edit.UseColumnTextForButtonValue = true;
            dataGridViewBuildings.Columns.Add(edit);

            // زر حفظ
            DataGridViewButtonColumn save = new DataGridViewButtonColumn();
            save.Name = "Save";
            save.HeaderText = "حفظ";
            save.Text = "💾";
            save.UseColumnTextForButtonValue = false;
            dataGridViewBuildings.Columns.Add(save);

            // زر تعطيل
            DataGridViewButtonColumn deactivate = new DataGridViewButtonColumn();
            deactivate.Name = "Deactivate";
            deactivate.HeaderText = "تعطيل";
            deactivate.Text = "🚫 تعطيل";
            deactivate.UseColumnTextForButtonValue = true;
            dataGridViewBuildings.Columns.Add(deactivate);

            // زر تفعيل
            DataGridViewButtonColumn activate = new DataGridViewButtonColumn();
            activate.Name = "Activate";
            activate.HeaderText = "تنشيط";
            activate.Text = "✔ تنشيط";
            activate.UseColumnTextForButtonValue = true;
            dataGridViewBuildings.Columns.Add(activate);
        }

        // ============================================================
        // التعديل والحفظ
        // ============================================================
        private void dataGridViewBuildings_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            string col = dataGridViewBuildings.Columns[e.ColumnIndex].Name;
            DataGridViewRow row = dataGridViewBuildings.Rows[e.RowIndex];

            int id = Convert.ToInt32(row.Cells["BuildingID"].Value);
            var building = db.Buildings.FirstOrDefault(b => b.BuildingID == id);
            if (building == null) return;

            // ------------------------- تعديل -------------------------
            if (col == "Edit")
            {
                foreach (DataGridViewCell c in row.Cells)
                {
                    if (c.OwningColumn.Name != "BuildingID" &&
                        c.OwningColumn.Name != "Edit" &&
                        c.OwningColumn.Name != "Save" &&
                        c.OwningColumn.Name != "Deactivate" &&
                        c.OwningColumn.Name != "Activate")
                    {
                        c.ReadOnly = false;
                        c.Style.BackColor = Color.LightYellow;
                    }
                }

                row.Cells["Save"].Value = "💾 حفظ";
                row.Cells["Save"].Style.BackColor = Color.LightGreen;
                return;
            }

            // ------------------------- حفظ -------------------------
            if (col == "Save")
            {
                try
                {
                    building.BuildingName = row.Cells["اسم_المبنى"].Value.ToString();
                    building.Floors = Convert.ToInt32(row.Cells["عدد_الطوابق"].Value);
                    building.Capacity = Convert.ToInt32(row.Cells["السعة"].Value);
                    building.Location = row.Cells["الموقع"].Value.ToString();
                    building.Status = row.Cells["الحالة"].Value.ToString();

                    db.SaveChanges();

                    MessageBox.Show("تم حفظ التعديلات بنجاح!");
                    LoadBuildings();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("خطأ أثناء الحفظ: " + ex.Message);
                }
                return;
            }

            // ------------------------- تعطيل -------------------------
            if (col == "Deactivate")
            {
                building.Status = "غير نشط";
                db.SaveChanges();
                LoadBuildings();
                MessageBox.Show("تم تعطيل المبنى.");
                return;
            }

            // ------------------------- تنشيط -------------------------
            if (col == "Activate")
            {
                building.Status = "نشط";
                db.SaveChanges();
                LoadBuildings();
                MessageBox.Show("تم تنشيط المبنى.");
                return;
            }
        }

        // ============================================================
        // تنسيقات
        // ============================================================
        private void FormatDataGrid()
        {
            dataGridViewBuildings.RowHeadersVisible = false;
            dataGridViewBuildings.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewBuildings.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dataGridViewBuildings.ColumnHeadersDefaultCellStyle.BackColor = Color.SteelBlue;
            dataGridViewBuildings.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dataGridViewBuildings.ColumnHeadersDefaultCellStyle.Font =
                new Font("Tahoma", 10, FontStyle.Bold);

            dataGridViewBuildings.DefaultCellStyle.Font = new Font("Tahoma", 9);
            dataGridViewBuildings.AlternatingRowsDefaultCellStyle.BackColor = Color.AliceBlue;
        }

        private void dataGridBuildings_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            if (dataGridBuildings.Columns[e.ColumnIndex].Name == "AddBuilding")
            {
                DataGridViewRow row = dataGridBuildings.Rows[e.RowIndex];

                // التحقق من تعبئة جميع الحقول
                foreach (DataGridViewCell cell in row.Cells)
                {
                    if (cell.Value == null || string.IsNullOrWhiteSpace(cell.Value.ToString()))
                    {
                        MessageBox.Show("يجب تعبئة جميع الحقول قبل الإضافة.", "تنبيه");
                        return;
                    }
                }

                try
                {
                    using (var db = new StudentHousingDBEntities())
                    {
                        Buildings newBuilding = new Buildings()
                        {
                            BuildingName = row.Cells["BuildingName"].Value.ToString(),
                            Floors = Convert.ToInt32(row.Cells["Floors"].Value),
                            Capacity = Convert.ToInt32(row.Cells["Capacity"].Value),
                            Location = row.Cells["Location"].Value.ToString(),
                            Status = row.Cells["Status"].Value.ToString()
                        };

                        db.Buildings.Add(newBuilding);
                        db.SaveChanges();
                    }
                    LoadBuildings();
                    MessageBox.Show("تمت إضافة المبنى بنجاح!");
                 

                    // تفريغ الحقول بعد الإضافة
                    row.Cells["BuildingName"].Value = "";
                    row.Cells["Floors"].Value = "";
                    row.Cells["Capacity"].Value = "";
                    row.Cells["Location"].Value = "";
                    row.Cells["Status"].Value = "";
                }
                catch (Exception ex)
                {
                    MessageBox.Show("خطأ أثناء الإضافة: " + ex.Message);
                }
            }


        }


        private void SetupGrid()
        {
            dataGridBuildings.AllowUserToAddRows = true;
            dataGridBuildings.RowHeadersVisible = false;
            dataGridBuildings.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dataGridBuildings.RightToLeft = RightToLeft.Yes;

            dataGridBuildings.Columns.Clear();
            dataGridBuildings.Columns.Add("BuildingName", "اسم المبنى");
            dataGridBuildings.Columns.Add("Floors", "عدد الطوابق");
            dataGridBuildings.Columns.Add("Capacity", "السعة");
            dataGridBuildings.Columns.Add("Location", "الموقع");
            dataGridBuildings.Columns.Add("Status", "الحالة");

            dataGridBuildings.ColumnHeadersDefaultCellStyle.BackColor = Color.Navy;
            dataGridBuildings.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dataGridBuildings.ColumnHeadersDefaultCellStyle.Font =
                new Font("Tahoma", 12, FontStyle.Bold);

            dataGridBuildings.DefaultCellStyle.Font = new Font("Tahoma", 11);

            DataGridViewButtonColumn addBtn = new DataGridViewButtonColumn();
            addBtn.Name = "AddBuilding";
            addBtn.HeaderText = "إضافة";
            addBtn.Text = "➕ إضافة";
            addBtn.UseColumnTextForButtonValue = true;
            dataGridBuildings.Columns.Add(addBtn);
        }

        private void Buildings_Management_Activated(object sender, EventArgs e)
        {
            LoadBuildings();
        }
    }
}
