namespace DemoBTChuong5
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            btnTaoCSDL = new Button();
            btnTaoDL = new Button();
            btnTruyVan = new Button();
            dgvData = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvData).BeginInit();
            SuspendLayout();
            // 
            // btnTaoCSDL
            // 
            btnTaoCSDL.BackColor = Color.FromArgb(0, 192, 0);
            btnTaoCSDL.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnTaoCSDL.Location = new Point(80, 77);
            btnTaoCSDL.Name = "btnTaoCSDL";
            btnTaoCSDL.Size = new Size(185, 127);
            btnTaoCSDL.TabIndex = 0;
            btnTaoCSDL.Text = "Tạo CSDL";
            btnTaoCSDL.UseVisualStyleBackColor = false;
            // 
            // btnTaoDL
            // 
            btnTaoDL.BackColor = Color.FromArgb(0, 192, 0);
            btnTaoDL.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnTaoDL.Location = new Point(294, 77);
            btnTaoDL.Name = "btnTaoDL";
            btnTaoDL.Size = new Size(185, 127);
            btnTaoDL.TabIndex = 1;
            btnTaoDL.Text = "Tạo dữ liệu";
            btnTaoDL.UseVisualStyleBackColor = false;
            btnTaoDL.Click += btnTaoDL_Click;
            // 
            // btnTruyVan
            // 
            btnTruyVan.BackColor = Color.FromArgb(0, 192, 0);
            btnTruyVan.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnTruyVan.Location = new Point(80, 225);
            btnTruyVan.Name = "btnTruyVan";
            btnTruyVan.Size = new Size(399, 89);
            btnTruyVan.TabIndex = 2;
            btnTruyVan.Text = "Truy vấn dữ liệu";
            btnTruyVan.UseVisualStyleBackColor = false;
            btnTruyVan.Click += btnTruyVan_Click;
            // 
            // dgvData
            // 
            dgvData.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvData.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvData.Dock = DockStyle.Bottom;
            dgvData.Location = new Point(0, 338);
            dgvData.Name = "dgvData";
            dgvData.Size = new Size(800, 150);
            dgvData.TabIndex = 3;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 488);
            Controls.Add(dgvData);
            Controls.Add(btnTruyVan);
            Controls.Add(btnTaoDL);
            Controls.Add(btnTaoCSDL);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "Form1";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Demo kết nối SQLite trong C#";
            ((System.ComponentModel.ISupportInitialize)dgvData).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Button btnTaoCSDL;
        private Button btnTaoDL;
        private Button btnTruyVan;
        private DataGridView dgvData;
    }
}
