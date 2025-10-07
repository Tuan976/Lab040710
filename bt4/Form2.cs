using System;
using System.Linq;
using System.Windows.Forms;
using Microsoft.EntityFrameworkCore;
// Bỏ comment dòng dưới nếu Form2 và các Model nằm trong namespace khác
// using bt4; 

public partial class Form2 : Form
{
    private readonly QuanLySinhVienDBContext _context = new QuanLySinhVienDBContext();

    public Form2()
    {
        InitializeComponent();
    }

    private void Form2_Load(object sender, EventArgs e)
    {
        LoadFacultyToComboBox();
        // ResetSearchFields() được gọi trong LoadFacultyToComboBox
    }

    private void LoadFacultyToComboBox()
    {
        // Lấy danh sách Khoa từ database
        var faculties = _context.Faculties.ToList();

        // Thêm mục "(Tất cả Khoa)" vào vị trí đầu tiên (index 0)
        // Dùng FacultyID = null để đại diện cho việc không lọc theo Khoa
        faculties.Insert(0, new Faculty { FacultyID = null, FacultyName = "(Tất cả Khoa)" });

        // 1. Gán DataSource đầu tiên
        cboTimKiemKhoa.DataSource = faculties;

        // 2. Gán DisplayMember và ValueMember sau
        cboTimKiemKhoa.DisplayMember = "FacultyName";
        cboTimKiemKhoa.ValueMember = "FacultyID";

        // 3. Đặt SelectedIndex sau cùng và chỉ khi có mục
        if (cboTimKiemKhoa.Items.Count > 0)
        {
            cboTimKiemKhoa.SelectedIndex = 0;
        }
    }

    private void btnTimKiem_Click(object sender, EventArgs e)
    {
        string maSV = txtTimKiemMaSV.Text.Trim();
        string hoTen = txtTimKiemHoTen.Text.Trim();

        // Lấy FacultyID, nếu SelectedValue là null (Tất cả Khoa), thì gán null
        string khoaID = cboTimKiemKhoa.SelectedValue?.ToString();

        var query = _context.Students.Include(s => s.Faculty).AsQueryable();

        // Lọc theo Mã SV (tìm kiếm tương đối)
        if (!string.IsNullOrEmpty(maSV))
        {
            query = query.Where(s => s.StudentID.Contains(maSV));
        }

        // Lọc theo Họ Tên (tìm kiếm tương đối)
        if (!string.IsNullOrEmpty(hoTen))
        {
            query = query.Where(s => s.FullName.Contains(hoTen));
        }

        // Lọc theo Khoa (Chỉ áp dụng nếu không phải là "(Tất cả Khoa)")
        if (khoaID != null && cboTimKiemKhoa.SelectedIndex > 0)
        {
            query = query.Where(s => s.FacultyID == khoaID);
        }

        var results = query.Select(s => new
        {
            s.StudentID,
            s.FullName,
            TenKhoa = s.Faculty.FacultyName,
            DiemTB = s.AverageScore,
            s.FacultyID
        }).ToList();

        dgvKetQuaTimKiem.DataSource = results;

        // Ẩn cột FacultyID
        if (dgvKetQuaTimKiem.Columns.Contains("FacultyID"))
        {
            dgvKetQuaTimKiem.Columns["FacultyID"].Visible = false;
        }

        MessageBox.Show($"Tìm thấy {results.Count} sinh viên thỏa mãn điều kiện.", "Kết quả", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    // Nút Xóa (Reset)
    private void btnXoa_Click(object sender, EventArgs e)
    {
        ResetSearchFields();
    }

    // Thiết lập lại các trường tìm kiếm về giá trị mặc định
    private void ResetSearchFields()
    {
        txtTimKiemMaSV.Text = "";
        txtTimKiemHoTen.Text = "";

        // KHẮC PHỤC LỖI: Chỉ đặt SelectedIndex = 0 nếu ComboBox có mục
        if (cboTimKiemKhoa.Items.Count > 0)
        {
            cboTimKiemKhoa.SelectedIndex = 0;
        }

        dgvKetQuaTimKiem.DataSource = null;
    }

    // Nút Trở về
    private void btnTroVe_Click(object sender, EventArgs e)
    {
        this.Close();
    }
}