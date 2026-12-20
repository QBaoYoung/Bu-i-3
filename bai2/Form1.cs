using bai2.Models;
using Microsoft.EntityFrameworkCore;

namespace bai2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private async void Form1_Load(object sender, EventArgs e)
        {
            lblTrangThai.Text = "Sẵn sàng.";
            await TaiDanhSach();
            await TaiLop();
        }

        // ===== READ =====
        private async Task TaiDanhSach()
        {
            try
            {
                using (var context = new AppDbContext())
                {
                    List<Student> danhSach = await context.Students
                        .Include(s => s.Class1)
                        .ToListAsync();
                    dgvSinhVien.AutoGenerateColumns = true;
                    dgvSinhVien.DataSource = null;
                    dgvSinhVien.DataSource = danhSach;
                    CauHinhLuoi();
                    lblTrangThai.Text = $"Đã tải {danhSach.Count} sinh viên.";
                    lblTrangThai.ForeColor = System.Drawing.Color.DarkGreen;
                }
            }
            catch (Exception ex)
            {
                lblTrangThai.Text = "Lỗi: " + ex.Message;
                lblTrangThai.ForeColor = System.Drawing.Color.Red;
            }
        }

        private async void btnTaiLai_Click(object sender, EventArgs e)
        {
            await TaiDanhSach();
        }

        // ===== Chọn dòng -> hiển thị lên ô nhập =====
        private void dgvSinhVien_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvSinhVien.CurrentRow?.DataBoundItem is Student sv)
            {
                txtHoTen.Text = sv.FullName;
                txtDiem.Text = sv.Grade.ToString();
            }
        }

        // ===== CREATE =====
        private async void btnThem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtHoTen.Text))
            {
                MessageBox.Show("Vui lòng nhập họ tên!");
                return;
            }
            if (!double.TryParse(txtDiem.Text, out double diem))
            {
                MessageBox.Show("Điểm không hợp lệ!");
                return;
            }
            if (cboLop.SelectedValue is not int classId)
            {
                MessageBox.Show("Vui lòng chọn lớp!");
                return;
            }

            try
            {
                using (var context = new AppDbContext())
                {
                    context.Students.Add(new Student { FullName = txtHoTen.Text, Grade = diem, Class1Id = classId });
                    await context.SaveChangesAsync();
                }
                lblTrangThai.Text = "Đã thêm sinh viên mới!";
                lblTrangThai.ForeColor = System.Drawing.Color.DarkGreen;
                txtHoTen.Clear();
                txtDiem.Clear();
                await TaiDanhSach();
            }
            catch (Exception ex)
            {
                lblTrangThai.Text = "Lỗi: " + ex.Message;
                lblTrangThai.ForeColor = System.Drawing.Color.Red;
            }
        }

        // ===== UPDATE =====
        private async void btnSua_Click(object sender, EventArgs e)
        {
            if (dgvSinhVien.CurrentRow?.DataBoundItem is not Student svDangChon)
            {
                MessageBox.Show("Vui lòng chọn một dòng để sửa!");
                return;
            }
            if (string.IsNullOrWhiteSpace(txtHoTen.Text))
            {
                MessageBox.Show("Vui lòng nhập họ tên!");
                return;
            }
            if (!double.TryParse(txtDiem.Text, out double diemMoi))
            {
                MessageBox.Show("Điểm không hợp lệ!");
                return;
            }
            try
            {
                using (var context = new AppDbContext())
                {
                    Student? sv = await context.Students.FindAsync(svDangChon.Id);
                    if (sv != null)
                    {
                        sv.FullName = txtHoTen.Text;
                        sv.Grade = diemMoi;
                        await context.SaveChangesAsync();
                    }
                }
                await TaiDanhSach();
                lblTrangThai.Text = "Đã cập nhật thông tin!";
                lblTrangThai.ForeColor = System.Drawing.Color.DarkGreen;
            }
            catch (Exception ex)
            {
                lblTrangThai.Text = "Lỗi: " + ex.Message;
                lblTrangThai.ForeColor = System.Drawing.Color.Red;
            }
        }

        // ===== DELETE =====
        private async void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvSinhVien.CurrentRow?.DataBoundItem is not Student svDangChon)
            {
                MessageBox.Show("Vui lòng chọn một dòng để xóa!");
                return;
            }
            DialogResult ketQua = MessageBox.Show(
                $"Bạn có chắc muốn xóa \"{svDangChon.FullName}\"?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);
            if (ketQua != DialogResult.Yes) return;

            try
            {
                using (var context = new AppDbContext())
                {
                    Student? sv = await context.Students.FindAsync(svDangChon.Id);
                    if (sv != null)
                    {
                        context.Students.Remove(sv);
                        await context.SaveChangesAsync();
                    }
                }
                txtHoTen.Clear();
                txtDiem.Clear();
                await TaiDanhSach();
                lblTrangThai.Text = "Đã xóa sinh viên!";
                lblTrangThai.ForeColor = System.Drawing.Color.DarkGreen;
            }
            catch (Exception ex)
            {
                lblTrangThai.Text = "Lỗi: " + ex.Message;
                lblTrangThai.ForeColor = System.Drawing.Color.Red;
            }
        }

        // ===== LINQ: Lọc sinh viên đạt =====
        private async void btnLocDat_Click(object sender, EventArgs e)
        {
            try
            {
                using (var context = new AppDbContext())
                {
                    List<Student> ketQua = await context.Students
                        .Include(s => s.Class1)
                        .Where(sv => sv.Grade >= 5)
                        .OrderByDescending(sv => sv.Grade)
                        .ToListAsync();
                    dgvSinhVien.DataSource = null;
                    dgvSinhVien.DataSource = ketQua;
                    lblTrangThai.Text = $"Tìm thấy {ketQua.Count} sinh viên đạt (>=5).";
                    lblTrangThai.ForeColor = System.Drawing.Color.DarkGreen;
                }
            }
            catch (Exception ex)
            {
                lblTrangThai.Text = "Lỗi: " + ex.Message;
                lblTrangThai.ForeColor = System.Drawing.Color.Red;
            }
        }

        private void dgvSinhVien_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvSinhVien.CurrentRow?.DataBoundItem is Student sv)
            {
                txtHoTen.Text = sv.FullName;
                txtDiem.Text = sv.Grade.ToString();
            }

        }
        private async Task TaiLop()
        {
            using var context = new AppDbContext();
            cboLop.DataSource = await context.Classes.ToListAsync();
            cboLop.DisplayMember = "FullName";
            cboLop.ValueMember = "Id";
        }
    
    private void CauHinhLuoi()
        {
            dgvSinhVien.Columns["Class1"].Visible = false;       // ẩn cột Class1
            

            dgvSinhVien.Columns["FullName"].HeaderText = "Họ tên";
            dgvSinhVien.Columns["Grade"].HeaderText = "Điểm";
            dgvSinhVien.Columns["TenLop"].HeaderText = "Tên lớp";
        }
    }
    }