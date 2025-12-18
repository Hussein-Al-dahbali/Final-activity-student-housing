namespace StudentHousingMangemnt
{
    partial class Buildings_Management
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.dataGridViewBuildings = new System.Windows.Forms.DataGridView();
            this.panel2 = new System.Windows.Forms.Panel();
            this.panel3 = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.dataGridBuildings = new System.Windows.Forms.DataGridView();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewBuildings)).BeginInit();
            this.panel2.SuspendLayout();
            this.panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridBuildings)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.dataGridViewBuildings);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel1.Location = new System.Drawing.Point(0, 254);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1389, 580);
            this.panel1.TabIndex = 0;
            // 
            // dataGridViewBuildings
            // 
            this.dataGridViewBuildings.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewBuildings.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridViewBuildings.Location = new System.Drawing.Point(0, 0);
            this.dataGridViewBuildings.Name = "dataGridViewBuildings";
            this.dataGridViewBuildings.RowHeadersWidth = 51;
            this.dataGridViewBuildings.RowTemplate.Height = 26;
            this.dataGridViewBuildings.Size = new System.Drawing.Size(1389, 580);
            this.dataGridViewBuildings.TabIndex = 0;
            this.dataGridViewBuildings.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridViewBuildings_CellContentClick);
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.panel3);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel2.Location = new System.Drawing.Point(0, 0);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(1389, 254);
            this.panel2.TabIndex = 1;
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(3)))), ((int)(((byte)(54)))), ((int)(((byte)(61)))));
            this.panel3.Controls.Add(this.label1);
            this.panel3.Controls.Add(this.dataGridBuildings);
            this.panel3.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel3.Location = new System.Drawing.Point(0, 0);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(1389, 254);
            this.panel3.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)));
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Tahoma", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(189)))), ((int)(((byte)(217)))), ((int)(((byte)(215)))));
            this.label1.Location = new System.Drawing.Point(573, 19);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(195, 29);
            this.label1.TabIndex = 8;
            this.label1.Text = ":   إضافة مبنى   ";
            // 
            // dataGridBuildings
            // 
            this.dataGridBuildings.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridBuildings.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.dataGridBuildings.Location = new System.Drawing.Point(0, 116);
            this.dataGridBuildings.Name = "dataGridBuildings";
            this.dataGridBuildings.RowHeadersWidth = 51;
            this.dataGridBuildings.RowTemplate.Height = 26;
            this.dataGridBuildings.Size = new System.Drawing.Size(1389, 138);
            this.dataGridBuildings.TabIndex = 0;
            this.dataGridBuildings.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridBuildings_CellContentClick);
            // 
            // Buildings_Management
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1389, 834);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Name = "Buildings_Management";
            this.Text = "Buildings_Management";
            this.Activated += new System.EventHandler(this.Buildings_Management_Activated);
            this.Load += new System.EventHandler(this.Buildings_Management_Load);
            this.panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewBuildings)).EndInit();
            this.panel2.ResumeLayout(false);
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridBuildings)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.DataGridView dataGridViewBuildings;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.DataGridView dataGridBuildings;
        private System.Windows.Forms.Label label1;
    }
}