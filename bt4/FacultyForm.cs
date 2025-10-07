using System;
using System.Linq;
using System.Windows.Forms;
using System.ComponentModel.DataAnnotations;
namespace bt4
{
    public partial class FacultyForm : Form
    {
        public FacultyForm()
        {
            InitializeComponent();
        }

        private void FacultyForm_Load(object sender, EventArgs e)
        {
            LoadFacultyGrid();
        }

        private void LoadFacultyGrid()
        {
            try
            {
                using (var ctx = new QuanLySinhVienDBContext())
                {
                    dgvFaculty.DataSource = ctx.Faculties
                        .Select(f => new { f.FacultyID, f.FacultyName })
                        .ToList();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh sách khoa: " + ex.Message);
            }
        }

        private void dgvFaculty_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvFaculty.Rows[e.RowIndex].DataBoundItem != null)
            {
                var row = dgvFaculty.Rows[e.RowIndex];
                txtFacultyID.Text = row.Cells["FacultyID"].Value?.ToString();
                txtFacultyName.Text = row.Cells["FacultyName"].Value?.ToString();
                txtFacultyID.Enabled = false;
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            var id = txtFacultyID.Text.Trim();
            var name = txtFacultyName.Text.Trim();
            if (string.IsNullOrWhiteSpace(id) || string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ Mã và Tên Khoa.");
                return;
            }

            try
            {
                using (var ctx = new QuanLySinhVienDBContext())
                {
                    if (ctx.Faculties.Any(f => f.FacultyID == id))
                    {
                        MessageBox.Show("Mã khoa đã tồn tại.");
                        return;
                    }
                    ctx.Faculties.Add(new Faculty { FacultyID = id, FacultyName = name });
                    ctx.SaveChanges();
                }
                MessageBox.Show("Thêm khoa thành công.");
                ClearFacultyInputs();
                LoadFacultyGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi thêm khoa: " + ex.Message);
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            var id = txtFacultyID.Text.Trim();
            var name = txtFacultyName.Text.Trim();
            if (string.IsNullOrWhiteSpace(id))
            {
                MessageBox.Show("Chọn khoa để sửa.");
                return;
            }
            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Tên khoa không được rỗng.");
                return;
            }

            try
            {
                using (var ctx = new QuanLySinhVienDBContext())
                {
                    var faculty = ctx.Faculties.FirstOrDefault(f => f.FacultyID == id);
                    if (faculty == null)
                    {
                        MessageBox.Show("Không tìm thấy khoa.");
                        return;
                    }
                    faculty.FacultyName = name;
                    ctx.SaveChanges();
                }
                MessageBox.Show("Cập nhật thành công.");
                ClearFacultyInputs();
                LoadFacultyGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi cập nhật: " + ex.Message);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            var id = txtFacultyID.Text.Trim();
            if (string.IsNullOrWhiteSpace(id))
            {
                MessageBox.Show("Chọn khoa để xóa.");
                return;
            }

            if (MessageBox.Show("Xóa khoa này?", "Xác nhận", MessageBoxButtons.YesNo) != DialogResult.Yes)
                return;

            try
            {
                using (var ctx = new QuanLySinhVienDBContext())
                {
                    var faculty = ctx.Faculties.FirstOrDefault(f => f.FacultyID == id);
                    if (faculty == null)
                    {
                        MessageBox.Show("Không tìm thấy khoa.");
                        return;
                    }
                    if (ctx.Students.Any(s => s.FacultyID == id))
                    {
                        MessageBox.Show("Không thể xóa vì còn sinh viên thuộc khoa này.");
                        return;
                    }
                    ctx.Faculties.Remove(faculty);
                    ctx.SaveChanges();
                }
                MessageBox.Show("Xóa thành công.");
                ClearFacultyInputs();
                LoadFacultyGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi xóa: " + ex.Message);
            }
        }

        private void ClearFacultyInputs()
        {
            txtFacultyID.Enabled = true;
            txtFacultyID.Text = "";
            txtFacultyName.Text = "";
        }
    }
}