using System;
using System.Linq;
using System.Windows.Forms;
using Microsoft.EntityFrameworkCore;

public partial class Form3 : Form
{
    private readonly QuanLySinhVienDBContext _context = new QuanLySinhVienDBContext();

    public Form3()
    {
        InitializeComponent();
    }

    private void Form3_Load(object sender, EventArgs e)
    {
        LoadDataToDataGridView();
        ResetInputFields();
    }

    private void LoadDataToDataGridView()
    {
        var faculties = _context.Faculties.ToList();
        dgvFaculty.DataSource = faculties;
    }

    private void ResetInputFields()
    {
        txtFacultyID.Text = "";
        txtFacultyName.Text = "";
        txtFacultyID.ReadOnly = false;
    }

    private bool ValidateInput()
    {
        if (string.IsNullOrEmpty(txtFacultyID.Text) || string.IsNullOrEmpty(txtFacultyName.Text))
        {
            MessageBox.Show("Vui lòng nhập đầy đủ Mã Khoa và Tên Khoa!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return false;
        }
        return true;
    }

    // Xử lý sự kiện CellClick để hiển thị thông tin lên TextBox
    private void dgvFaculty_CellClick(object sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex >= 0)
        {
            DataGridViewRow row = dgvFaculty.Rows[e.RowIndex];

            // Đảm bảo không chọn hàng trống cuối cùng
            if (row.Cells["FacultyID"].Value == null) return;

            txtFacultyID.Text = row.Cells["FacultyID"].Value.ToString();
            txtFacultyName.Text = row.Cells["FacultyName"].Value.ToString();

            // Không cho phép sửa Mã Khoa khi đang ở chế độ Sửa/Xóa
            txtFacultyID.ReadOnly = true;
        }
    }

    // Thêm Khoa
    private void btnAdd_Click(object sender, EventArgs e)
    {
        if (!ValidateInput()) return;

        string facultyId = txtFacultyID.Text.Trim();

        if (_context.Faculties.Any(f => f.FacultyID == facultyId))
        {
            MessageBox.Show("Mã Khoa đã tồn tại, hãy dùng chức năng Sửa!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            var newFaculty = new Faculty
            {
                FacultyID = facultyId,
                FacultyName = txtFacultyName.Text.Trim()
            };

            _context.Faculties.Add(newFaculty);
            _context.SaveChanges();

            LoadDataToDataGridView();
            ResetInputFields();
            MessageBox.Show("Thêm Khoa thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Lỗi khi thêm mới: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    // Sửa Khoa
    private void btnEdit_Click(object sender, EventArgs e)
    {
        if (!ValidateInput()) return;

        string facultyId = txtFacultyID.Text.Trim();
        var existingFaculty = _context.Faculties.Find(facultyId);

        if (existingFaculty == null)
        {
            MessageBox.Show("Không tìm thấy Mã Khoa cần sửa!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        try
        {
            existingFaculty.FacultyName = txtFacultyName.Text.Trim();

            // _context.Entry(existingFaculty).State = EntityState.Modified; // Không cần thiết nếu EF Core đang theo dõi đối tượng
            _context.SaveChanges();

            LoadDataToDataGridView();
            ResetInputFields();
            MessageBox.Show("Cập nhật Khoa thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Lỗi khi cập nhật: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    // Xóa Khoa
    private void btnDelete_Click(object sender, EventArgs e)
    {
        string facultyId = txtFacultyID.Text.Trim();
        if (string.IsNullOrEmpty(facultyId))
        {
            MessageBox.Show("Vui lòng chọn Khoa cần xóa!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var facultyToDelete = _context.Faculties.Find(facultyId);

        if (facultyToDelete == null)
        {
            MessageBox.Show("Không tìm thấy Mã Khoa cần xóa!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        // Kiểm tra xem có sinh viên nào thuộc khoa này không
        if (_context.Students.Any(s => s.FacultyID == facultyId))
        {
            MessageBox.Show("Không thể xóa khoa này vì có sinh viên đang thuộc khoa. Vui lòng chuyển sinh viên sang khoa khác trước!",
                            "Lỗi Ràng Buộc", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        var confirmResult = MessageBox.Show($"Bạn có chắc chắn muốn xóa khoa {facultyId} - {facultyToDelete.FacultyName}?",
                                            "Xác nhận Xóa",
                                            MessageBoxButtons.YesNo,
                                            MessageBoxIcon.Question);

        if (confirmResult == DialogResult.Yes)
        {
            try
            {
                _context.Faculties.Remove(facultyToDelete);
                _context.SaveChanges();

                LoadDataToDataGridView();
                ResetInputFields();
                MessageBox.Show("Xóa Khoa thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi xóa: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

    private void btnTroVe_Click(object sender, EventArgs e)
    {
        this.Close(); // Đóng Form Quản lý Khoa
    }
}