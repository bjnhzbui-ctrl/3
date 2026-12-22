namespace UI
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            txtMa = new TextBox();
            txtTen = new TextBox();
            dtpNgaySinh = new DateTimePicker();
            txtGioiTinh = new TextBox();
            txtKhoa = new TextBox();
            txtDiem = new TextBox();
            button1 = new Button();
            btnThem = new Button();
            btnSua = new Button();
            btnXoa = new Button();
            dataGridView1 = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.Location = new Point(30, 23);
            label1.Name = "label1";
            label1.Size = new Size(80, 23);
            label1.TabIndex = 0;
            label1.Text = "Mã SV";
            // 
            // label2
            // 
            label2.Location = new Point(30, 63);
            label2.Name = "label2";
            label2.Size = new Size(80, 23);
            label2.TabIndex = 1;
            label2.Text = "Họ tên";
            // 
            // label3
            // 
            label3.Location = new Point(30, 103);
            label3.Name = "label3";
            label3.Size = new Size(80, 23);
            label3.TabIndex = 2;
            label3.Text = "Ngày sinh";
            // 
            // label4
            // 
            label4.Location = new Point(420, 23);
            label4.Name = "label4";
            label4.Size = new Size(80, 23);
            label4.TabIndex = 3;
            label4.Text = "Giới tính";
            // 
            // label5
            // 
            label5.Location = new Point(420, 63);
            label5.Name = "label5";
            label5.Size = new Size(80, 23);
            label5.TabIndex = 4;
            label5.Text = "Khoa";
            // 
            // label6
            // 
            label6.Location = new Point(420, 103);
            label6.Name = "label6";
            label6.Size = new Size(80, 23);
            label6.TabIndex = 5;
            label6.Text = "Điểm TB";
            // 
            // txtMa
            // 
            txtMa.Location = new Point(120, 20);
            txtMa.Name = "txtMa";
            txtMa.Size = new Size(250, 27);
            txtMa.TabIndex = 6;
            txtMa.TextChanged += txtMa_TextChanged;
            // 
            // txtTen
            // 
            txtTen.Location = new Point(120, 60);
            txtTen.Name = "txtTen";
            txtTen.Size = new Size(250, 27);
            txtTen.TabIndex = 7;
            // 
            // dtpNgaySinh
            // 
            dtpNgaySinh.Location = new Point(120, 100);
            dtpNgaySinh.Name = "dtpNgaySinh";
            dtpNgaySinh.Size = new Size(250, 27);
            dtpNgaySinh.TabIndex = 8;
            // 
            // txtGioiTinh
            // 
            txtGioiTinh.Location = new Point(510, 20);
            txtGioiTinh.Name = "txtGioiTinh";
            txtGioiTinh.Size = new Size(250, 27);
            txtGioiTinh.TabIndex = 9;
            // 
            // txtKhoa
            // 
            txtKhoa.Location = new Point(510, 60);
            txtKhoa.Name = "txtKhoa";
            txtKhoa.Size = new Size(250, 27);
            txtKhoa.TabIndex = 10;
            // 
            // txtDiem
            // 
            txtDiem.Location = new Point(510, 100);
            txtDiem.Name = "txtDiem";
            txtDiem.Size = new Size(250, 27);
            txtDiem.TabIndex = 11;
            // 
            // button1
            // 
            button1.Location = new Point(110, 160);
            button1.Name = "button1";
            button1.Size = new Size(130, 35);
            button1.TabIndex = 12;
            button1.Text = "Tải danh sách";
            button1.Click += button1_Click;
            // 
            // btnThem
            // 
            btnThem.Location = new Point(263, 160);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(130, 35);
            btnThem.TabIndex = 13;
            btnThem.Text = "Thêm";
            btnThem.Click += btnThem_Click;
            // 
            // btnSua
            // 
            btnSua.Location = new Point(399, 160);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(130, 35);
            btnSua.TabIndex = 14;
            btnSua.Text = "Sửa";
            btnSua.Click += btnSua_Click;
            // 
            // btnXoa
            // 
            btnXoa.Location = new Point(561, 160);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(130, 35);
            btnXoa.TabIndex = 15;
            btnXoa.Text = "Xóa";
            btnXoa.Click += btnXoa_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeight = 29;
            dataGridView1.Location = new Point(30, 232);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ReadOnly = true;
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.Size = new Size(740, 248);
            dataGridView1.TabIndex = 16;
            // 
            // Form1
            // 
            ClientSize = new Size(800, 500);
            Controls.Add(label1);
            Controls.Add(label2);
            Controls.Add(label3);
            Controls.Add(label4);
            Controls.Add(label5);
            Controls.Add(label6);
            Controls.Add(txtMa);
            Controls.Add(txtTen);
            Controls.Add(dtpNgaySinh);
            Controls.Add(txtGioiTinh);
            Controls.Add(txtKhoa);
            Controls.Add(txtDiem);
            Controls.Add(button1);
            Controls.Add(btnThem);
            Controls.Add(btnSua);
            Controls.Add(btnXoa);
            Controls.Add(dataGridView1);
            Name = "Form1";
            Text = "Quản lý sinh viên";
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private TextBox txtMa;
        private TextBox txtTen;
        private DateTimePicker dtpNgaySinh;
        private TextBox txtGioiTinh;
        private TextBox txtKhoa;
        private TextBox txtDiem;
        private Button button1;
        private Button btnThem;
        private Button btnSua;
        private Button btnXoa;
        private DataGridView dataGridView1;
    }
}