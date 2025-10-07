using System;
using System.Windows.Forms;

public partial class Form1 : Form
{
    private System.ComponentModel.IContainer components = null;

    // Khai báo các thành phần MenuStrip
    private MenuStrip menuStrip1;
    private ToolStripMenuItem chứcNăngToolStripMenuItem;
    private ToolStripMenuItem quảnLýKhoaToolStripMenuItem;
    private ToolStripMenuItem tìmKiếmToolStripMenuItem;
    private ToolStripMenuItem thoátToolStripMenuItem;

    private Label label1;
    private Label label2;
    private Label label3;
    private Label label4;
    private TextBox txtStudentID;
    private TextBox txtFullName;
    private TextBox txtAverageScore;
    private ComboBox cboFaculty;
    private Button btnAdd;
    private Button btnEdit;
    private Button btnDelete;
    private DataGridView dgvStudent;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
            components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        this.components = new System.ComponentModel.Container();

        // Khởi tạo MenuStrip và các mục menu
        this.menuStrip1 = new MenuStrip();
        this.chứcNăngToolStripMenuItem = new ToolStripMenuItem();
        this.quảnLýKhoaToolStripMenuItem = new ToolStripMenuItem();
        this.tìmKiếmToolStripMenuItem = new ToolStripMenuItem();
        this.thoátToolStripMenuItem = new ToolStripMenuItem();

        this.label1 = new Label();
        this.label2 = new Label();
        this.label3 = new Label();
        this.label4 = new Label();
        this.txtStudentID = new TextBox();
        this.txtFullName = new TextBox();
        this.txtAverageScore = new TextBox();
        this.cboFaculty = new ComboBox();
        this.btnAdd = new Button();
        this.btnEdit = new Button();
        this.btnDelete = new Button();
        this.dgvStudent = new DataGridView();

        // Cấu hình MenuStrip
        this.menuStrip1.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.dgvStudent)).BeginInit();
        this.SuspendLayout();

        // menuStrip1
        this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
        this.menuStrip1.Items.AddRange(new ToolStripItem[] {
            this.chứcNăngToolStripMenuItem});
        this.menuStrip1.Location = new System.Drawing.Point(0, 0);
        this.menuStrip1.Name = "menuStrip1";
        this.menuStrip1.Size = new System.Drawing.Size(800, 28);
        this.menuStrip1.TabIndex = 0;
        this.menuStrip1.Text = "menuStrip1";

        // chứcNăngToolStripMenuItem
        this.chứcNăngToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] {
            this.quảnLýKhoaToolStripMenuItem,
            this.tìmKiếmToolStripMenuItem,
            this.thoátToolStripMenuItem});
        this.chứcNăngToolStripMenuItem.Name = "chứcNăngToolStripMenuItem";
        this.chứcNăngToolStripMenuItem.Size = new System.Drawing.Size(93, 24);
        this.chứcNăngToolStripMenuItem.Text = "Chức năng";

        // quảnLýKhoaToolStripMenuItem (F2)
        this.quảnLýKhoaToolStripMenuItem.Name = "quảnLýKhoaToolStripMenuItem";
        this.quảnLýKhoaToolStripMenuItem.ShortcutKeys = ((Keys)(Keys.F2));
        this.quảnLýKhoaToolStripMenuItem.Size = new System.Drawing.Size(224, 26);
        this.quảnLýKhoaToolStripMenuItem.Text = "Quản lý khoa";
        this.quảnLýKhoaToolStripMenuItem.Click += new System.EventHandler(this.MenuQuanLyKhoa_Click);

        // tìmKiếmToolStripMenuItem (Ctrl + F)
        this.tìmKiếmToolStripMenuItem.Name = "tìmKiếmToolStripMenuItem";
        this.tìmKiếmToolStripMenuItem.ShortcutKeys = ((Keys)((Keys.Control | Keys.F)));
        this.tìmKiếmToolStripMenuItem.Size = new System.Drawing.Size(224, 26);
        this.tìmKiếmToolStripMenuItem.Text = "Tìm kiếm";
        this.tìmKiếmToolStripMenuItem.Click += new System.EventHandler(this.MenuTimKiem_Click);

        // thoátToolStripMenuItem
        this.thoátToolStripMenuItem.Name = "thoátToolStripMenuItem";
        this.thoátToolStripMenuItem.Size = new System.Drawing.Size(224, 26);
        this.thoátToolStripMenuItem.Text = "Thoát";
        this.thoátToolStripMenuItem.Click += new System.EventHandler(this.MenuThoat_Click);

        // label1
        this.label1.AutoSize = true;
        this.label1.Location = new System.Drawing.Point(30, 60);
        this.label1.Name = "label1";
        this.label1.Size = new System.Drawing.Size(86, 17);
        this.label1.Text = "Mã Sinh Viên:";

        // label2
        this.label2.AutoSize = true;
        this.label2.Location = new System.Drawing.Point(30, 90);
        this.label2.Name = "label2";
        this.label2.Size = new System.Drawing.Size(69, 17);
        this.label2.Text = "Họ và tên:";

        // label3
        this.label3.AutoSize = true;
        this.label3.Location = new System.Drawing.Point(30, 120);
        this.label3.Name = "label3";
        this.label3.Size = new System.Drawing.Size(95, 17);
        this.label3.Text = "Điểm TB (0-10):";

        // label4
        this.label4.AutoSize = true;
        this.label4.Location = new System.Drawing.Point(30, 150);
        this.label4.Name = "label4";
        this.label4.Size = new System.Drawing.Size(46, 17);
        this.label4.Text = "Khoa:";

        // txtStudentID
        this.txtStudentID.Location = new System.Drawing.Point(140, 60);
        this.txtStudentID.Name = "txtStudentID";
        this.txtStudentID.Size = new System.Drawing.Size(200, 22);

        // txtFullName
        this.txtFullName.Location = new System.Drawing.Point(140, 90);
        this.txtFullName.Name = "txtFullName";
        this.txtFullName.Size = new System.Drawing.Size(200, 22);

        // txtAverageScore
        this.txtAverageScore.Location = new System.Drawing.Point(140, 120);
        this.txtAverageScore.Name = "txtAverageScore";
        this.txtAverageScore.Size = new System.Drawing.Size(200, 22);

        // cboFaculty
        this.cboFaculty.DropDownStyle = ComboBoxStyle.DropDownList;
        this.cboFaculty.Location = new System.Drawing.Point(140, 150);
        this.cboFaculty.Name = "cboFaculty";
        this.cboFaculty.Size = new System.Drawing.Size(200, 24);

        // btnAdd
        this.btnAdd.Location = new System.Drawing.Point(400, 60);
        this.btnAdd.Name = "btnAdd";
        this.btnAdd.Size = new System.Drawing.Size(100, 30);
        this.btnAdd.Text = "Thêm";
        this.btnAdd.UseVisualStyleBackColor = true;
        this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);

        // btnEdit
        this.btnEdit.Location = new System.Drawing.Point(400, 100);
        this.btnEdit.Name = "btnEdit";
        this.btnEdit.Size = new System.Drawing.Size(100, 30);
        this.btnEdit.Text = "Sửa";
        this.btnEdit.UseVisualStyleBackColor = true;
        this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);

        // btnDelete
        this.btnDelete.Location = new System.Drawing.Point(400, 140);
        this.btnDelete.Name = "btnDelete";
        this.btnDelete.Size = new System.Drawing.Size(100, 30);
        this.btnDelete.Text = "Xóa";
        this.btnDelete.UseVisualStyleBackColor = true;
        this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);

        // dgvStudent
        this.dgvStudent.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        this.dgvStudent.Location = new System.Drawing.Point(30, 200);
        this.dgvStudent.Name = "dgvStudent";
        this.dgvStudent.RowHeadersWidth = 51;
        this.dgvStudent.RowTemplate.Height = 24;
        this.dgvStudent.Size = new System.Drawing.Size(740, 270);
        this.dgvStudent.CellClick += new DataGridViewCellEventHandler(this.dgvStudent_CellClick);

        // Form1
        this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
        this.AutoScaleMode = AutoScaleMode.Font;
        this.ClientSize = new System.Drawing.Size(800, 470);
        this.Controls.Add(this.dgvStudent);
        this.Controls.Add(this.btnDelete);
        this.Controls.Add(this.btnEdit);
        this.Controls.Add(this.btnAdd);
        this.Controls.Add(this.cboFaculty);
        this.Controls.Add(this.txtAverageScore);
        this.Controls.Add(this.txtFullName);
        this.Controls.Add(this.txtStudentID);
        this.Controls.Add(this.label4);
        this.Controls.Add(this.label3);
        this.Controls.Add(this.label2);
        this.Controls.Add(this.label1);
        this.Controls.Add(this.menuStrip1);
        this.Name = "Form1";
        this.Text = "Quản Lý Sinh Viên";
        this.Load += new System.EventHandler(this.Form1_Load);
        this.menuStrip1.ResumeLayout(false);
        this.menuStrip1.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)(this.dgvStudent)).EndInit();
        this.ResumeLayout(false);
        this.PerformLayout();
    }
}