using System.Windows.Forms;
using System.Drawing; // Cần thiết cho Point, Size, Color

// Đổi tên class để khớp với tên file của bạn (Form2.Designer.cs)
public partial class Form2 : Form
{
    private System.ComponentModel.IContainer components = null;
    private GroupBox groupBox1;
    private Label label3;
    private Label label2;
    private Label label1;
    private TextBox txtTimKiemHoTen;
    private TextBox txtTimKiemMaSV;
    private ComboBox cboTimKiemKhoa;
    private Button btnTimKiem;
    private Button btnXoa;
    private Button btnTroVe;
    private DataGridView dgvKetQuaTimKiem;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
            components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        this.groupBox1 = new GroupBox();
        this.cboTimKiemKhoa = new ComboBox();
        this.txtTimKiemHoTen = new TextBox();
        this.txtTimKiemMaSV = new TextBox();
        this.label3 = new Label();
        this.label2 = new Label();
        this.label1 = new Label();
        this.btnTimKiem = new Button();
        this.btnXoa = new Button();
        this.btnTroVe = new Button();
        this.dgvKetQuaTimKiem = new DataGridView();
        this.groupBox1.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.dgvKetQuaTimKiem)).BeginInit();
        this.SuspendLayout();

        // groupBox1 (Thông Tin Tìm Kiếm)
        this.groupBox1.Controls.Add(this.cboTimKiemKhoa);
        this.groupBox1.Controls.Add(this.txtTimKiemHoTen);
        this.groupBox1.Controls.Add(this.txtTimKiemMaSV);
        this.groupBox1.Controls.Add(this.label3);
        this.groupBox1.Controls.Add(this.label2);
        this.groupBox1.Controls.Add(this.label1);
        this.groupBox1.Font = new Font("Microsoft Sans Serif", 10.2F, FontStyle.Bold, GraphicsUnit.Point, ((byte)(0)));
        this.groupBox1.Location = new Point(12, 12);
        this.groupBox1.Name = "groupBox1";
        this.groupBox1.Size = new Size(700, 150);
        this.groupBox1.TabIndex = 0;
        this.groupBox1.TabStop = false;
        this.groupBox1.Text = "Thông Tin Tìm Kiếm";

        // label1 (Mã SV)
        this.label1.AutoSize = true;
        this.label1.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point, ((byte)(0)));
        this.label1.Location = new Point(30, 35);
        this.label1.Name = "label1";
        this.label1.Size = new Size(54, 18);
        this.label1.Text = "Mã SV:";

        // txtTimKiemMaSV
        this.txtTimKiemMaSV.Location = new Point(150, 32);
        this.txtTimKiemMaSV.Name = "txtTimKiemMaSV";
        this.txtTimKiemMaSV.Size = new Size(250, 27);
        this.txtTimKiemMaSV.TabIndex = 0;

        // label2 (Họ Tên)
        this.label2.AutoSize = true;
        this.label2.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point, ((byte)(0)));
        this.label2.Location = new Point(30, 70);
        this.label2.Name = "label2";
        this.label2.Size = new Size(56, 18);
        this.label2.Text = "Họ Tên:";

        // txtTimKiemHoTen
        this.txtTimKiemHoTen.Location = new Point(150, 67);
        this.txtTimKiemHoTen.Name = "txtTimKiemHoTen";
        this.txtTimKiemHoTen.Size = new Size(250, 27);
        this.txtTimKiemHoTen.TabIndex = 1;

        // label3 (Khoa)
        this.label3.AutoSize = true;
        this.label3.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point, ((byte)(0)));
        this.label3.Location = new Point(30, 105);
        this.label3.Name = "label3";
        this.label3.Size = new Size(46, 18);
        this.label3.Text = "Khoa:";

        // cboTimKiemKhoa
        this.cboTimKiemKhoa.DropDownStyle = ComboBoxStyle.DropDownList;
        this.cboTimKiemKhoa.Location = new Point(150, 102);
        this.cboTimKiemKhoa.Name = "cboTimKiemKhoa";
        this.cboTimKiemKhoa.Size = new Size(250, 28);
        this.cboTimKiemKhoa.TabIndex = 2;

        // btnTimKiem
        this.btnTimKiem.Location = new Point(440, 175);
        this.btnTimKiem.Name = "btnTimKiem";
        this.btnTimKiem.Size = new Size(80, 30);
        this.btnTimKiem.Text = "Tìm Kiếm";
        this.btnTimKiem.UseVisualStyleBackColor = true;
        this.btnTimKiem.Click += new System.EventHandler(this.btnTimKiem_Click);

        // btnXoa
        this.btnXoa.Location = new Point(530, 175);
        this.btnXoa.Name = "btnXoa";
        this.btnXoa.Size = new Size(80, 30);
        this.btnXoa.Text = "Xóa";
        this.btnXoa.UseVisualStyleBackColor = true;
        this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);

        // btnTroVe
        this.btnTroVe.Location = new Point(620, 175);
        this.btnTroVe.Name = "btnTroVe";
        this.btnTroVe.Size = new Size(80, 30);
        this.btnTroVe.Text = "Trở về";
        this.btnTroVe.UseVisualStyleBackColor = true;
        this.btnTroVe.Click += new System.EventHandler(this.btnTroVe_Click);

        // dgvKetQuaTimKiem
        this.dgvKetQuaTimKiem.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        this.dgvKetQuaTimKiem.Location = new Point(12, 220);
        this.dgvKetQuaTimKiem.Name = "dgvKetQuaTimKiem";
        this.dgvKetQuaTimKiem.RowHeadersWidth = 51;
        this.dgvKetQuaTimKiem.RowTemplate.Height = 24;
        this.dgvKetQuaTimKiem.Size = new Size(700, 230);
        this.dgvKetQuaTimKiem.TabIndex = 1;

        // Form2
        this.AutoScaleDimensions = new SizeF(8F, 16F);
        this.AutoScaleMode = AutoScaleMode.Font;
        this.ClientSize = new Size(724, 461);
        this.Controls.Add(this.dgvKetQuaTimKiem);
        this.Controls.Add(this.btnTroVe);
        this.Controls.Add(this.btnXoa);
        this.Controls.Add(this.btnTimKiem);
        this.Controls.Add(this.groupBox1);
        this.Name = "Form2";
        this.Text = "Tìm kiếm";
        this.Load += new System.EventHandler(this.Form2_Load);
        this.groupBox1.ResumeLayout(false);
        this.groupBox1.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)(this.dgvKetQuaTimKiem)).EndInit();
        this.ResumeLayout(false);
    }
}