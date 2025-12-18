using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace StudentHousingMangemnt
{
    public partial class DashboardForm : Form
    {
        public DashboardForm()
        {
            InitializeComponent();
            LoadStudentChart(); 
        }

        private void bnEmp_Click(object sender, EventArgs e)
        {
            new EmployeeForm().Show();
        }

        private void bnlist_Click(object sender, EventArgs e)
        {
            sidebarTimar.Start();
        }

        bool sidbarExpand = true;
   /* private void bnexit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }*/

        private void sidebarTimar_Tick_1(object sender, EventArgs e)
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


        private void LoadStudentChart()
        {

            var faculties = new[] { "الهندسة", "الطب", "الآداب", "التربية", "الشريعة والقانون", "العلوم الإدارية" };

            using (var context = new StudentHousingDBEntities())
            {
                var studentCounts = faculties.Select(f => new
                    {
                        Faculty = f,
                        Count = context.Students.Count(s => s.Faculty == f)
                    })
                    .ToList();

                chart1.Series.Clear();
                chart1.ChartAreas.Clear();
                chart1.Legends.Clear();
                chart1.Titles.Clear();

                chart1.ChartAreas.Add("ChartArea1");
                var area = chart1.ChartAreas["ChartArea1"];
                area.BackColor = Color.WhiteSmoke;
                area.AxisX.MajorGrid.LineColor = Color.LightGray;
                area.AxisY.MajorGrid.LineColor = Color.LightGray;
                area.AxisX.LabelStyle.Font = new Font("Tahoma", 10, FontStyle.Bold);
                area.AxisX.LabelStyle.ForeColor = Color.Black;
                area.AxisY.Title = "عدد الطلاب";
                area.AxisY.TitleFont = new Font("Tahoma", 11, FontStyle.Bold);
                area.AxisY.LabelStyle.ForeColor = Color.Black;
                area.AxisY.LabelStyle.Font = new Font("Tahoma", 9, FontStyle.Regular);
                area.AxisY.MajorTickMark.LineColor = Color.Black;
                area.AxisX.MajorTickMark.LineColor = Color.Black;

         
                chart1.Legends.Add("Legend1");
                var legend = chart1.Legends["Legend1"];
                legend.Docking = Docking.Top;
                legend.Alignment = StringAlignment.Center;
                legend.Font = new Font("Tahoma", 10, FontStyle.Bold);
                legend.BackColor = Color.Transparent;

                chart1.Series.Add("الطلاب");
                var series = chart1.Series["الطلاب"];
                series.ChartType = SeriesChartType.Column;
                series.IsValueShownAsLabel = true;    
                series.LabelForeColor = Color.Black;
                series.Font = new Font("Tahoma", 10, FontStyle.Bold);
                series["PointWidth"] = "0.3";       
                series.BorderWidth = 1;
                series.BorderColor = Color.Black;

             
                var colors = new[] { Color.CornflowerBlue, Color.MediumSeaGreen, Color.Orange, Color.MediumPurple, Color.Crimson, Color.Gold };
                int colorIndex = 0;
                foreach (var item in studentCounts)
                {
                    int pointIndex = series.Points.AddXY(item.Faculty, item.Count);
                    series.Points[pointIndex].Color = colors[colorIndex % colors.Length];
                    series.Points[pointIndex].BorderColor = Color.Black;
                    series.Points[pointIndex].BorderWidth = 1;
                    colorIndex++;
                }

             
                chart1.Titles.Add("عدد الطلاب لكل كلية");
                chart1.Titles[0].Font = new Font("Tahoma", 14, FontStyle.Bold);
                chart1.Titles[0].ForeColor = Color.FromArgb(189, 217, 215); 

             
                area.AxisY.Minimum = 0;
                area.RecalculateAxesScale();
            }
        }

  

        private void Form1_Activated(object sender, EventArgs e)
        {
            LoadStudentChart(); 
            LoadDashboardCounts();

        }

        private void Form1_Load(object sender, EventArgs e)
        {
           
            InitializeSidebarButtons();
        }
        private void LoadDashboardCounts()
        {
            using (var context = new StudentHousingDBEntities())
            {
           
                int totalStudents = context.Students.Count();

      
                int totalEmployees = context.Employees.Count();

     
                int totalRooms = context.Rooms.Count();

               // 🔹 عرض النتائج في الـ Labels
                labelTotalStudents.Text = $" {totalStudents}";
                labelTotalEmployees.Text = $" {totalEmployees}";
                labelTotalRooms.Text = $" {totalRooms}";

      
                labelTotalStudents.Font = new Font("Tahoma", 11, FontStyle.Bold);
                labelTotalEmployees.Font = new Font("Tahoma", 11, FontStyle.Bold);
                labelTotalRooms.Font = new Font("Tahoma", 11, FontStyle.Bold);

                labelTotalStudents.ForeColor = Color.DarkBlue;
                labelTotalEmployees.ForeColor = Color.DarkGreen;
                labelTotalRooms.ForeColor = Color.DarkRed;
            }
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

  
        private Button currentButton;


        Color defaultColor = Color.FromArgb(40, 40, 40);    
        Color hoverColor = Color.FromArgb(70, 70, 70);      
        Color selectedColor = Color.FromArgb(0, 120, 215);   

     
        private void InitializeSidebarButtons()
        {
            foreach (Control ctrl in sidebar.Controls)
            {
                if (ctrl is Button btn)
                {
                    btn.BackColor = defaultColor;
                    btn.ForeColor = Color.White;
                    btn.FlatStyle = FlatStyle.Flat;
                    btn.FlatAppearance.BorderSize = 0;

                    btn.MouseEnter += Button_MouseEnter;
                    btn.MouseLeave += Button_MouseLeave;
                    btn.Click += Button_Click;
                }
            }
        }


        private void Button_MouseEnter(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            if (btn != currentButton)
                btn.BackColor = hoverColor;
        }

     
        private void Button_MouseLeave(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            if (btn != currentButton)
                btn.BackColor = defaultColor;
        }

    
        private void Button_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;

       
            if (currentButton != null && currentButton != btn)
            {
                currentButton.BackColor = defaultColor;
            }

     
            currentButton = btn;
            currentButton.BackColor = selectedColor;
        }

        private void button6_Click(object sender, EventArgs e)
        {
           new StudentsForm().Show();
        }

        private void button11_Click(object sender, EventArgs e)
        {
            new Buildings_Management().Show();
        }

        private void button12_Click(object sender, EventArgs e)
        {
            new RoomsManagement().Show();
        }

        private void button8_Click(object sender, EventArgs e)
        {
            new FinancialTransactionsForm().Show();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            new ReportsForm().Show();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            new RequestManegerForm().Show();
        }

        private void button10_Click(object sender, EventArgs e)
        {
       
        }

        private void sidebar_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}