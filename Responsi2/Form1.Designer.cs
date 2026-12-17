namespace Responsi2
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.lblJudul = new System.Windows.Forms.Label();
            this.lblSubJudul = new System.Windows.Forms.Label();
            this.grpDeveloper = new System.Windows.Forms.GroupBox();
            this.lblNama = new System.Windows.Forms.Label();
            this.txtNama = new System.Windows.Forms.TextBox();
            this.lblProyek = new System.Windows.Forms.Label();
            this.cbProyek = new System.Windows.Forms.ComboBox();
            this.lblStatus = new System.Windows.Forms.Label();
            this.cbStatus = new System.Windows.Forms.ComboBox();
            this.grpKinerja = new System.Windows.Forms.GroupBox();
            this.lblFitur = new System.Windows.Forms.Label();
            this.txtFitur = new System.Windows.Forms.TextBox();
            this.lblKetFitur = new System.Windows.Forms.Label();
            this.lblBug = new System.Windows.Forms.Label();
            this.txtBug = new System.Windows.Forms.TextBox();
            this.lblKetBug = new System.Windows.Forms.Label();
            this.btnInsert = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.grpDaftar = new System.Windows.Forms.GroupBox();
            this.dgvData = new System.Windows.Forms.DataGridView();
            this.pbLogo = new System.Windows.Forms.PictureBox();
            this.lblLogo = new System.Windows.Forms.Label();
            this.grpDeveloper.SuspendLayout();
            this.grpKinerja.SuspendLayout();
            this.grpDaftar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvData)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbLogo)).BeginInit();
            this.SuspendLayout();
            // 
            // lblJudul
            // 
            this.lblJudul.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblJudul.Location = new System.Drawing.Point(10, 7);
            this.lblJudul.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblJudul.Name = "lblJudul";
            this.lblJudul.Size = new System.Drawing.Size(580, 31);
            this.lblJudul.TabIndex = 0;
            this.lblJudul.Text = "DevTrack";
            this.lblJudul.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblSubJudul
            // 
            this.lblSubJudul.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblSubJudul.Location = new System.Drawing.Point(10, 38);
            this.lblSubJudul.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblSubJudul.Name = "lblSubJudul";
            this.lblSubJudul.Size = new System.Drawing.Size(580, 19);
            this.lblSubJudul.TabIndex = 1;
            this.lblSubJudul.Text = "Developer Team Performance Tracker";
            this.lblSubJudul.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // grpDeveloper
            // 
            this.grpDeveloper.Controls.Add(this.lblNama);
            this.grpDeveloper.Controls.Add(this.txtNama);
            this.grpDeveloper.Controls.Add(this.lblProyek);
            this.grpDeveloper.Controls.Add(this.cbProyek);
            this.grpDeveloper.Controls.Add(this.lblStatus);
            this.grpDeveloper.Controls.Add(this.cbStatus);
            this.grpDeveloper.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.grpDeveloper.Location = new System.Drawing.Point(10, 64);
            this.grpDeveloper.Margin = new System.Windows.Forms.Padding(2);
            this.grpDeveloper.Name = "grpDeveloper";
            this.grpDeveloper.Padding = new System.Windows.Forms.Padding(2);
            this.grpDeveloper.Size = new System.Drawing.Size(580, 106);
            this.grpDeveloper.TabIndex = 0;
            this.grpDeveloper.TabStop = false;
            this.grpDeveloper.Text = "DATA DEVELOPER";
            // 
            // lblNama
            // 
            this.lblNama.AutoSize = true;
            this.lblNama.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblNama.Location = new System.Drawing.Point(10, 24);
            this.lblNama.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblNama.Name = "lblNama";
            this.lblNama.Size = new System.Drawing.Size(101, 15);
            this.lblNama.TabIndex = 0;
            this.lblNama.Text = "Nama Developer :";
            // 
            // txtNama
            // 
            this.txtNama.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtNama.Location = new System.Drawing.Point(124, 21);
            this.txtNama.Margin = new System.Windows.Forms.Padding(2);
            this.txtNama.Name = "txtNama";
            this.txtNama.Size = new System.Drawing.Size(230, 23);
            this.txtNama.TabIndex = 0;
            // 
            // lblProyek
            // 
            this.lblProyek.AutoSize = true;
            this.lblProyek.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblProyek.Location = new System.Drawing.Point(10, 50);
            this.lblProyek.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblProyek.Name = "lblProyek";
            this.lblProyek.Size = new System.Drawing.Size(75, 15);
            this.lblProyek.TabIndex = 1;
            this.lblProyek.Text = "Pilih Proyek :";
            // 
            // cbProyek
            // 
            this.cbProyek.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbProyek.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cbProyek.Location = new System.Drawing.Point(124, 48);
            this.cbProyek.Margin = new System.Windows.Forms.Padding(2);
            this.cbProyek.Name = "cbProyek";
            this.cbProyek.Size = new System.Drawing.Size(230, 23);
            this.cbProyek.TabIndex = 1;
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblStatus.Location = new System.Drawing.Point(10, 77);
            this.lblStatus.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(89, 15);
            this.lblStatus.TabIndex = 2;
            this.lblStatus.Text = "Status Kontrak :";
            // 
            // cbStatus
            // 
            this.cbStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbStatus.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cbStatus.Items.AddRange(new object[] {
            "fulltime",
            "freelance"});
            this.cbStatus.Location = new System.Drawing.Point(124, 75);
            this.cbStatus.Margin = new System.Windows.Forms.Padding(2);
            this.cbStatus.Name = "cbStatus";
            this.cbStatus.Size = new System.Drawing.Size(230, 23);
            this.cbStatus.TabIndex = 2;
            // 
            // grpKinerja
            // 
            this.grpKinerja.Controls.Add(this.lblFitur);
            this.grpKinerja.Controls.Add(this.txtFitur);
            this.grpKinerja.Controls.Add(this.lblKetFitur);
            this.grpKinerja.Controls.Add(this.lblBug);
            this.grpKinerja.Controls.Add(this.txtBug);
            this.grpKinerja.Controls.Add(this.lblKetBug);
            this.grpKinerja.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.grpKinerja.Location = new System.Drawing.Point(10, 177);
            this.grpKinerja.Margin = new System.Windows.Forms.Padding(2);
            this.grpKinerja.Name = "grpKinerja";
            this.grpKinerja.Padding = new System.Windows.Forms.Padding(2);
            this.grpKinerja.Size = new System.Drawing.Size(580, 80);
            this.grpKinerja.TabIndex = 1;
            this.grpKinerja.TabStop = false;
            this.grpKinerja.Text = "DATA KINERJA";
            // 
            // lblFitur
            // 
            this.lblFitur.AutoSize = true;
            this.lblFitur.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblFitur.Location = new System.Drawing.Point(10, 24);
            this.lblFitur.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblFitur.Name = "lblFitur";
            this.lblFitur.Size = new System.Drawing.Size(75, 15);
            this.lblFitur.TabIndex = 0;
            this.lblFitur.Text = "Fitur Selesai :";
            // 
            // txtFitur
            // 
            this.txtFitur.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtFitur.Location = new System.Drawing.Point(92, 21);
            this.txtFitur.Margin = new System.Windows.Forms.Padding(2);
            this.txtFitur.Name = "txtFitur";
            this.txtFitur.Size = new System.Drawing.Size(86, 23);
            this.txtFitur.TabIndex = 0;
            // 
            // lblKetFitur
            // 
            this.lblKetFitur.AutoSize = true;
            this.lblKetFitur.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblKetFitur.Location = new System.Drawing.Point(192, 24);
            this.lblKetFitur.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblKetFitur.Name = "lblKetFitur";
            this.lblKetFitur.Size = new System.Drawing.Size(164, 15);
            this.lblKetFitur.TabIndex = 1;
            this.lblKetFitur.Text = "(Jumlah fitur yang dikerjakan)";
            // 
            // lblBug
            // 
            this.lblBug.AutoSize = true;
            this.lblBug.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblBug.Location = new System.Drawing.Point(10, 50);
            this.lblBug.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblBug.Name = "lblBug";
            this.lblBug.Size = new System.Drawing.Size(75, 15);
            this.lblBug.TabIndex = 2;
            this.lblBug.Text = "Jumlah Bug :";
            // 
            // txtBug
            // 
            this.txtBug.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtBug.Location = new System.Drawing.Point(92, 48);
            this.txtBug.Margin = new System.Windows.Forms.Padding(2);
            this.txtBug.Name = "txtBug";
            this.txtBug.Size = new System.Drawing.Size(86, 23);
            this.txtBug.TabIndex = 1;
            // 
            // lblKetBug
            // 
            this.lblKetBug.AutoSize = true;
            this.lblKetBug.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblKetBug.Location = new System.Drawing.Point(192, 50);
            this.lblKetBug.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblKetBug.Name = "lblKetBug";
            this.lblKetBug.Size = new System.Drawing.Size(166, 15);
            this.lblKetBug.TabIndex = 3;
            this.lblKetBug.Text = "(Jumlah bug yang ditemukan)";
            // 
            // btnInsert
            // 
            this.btnInsert.BackColor = System.Drawing.Color.Transparent;
            this.btnInsert.Location = new System.Drawing.Point(20, 267);
            this.btnInsert.Margin = new System.Windows.Forms.Padding(2);
            this.btnInsert.Name = "btnInsert";
            this.btnInsert.Size = new System.Drawing.Size(172, 31);
            this.btnInsert.TabIndex = 2;
            this.btnInsert.Text = "INSERT";
            this.btnInsert.UseVisualStyleBackColor = false;
            this.btnInsert.Click += new System.EventHandler(this.btnInsert_Click);
            // 
            // btnUpdate
            // 
            this.btnUpdate.BackColor = System.Drawing.Color.Transparent;
            this.btnUpdate.Location = new System.Drawing.Point(214, 267);
            this.btnUpdate.Margin = new System.Windows.Forms.Padding(2);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(172, 31);
            this.btnUpdate.TabIndex = 3;
            this.btnUpdate.Text = "UPDATE";
            this.btnUpdate.UseVisualStyleBackColor = false;
            // 
            // btnDelete
            // 
            this.btnDelete.BackColor = System.Drawing.Color.Transparent;
            this.btnDelete.Location = new System.Drawing.Point(408, 267);
            this.btnDelete.Margin = new System.Windows.Forms.Padding(2);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(172, 31);
            this.btnDelete.TabIndex = 4;
            this.btnDelete.Text = "DELETE";
            this.btnDelete.UseVisualStyleBackColor = false;
            // 
            // grpDaftar
            // 
            this.grpDaftar.Controls.Add(this.dgvData);
            this.grpDaftar.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.grpDaftar.Location = new System.Drawing.Point(10, 307);
            this.grpDaftar.Margin = new System.Windows.Forms.Padding(2);
            this.grpDaftar.Name = "grpDaftar";
            this.grpDaftar.Padding = new System.Windows.Forms.Padding(2);
            this.grpDaftar.Size = new System.Drawing.Size(580, 185);
            this.grpDaftar.TabIndex = 5;
            this.grpDaftar.TabStop = false;
            this.grpDaftar.Text = "DAFTAR PERFORMA TIM";
            // 
            // dgvData
            // 
            this.dgvData.AllowUserToAddRows = false;
            this.dgvData.AllowUserToDeleteRows = false;
            this.dgvData.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvData.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvData.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvData.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dgvData.Location = new System.Drawing.Point(2, 18);
            this.dgvData.Margin = new System.Windows.Forms.Padding(2);
            this.dgvData.MultiSelect = false;
            this.dgvData.Name = "dgvData";
            this.dgvData.ReadOnly = true;
            this.dgvData.RowHeadersWidth = 51;
            this.dgvData.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvData.Size = new System.Drawing.Size(576, 165);
            this.dgvData.TabIndex = 0;
            // 
            // pbLogo
            // 
            this.pbLogo.Location = new System.Drawing.Point(10, 7);
            this.pbLogo.Name = "pbLogo";
            this.pbLogo.Size = new System.Drawing.Size(100, 50);
            this.pbLogo.TabIndex = 6;
            this.pbLogo.TabStop = false;
            // 
            // lblLogo
            // 
            this.lblLogo.AutoSize = true;
            this.lblLogo.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblLogo.Location = new System.Drawing.Point(41, 23);
            this.lblLogo.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblLogo.Name = "lblLogo";
            this.lblLogo.Size = new System.Drawing.Size(39, 15);
            this.lblLogo.TabIndex = 4;
            this.lblLogo.Text = "LOGO";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(600, 503);
            this.Controls.Add(this.lblLogo);
            this.Controls.Add(this.pbLogo);
            this.Controls.Add(this.lblJudul);
            this.Controls.Add(this.lblSubJudul);
            this.Controls.Add(this.grpDeveloper);
            this.Controls.Add(this.grpKinerja);
            this.Controls.Add(this.btnInsert);
            this.Controls.Add(this.btnUpdate);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.grpDaftar);
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Developer Team Performance Tracker";
            this.grpDeveloper.ResumeLayout(false);
            this.grpDeveloper.PerformLayout();
            this.grpKinerja.ResumeLayout(false);
            this.grpKinerja.PerformLayout();
            this.grpDaftar.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvData)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbLogo)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblJudul;
        private System.Windows.Forms.Label lblSubJudul;
        private System.Windows.Forms.GroupBox grpDeveloper;
        private System.Windows.Forms.Label lblNama;
        private System.Windows.Forms.Label lblProyek;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.TextBox txtNama;
        private System.Windows.Forms.ComboBox cbProyek;
        private System.Windows.Forms.ComboBox cbStatus;
        private System.Windows.Forms.GroupBox grpKinerja;
        private System.Windows.Forms.Label lblFitur;
        private System.Windows.Forms.Label lblBug;
        private System.Windows.Forms.Label lblKetFitur;
        private System.Windows.Forms.Label lblKetBug;
        private System.Windows.Forms.TextBox txtFitur;
        private System.Windows.Forms.TextBox txtBug;
        private System.Windows.Forms.Button btnInsert;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.GroupBox grpDaftar;
        private System.Windows.Forms.DataGridView dgvData;
        private System.Windows.Forms.PictureBox pbLogo;
        private System.Windows.Forms.Label lblLogo;
    }
}