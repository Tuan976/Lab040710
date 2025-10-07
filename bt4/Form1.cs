using System;
using System.Linq;
using System.Windows.Forms;
using Microsoft.EntityFrameworkCore;
// Bỏ comment dòng dưới nếu Form2 và Form3 nằm trong cùng namespace
// using bt4; 

public partial class Form1 : Form
{
    private readonly QuanLySinhVienDBContext _context = new QuanLySinhVienDBContext();

    public Form1()
    {
        InitializeComponent();
    }

    private void Form1_Load(object sender, EventArgs e)
    {
        // _context.Database.EnsureCreated();
        LoadDataToDataGridView();
        LoadFacultyToComboBox();
    }

    private void LoadDataToDataGridView()
    {
        var students = _context.Students
            .Include(s => s.Faculty)
            .Select(s => new
            {
                s.StudentID,
                s.FullName,
                s.AverageScore,
                FacultyName = s.Faculty.FacultyName,
                s.FacultyID
            })
            .ToList();

        dgvStudent.DataSource = students;
        if (dgvStudent.Columns.Contains("FacultyID"))
        {
            dgvStudent.Columns["FacultyID"].Visible = false;
        }
    }

    private void LoadFacultyToComboBox()
    {
        cboFaculty.DataSource = _context.Faculties.ToList();
        cboFaculty.DisplayMember = "FacultyName";
        cboFaculty.ValueMember = "FacultyID";
    }

    private void ResetInputFields()
    {
        txtStudentID.Text = "";
        txtFullName.Text = "";
        txtAverageScore.Text = "";
        cboFaculty.SelectedIndex = -1;
        txtStudentID.ReadOnly = false;
    }

    private bool ValidateInput()
    {
        if (string.IsNullOrEmpty(txtStudentID.Text) ||
            string.IsNullOrEmpty(txtFullName.Text) ||
            string.IsNullOrEmpty(txtAverageScore.Text) ||
            cboFaculty.SelectedValue == null)
        {
            MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return false;
        }

        if (txtStudentID.Text.Length != 10)
        {
            MessageBox.Show("Mã số sinh viên phải có 10 ký tự!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return false;
        }

        if (!double.TryParse(txtAverageScore.Text, out double score) || score < 0 || score > 10)
        {
            MessageBox.Show("Điểm trung bình không hợp lệ (phải là số từ 0 đến 10)!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return false;
        }

        return true;
    }

    private void btnAdd_Click(object sender, EventArgs e)
    {
        if (!ValidateInput()) return;

        try
        {
            var newStudent = new Student
            {
                StudentID = txtStudentID.Text,
                FullName = txtFullName.Text,
                AverageScore = double.Parse(txtAverageScore.Text),
                FacultyID = cboFaculty.SelectedValue.ToString()
            };

            if (_context.Students.Any(s => s.StudentID == newStudent.StudentID))
            {
                MessageBox.Show("Mã sinh viên đã tồn tại, hãy dùng chức năng Sửa!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _context.Students.Add(newStudent);
            _context.SaveChanges();

            LoadDataToDataGridView();
            ResetInputFields();
            MessageBox.Show("Thêm mới dữ liệu thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Lỗi khi thêm mới: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void btnEdit_Click(object sender, EventArgs e)
    {
        if (!ValidateInput()) return;

        string studentId = txtStudentID.Text;
        var existingStudent = _context.Students.Find(studentId);

        if (existingStudent == null)
        {
            MessageBox.Show("Không tìm thấy MSSV cần sửa!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        try
        {
            existingStudent.FullName = txtFullName.Text;
            existingStudent.AverageScore = double.Parse(txtAverageScore.Text);
            existingStudent.FacultyID = cboFaculty.SelectedValue.ToString();

            _context.SaveChanges();

            LoadDataToDataGridView();
            ResetInputFields();
            MessageBox.Show("Cập nhật dữ liệu thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Lỗi khi cập nhật: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void btnDelete_Click(object sender, EventArgs e)
    {
        string studentId = txtStudentID.Text;
        if (string.IsNullOrEmpty(studentId))
        {
            MessageBox.Show("Vui lòng chọn sinh viên cần xóa!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var studentToDelete = _context.Students.Find(studentId);

        if (studentToDelete == null)
        {
            MessageBox.Show("Không tìm thấy MSSV cần xóa!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        var confirmResult = MessageBox.Show($"Bạn có chắc chắn muốn xóa sinh viên {studentId} - {studentToDelete.FullName}?",
                                            "Xác nhận Xóa",
                                            MessageBoxButtons.YesNo,
                                            MessageBoxIcon.Question);

        if (confirmResult == DialogResult.Yes)
        {
            try
            {
                _context.Students.Remove(studentToDelete);
                _context.SaveChanges();

                LoadDataToDataGridView();
                ResetInputFields();
                MessageBox.Show("Xóa sinh viên thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi xóa: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

    private void dgvStudent_CellClick(object sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex >= 0)
        {
            DataGridViewRow row = dgvStudent.Rows[e.RowIndex];

            string studentID = row.Cells["StudentID"].Value.ToString();
            string facultyID = row.Cells["FacultyID"].Value?.ToString();

            txtStudentID.Text = studentID;
            txtFullName.Text = row.Cells["FullName"].Value.ToString();
            txtAverageScore.Text = row.Cells["AverageScore"].Value.ToString();

            if (facultyID != null)
            {
                cboFaculty.SelectedValue = facultyID;
            }

            txtStudentID.ReadOnly = true;
        }
    }

    // Xử lý Menu
    private void MenuQuanLyKhoa_Click(object sender, EventArgs e)
    {
        // MỞ FORM QUẢN LÝ KHOA (Form3)
        // Đây là phần đã được chỉnh sửa để mở Form3 và tải lại dữ liệu
        Form3 fQuanLyKhoa = new Form3();
        fQuanLyKhoa.ShowDialog();

        // Tải lại ComboBox và DataGridView sau khi Form3 đóng, 
        // để cập nhật các thay đổi về khoa.
        LoadFacultyToComboBox();
        LoadDataToDataGridView();
    }

    private void MenuTimKiem_Click(object sender, EventArgs e)
    {
        // Mở Form Tìm kiếm (Form2)
        Form2 fTimKiem = new Form2();
        fTimKiem.ShowDialog();
    }

    private void MenuThoat_Click(object sender, EventArgs e)
    {
        Application.Exit();
    }

    // Xử lý Phím tắt
    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        if (keyData == Keys.F2)
        {
            MenuQuanLyKhoa_Click(this, EventArgs.Empty);
            return true;
        }
        if (keyData == (Keys.Control | Keys.F))
        {
            MenuTimKiem_Click(this, EventArgs.Empty);
            return true;
        }
        return base.ProcessCmdKey(ref msg, keyData);
    }
}