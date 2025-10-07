using System.Windows.Forms;

public partial class Form3 : Form
{
    private System.ComponentModel.IContainer components = null;
    private Label label1;
    private Label label2;
    private TextBox txtFacultyID;
    private TextBox txtFacultyName;
    private Button btnAdd;
    private Button btnEdit;
    private Button btnDelete;
    private Button btnTroVe;
    private DataGridView dgvFaculty;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
            components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        this.label1 = new Label();
        this.label2 = new Label();
        this.txtFacultyID = new TextBox();
        this.txtFacultyName = new TextBox();
        this.btnAdd = new Button();
        this.btnEdit = new Button();
        this.btnDelete = new Button();
        this.btnTroVe = new Button();
        this.dgvFaculty = new DataGridView();
        ((System.ComponentModel.ISupportInitialize)(this.dgvFaculty)).BeginInit();
        this.SuspendLayout();

        // label1 (Mã Khoa)
        this.label1.AutoSize = true;
        this.label1.Location = new System.Drawing.Point(30, 30);
        this.label1.Name = "label1";
        this.label1.Size = new System.Drawing.Size(66, 17);
        this.label1.Text = "Mã Khoa:";

        // label2 (Tên Khoa)
        this.label2.AutoSize = true;
        this.label2.Location = new System.Drawing.Point(30, 70);
        this.label2.Name = "label2";
        this.label2.Size = new System.Drawing.Size(72, 17);
        this.label2.Text = "Tên Khoa:";

        // txtFacultyID
        this.txtFacultyID.Location = new System.Drawing.Point(120, 30);
        this.txtFacultyID.Name = "txtFacultyID";
        this.txtFacultyID.Size = new System.Drawing.Size(200, 22);

        // txtFacultyName
        this.txtFacultyName.Location = new System.Drawing.Point(120, 70);
        this.txtFacultyName.Name = "txtFacultyName";
        this.txtFacultyName.Size = new System.Drawing.Size(200, 22);

        // btnAdd
        this.btnAdd.Location = new System.Drawing.Point(350, 25);
        this.btnAdd.Name = "btnAdd";
        this.btnAdd.Size = new System.Drawing.Size(90, 30);
        this.btnAdd.Text = "Thêm";
        this.btnAdd.UseVisualStyleBackColor = true;
        this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);

        // btnEdit
        this.btnEdit.Location = new System.Drawing.Point(350, 65);
        this.btnEdit.Name = "btnEdit";
        this.btnEdit.Size = new System.Drawing.Size(90, 30);
        this.btnEdit.Text = "Sửa";
        this.btnEdit.UseVisualStyleBackColor = true;
        this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);

        // btnDelete
        this.btnDelete.Location = new System.Drawing.Point(450, 25);
        this.btnDelete.Name = "btnDelete";
        this.btnDelete.Size = new System.Drawing.Size(90, 30);
        this.btnDelete.Text = "Xóa";
        this.btnDelete.UseVisualStyleBackColor = true;
        this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);

        // btnTroVe
        this.btnTroVe.Location = new System.Drawing.Point(450, 65);
        this.btnTroVe.Name = "btnTroVe";
        this.btnTroVe.Size = new System.Drawing.Size(90, 30);
        this.btnTroVe.Text = "Trở về";
        this.btnTroVe.UseVisualStyleBackColor = true;
        this.btnTroVe.Click += new System.EventHandler(this.btnTroVe_Click);

        // dgvFaculty
        this.dgvFaculty.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        this.dgvFaculty.Location = new System.Drawing.Point(30, 120);
        this.dgvFaculty.Name = "dgvFaculty";
        this.dgvFaculty.RowHeadersWidth = 51;
        this.dgvFaculty.RowTemplate.Height = 24;
        this.dgvFaculty.Size = new System.Drawing.Size(510, 250);
        this.dgvFaculty.CellClick += new DataGridViewCellEventHandler(this.dgvFaculty_CellClick);

        // Form3
        this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
        this.AutoScaleMode = AutoScaleMode.Font;
        this.ClientSize = new System.Drawing.Size(570, 400);
        this.Controls.Add(this.dgvFaculty);
        this.Controls.Add(this.btnTroVe);
        this.Controls.Add(this.btnDelete);
        this.Controls.Add(this.btnEdit);
        this.Controls.Add(this.btnAdd);
        this.Controls.Add(this.txtFacultyName);
        this.Controls.Add(this.txtFacultyID);
        this.Controls.Add(this.label2);
        this.Controls.Add(this.label1);
        this.Name = "Form3";
        this.Text = "Quản Lý Khoa";
        this.Load += new System.EventHandler(this.Form3_Load);
        ((System.ComponentModel.ISupportInitialize)(this.dgvFaculty)).EndInit();
        this.ResumeLayout(false);
        this.PerformLayout();
    }
}