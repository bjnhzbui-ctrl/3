using BLL;
using DAL;
using DAL.Models;

namespace UI
{
    public partial class Form1 : Form
    {
        private readonly StudentService sv = new StudentService(new StudentRepository());

        public Form1()
        {
            InitializeComponent();
            dataGridView1.CellClick += ChonDong;
        }

        private async Task TaiLai() => dataGridView1.DataSource = await sv.LayDanhSachAsync();

        private async void button1_Click(object? sender, EventArgs e) => await TaiLai();

        private void ChonDong(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || dataGridView1.Rows[e.RowIndex].DataBoundItem is not Student s) return;
            txtMa.Text = s.StudentId;
            txtTen.Text = s.FullName;
            dtpNgaySinh.Value = s.DateOfBirth;
            txtGioiTinh.Text = s.Gender;
            txtKhoa.Text = s.Faculty;
            txtDiem.Text = s.AverageScore.ToString();
        }

        private Student? LayTuForm()
        {
            if (txtMa.Text.Trim() == "" || !double.TryParse(txtDiem.Text, out double diem))
            {
                MessageBox.Show("Nhập mã sinh viên và điểm là số.");
                return null;
            }
            return new Student
            {
                StudentId = txtMa.Text.Trim(),
                FullName = txtTen.Text,
                DateOfBirth = dtpNgaySinh.Value.Date,
                Gender = txtGioiTinh.Text,
                Faculty = txtKhoa.Text,
                AverageScore = diem
            };
        }

        private async void btnThem_Click(object? sender, EventArgs e)
        {
            var s = LayTuForm();
            if (s == null) return;
            if (!await sv.ThemAsync(s)) MessageBox.Show("Mã đã tồn tại.");
            await TaiLai();
        }

        private async void btnSua_Click(object? sender, EventArgs e)
        {
            var s = LayTuForm();
            if (s == null) return;
            if (!await sv.SuaAsync(s)) MessageBox.Show("Không tìm thấy mã.");
            await TaiLai();
        }

        private async void btnXoa_Click(object? sender, EventArgs e)
        {
            if (MessageBox.Show("Xóa sinh viên này?", "Xác nhận",
                    MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            if (!await sv.XoaAsync(txtMa.Text.Trim())) MessageBox.Show("Không tìm thấy mã.");
            await TaiLai();
        }

        private void txtMa_TextChanged(object sender, EventArgs e)
        {

        }
    }
}