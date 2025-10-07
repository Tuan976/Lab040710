using System;
using System.ComponentModel;
using System.Windows.Forms;

namespace bt4
{
    partial class FacultyForm
    {
        private IContainer components = null;
        private DataGridView dgvFaculty;
        private TextBox txtFacultyID;
        private TextBox txtFacultyName;
        private Label lblFacultyID;
        private Label lblFacultyName;
        private Button btnAdd;
        private Button btnEdit;
        private Button btnDelete;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.dgvFaculty = new DataGridView();
            this.txtFacultyID = new TextBox();
            this.txtFacultyName = new TextBox();
            this.lblFacultyID = new Label();
            this.lblFacultyName = new Label();
            this.btnAdd = new Button();
            this.btnEdit = new Button();
            this.btnDelete = new Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvFaculty)).BeginInit();
            this.SuspendLayout();
            // lblFacultyID
            this.lblFacultyID.AutoSize = true;
            this.lblFacultyID.Location = new System.Drawing.Point(30, 25);
            this.lblFacultyID.Name = "lblFacultyID";
            this.lblFacultyID.Size = new System.Drawing.Size(61, 17);
            this.lblFacultyID.Text = "Mã khoa:";
            // txtFacultyID
            this.txtFacultyID.Location = new System.Drawing.Point(120, 22);
            this.txtFacultyID.Name = "txtFacultyID";
            this.txtFacultyID.Size = new System.Drawing.Size(180, 22);
            // lblFacultyName
            this.lblFacultyName.AutoSize = true;
            this.lblFacultyName.Location = new System.Drawing.Point(30, 60);
            this.lblFacultyName.Name = "lblFacultyName";
            this.lblFacultyName.Size = new System.Drawing.Size(69, 17);
            this.lblFacultyName.Text = "Tên khoa:";
            // txtFacultyName
            this.txtFacultyName.Location = new System.Drawing.Point(120, 57);
            this.txtFacultyName.Name = "txtFacultyName";
            this.txtFacultyName.Size = new System.Drawing.Size(250, 22);
            // btnAdd
            this.btnAdd.Location = new System.Drawing.Point(400, 20);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(90, 28);
            this.btnAdd.Text = "Thêm";
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new EventHandler(this.btnAdd_Click);
            // btnEdit
            this.btnEdit.Location = new System.Drawing.Point(400, 54);
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.Size = new System.Drawing.Size(90, 28);
            this.btnEdit.Text = "Sửa";
            this.btnEdit.UseVisualStyleBackColor = true;
            this.btnEdit.Click += new EventHandler(this.btnEdit_Click);
            // btnDelete
            this.btnDelete.Location = new System.Drawing.Point(400, 88);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(90, 28);
            this.btnDelete.Text = "Xóa";
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new EventHandler(this.btnDelete_Click);
            // dgvFaculty
            this.dgvFaculty.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvFaculty.Location = new System.Drawing.Point(30, 140);
            this.dgvFaculty.Name = "dgvFaculty";
            this.dgvFaculty.RowHeadersWidth = 51;
            this.dgvFaculty.RowTemplate.Height = 24;
            this.dgvFaculty.Size = new System.Drawing.Size(460, 250);
            this.dgvFaculty.CellClick += new DataGridViewCellEventHandler(this.dgvFaculty_CellClick);
            // FacultyForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(530, 410);
            this.Controls.Add(this.dgvFaculty);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnEdit);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.txtFacultyName);
            this.Controls.Add(this.txtFacultyID);
            this.Controls.Add(this.lblFacultyName);
            this.Controls.Add(this.lblFacultyID);
            this.Name = "FacultyForm";
            this.Text = "Quản Lý Khoa";
            this.Load += new EventHandler(this.FacultyForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvFaculty)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}