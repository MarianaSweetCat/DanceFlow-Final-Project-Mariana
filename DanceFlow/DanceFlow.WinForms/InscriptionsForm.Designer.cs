namespace DanceFlow.WinForms;

partial class InscriptionsForm
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        pnlTop = new Panel();
        lblTitle = new Label();
        lblStudent = new Label();
        cmbStudent = new ComboBox();
        lblClass = new Label();
        cmbClass = new ComboBox();
        lblDate = new Label();
        dtpDate = new DateTimePicker();
        btnAdd = new Button();
        btnUpdate = new Button();
        btnDelete = new Button();
        lblFilterStudent = new Label();
        cmbFilterStudent = new ComboBox();
        btnFilterStudent = new Button();
        lblFilterClass = new Label();
        cmbFilterClass = new ComboBox();
        btnFilterClass = new Button();
        btnShowAll = new Button();
        dgvInscriptions = new DataGridView();
        pnlTop.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvInscriptions).BeginInit();
        SuspendLayout();
        // 
        // pnlTop
        // 
        pnlTop.Controls.Add(lblTitle);
        pnlTop.Controls.Add(lblStudent);
        pnlTop.Controls.Add(cmbStudent);
        pnlTop.Controls.Add(lblClass);
        pnlTop.Controls.Add(cmbClass);
        pnlTop.Controls.Add(lblDate);
        pnlTop.Controls.Add(dtpDate);
        pnlTop.Controls.Add(btnAdd);
        pnlTop.Controls.Add(btnUpdate);
        pnlTop.Controls.Add(btnDelete);
        pnlTop.Controls.Add(lblFilterStudent);
        pnlTop.Controls.Add(cmbFilterStudent);
        pnlTop.Controls.Add(btnFilterStudent);
        pnlTop.Controls.Add(lblFilterClass);
        pnlTop.Controls.Add(cmbFilterClass);
        pnlTop.Controls.Add(btnFilterClass);
        pnlTop.Controls.Add(btnShowAll);
        pnlTop.Dock = DockStyle.Top;
        pnlTop.Location = new Point(0, 0);
        pnlTop.Name = "pnlTop";
        pnlTop.Size = new Size(1150, 240);
        pnlTop.TabIndex = 1;
        // 
        // lblTitle
        // 
        lblTitle.AutoSize = true;
        lblTitle.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
        lblTitle.ForeColor = Color.FromArgb(106, 27, 154);
        lblTitle.Location = new Point(20, 12);
        lblTitle.Name = "lblTitle";
        lblTitle.Size = new Size(208, 46);
        lblTitle.TabIndex = 0;
        lblTitle.Text = "Inscriptions";
        // 
        // lblStudent
        // 
        lblStudent.AutoSize = true;
        lblStudent.Location = new Point(20, 73);
        lblStudent.Name = "lblStudent";
        lblStudent.Size = new Size(63, 20);
        lblStudent.TabIndex = 1;
        lblStudent.Text = "Student:";
        // 
        // cmbStudent
        // 
        cmbStudent.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbStudent.Location = new Point(110, 70);
        cmbStudent.Name = "cmbStudent";
        cmbStudent.Size = new Size(250, 28);
        cmbStudent.TabIndex = 2;
        // 
        // lblClass
        // 
        lblClass.AutoSize = true;
        lblClass.Location = new Point(400, 73);
        lblClass.Name = "lblClass";
        lblClass.Size = new Size(45, 20);
        lblClass.TabIndex = 3;
        lblClass.Text = "Class:";
        // 
        // cmbClass
        // 
        cmbClass.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbClass.Location = new Point(460, 70);
        cmbClass.Name = "cmbClass";
        cmbClass.Size = new Size(250, 28);
        cmbClass.TabIndex = 4;
        // 
        // lblDate
        // 
        lblDate.AutoSize = true;
        lblDate.Location = new Point(750, 73);
        lblDate.Name = "lblDate";
        lblDate.Size = new Size(44, 20);
        lblDate.TabIndex = 5;
        lblDate.Text = "Date:";
        // 
        // dtpDate
        // 
        dtpDate.Format = DateTimePickerFormat.Short;
        dtpDate.Location = new Point(800, 70);
        dtpDate.Name = "dtpDate";
        dtpDate.Size = new Size(130, 27);
        dtpDate.TabIndex = 6;
        // 
        // btnAdd
        // 
        btnAdd.BackColor = Color.FromArgb(106, 27, 154);
        btnAdd.FlatAppearance.BorderSize = 0;
        btnAdd.FlatStyle = FlatStyle.Flat;
        btnAdd.ForeColor = Color.White;
        btnAdd.Location = new Point(20, 120);
        btnAdd.Name = "btnAdd";
        btnAdd.Size = new Size(100, 28);
        btnAdd.TabIndex = 7;
        btnAdd.Text = "Add";
        btnAdd.UseVisualStyleBackColor = false;
        // 
        // btnUpdate
        // 
        btnUpdate.BackColor = Color.FromArgb(106, 27, 154);
        btnUpdate.FlatAppearance.BorderSize = 0;
        btnUpdate.FlatStyle = FlatStyle.Flat;
        btnUpdate.ForeColor = Color.White;
        btnUpdate.Location = new Point(135, 120);
        btnUpdate.Name = "btnUpdate";
        btnUpdate.Size = new Size(100, 28);
        btnUpdate.TabIndex = 8;
        btnUpdate.Text = "Update";
        btnUpdate.UseVisualStyleBackColor = false;
        // 
        // btnDelete
        // 
        btnDelete.BackColor = Color.FromArgb(106, 27, 154);
        btnDelete.FlatAppearance.BorderSize = 0;
        btnDelete.FlatStyle = FlatStyle.Flat;
        btnDelete.ForeColor = Color.White;
        btnDelete.Location = new Point(250, 120);
        btnDelete.Name = "btnDelete";
        btnDelete.Size = new Size(100, 28);
        btnDelete.TabIndex = 9;
        btnDelete.Text = "Delete";
        btnDelete.UseVisualStyleBackColor = false;
        // 
        // lblFilterStudent
        // 
        lblFilterStudent.AutoSize = true;
        lblFilterStudent.Location = new Point(20, 193);
        lblFilterStudent.Name = "lblFilterStudent";
        lblFilterStudent.Size = new Size(118, 20);
        lblFilterStudent.TabIndex = 10;
        lblFilterStudent.Text = "Filter by student:";
        // 
        // cmbFilterStudent
        // 
        cmbFilterStudent.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbFilterStudent.Location = new Point(170, 190);
        cmbFilterStudent.Name = "cmbFilterStudent";
        cmbFilterStudent.Size = new Size(200, 28);
        cmbFilterStudent.TabIndex = 11;
        // 
        // btnFilterStudent
        // 
        btnFilterStudent.BackColor = Color.FromArgb(106, 27, 154);
        btnFilterStudent.FlatAppearance.BorderSize = 0;
        btnFilterStudent.FlatStyle = FlatStyle.Flat;
        btnFilterStudent.ForeColor = Color.White;
        btnFilterStudent.Location = new Point(385, 189);
        btnFilterStudent.Name = "btnFilterStudent";
        btnFilterStudent.Size = new Size(80, 28);
        btnFilterStudent.TabIndex = 12;
        btnFilterStudent.Text = "Filter";
        btnFilterStudent.UseVisualStyleBackColor = false;
        // 
        // lblFilterClass
        // 
        lblFilterClass.AutoSize = true;
        lblFilterClass.Location = new Point(500, 193);
        lblFilterClass.Name = "lblFilterClass";
        lblFilterClass.Size = new Size(100, 20);
        lblFilterClass.TabIndex = 13;
        lblFilterClass.Text = "Filter by class:";
        // 
        // cmbFilterClass
        // 
        cmbFilterClass.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbFilterClass.Location = new Point(625, 190);
        cmbFilterClass.Name = "cmbFilterClass";
        cmbFilterClass.Size = new Size(200, 28);
        cmbFilterClass.TabIndex = 14;
        // 
        // btnFilterClass
        // 
        btnFilterClass.BackColor = Color.FromArgb(106, 27, 154);
        btnFilterClass.FlatAppearance.BorderSize = 0;
        btnFilterClass.FlatStyle = FlatStyle.Flat;
        btnFilterClass.ForeColor = Color.White;
        btnFilterClass.Location = new Point(840, 189);
        btnFilterClass.Name = "btnFilterClass";
        btnFilterClass.Size = new Size(80, 28);
        btnFilterClass.TabIndex = 15;
        btnFilterClass.Text = "Filter";
        btnFilterClass.UseVisualStyleBackColor = false;
        // 
        // btnShowAll
        // 
        btnShowAll.BackColor = Color.FromArgb(106, 27, 154);
        btnShowAll.FlatAppearance.BorderSize = 0;
        btnShowAll.FlatStyle = FlatStyle.Flat;
        btnShowAll.ForeColor = Color.White;
        btnShowAll.Location = new Point(935, 189);
        btnShowAll.Name = "btnShowAll";
        btnShowAll.Size = new Size(100, 28);
        btnShowAll.TabIndex = 16;
        btnShowAll.Text = "Show all";
        btnShowAll.UseVisualStyleBackColor = false;
        // 
        // dgvInscriptions
        // 
        dgvInscriptions.AllowUserToAddRows = false;
        dgvInscriptions.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvInscriptions.ColumnHeadersHeight = 29;
        dgvInscriptions.Dock = DockStyle.Fill;
        dgvInscriptions.Location = new Point(0, 240);
        dgvInscriptions.MultiSelect = false;
        dgvInscriptions.Name = "dgvInscriptions";
        dgvInscriptions.ReadOnly = true;
        dgvInscriptions.RowHeadersWidth = 51;
        dgvInscriptions.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvInscriptions.Size = new Size(1150, 480);
        dgvInscriptions.TabIndex = 0;
        // 
        // InscriptionsForm
        // 
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1150, 720);
        Controls.Add(dgvInscriptions);
        Controls.Add(pnlTop);
        Name = "InscriptionsForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Inscriptions";
        pnlTop.ResumeLayout(false);
        pnlTop.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)dgvInscriptions).EndInit();
        ResumeLayout(false);
    }

    private Panel pnlTop;
    private Label lblTitle, lblStudent, lblClass, lblDate, lblFilterStudent, lblFilterClass;
    private ComboBox cmbStudent, cmbClass, cmbFilterStudent, cmbFilterClass;
    private DateTimePicker dtpDate;
    private Button btnAdd, btnUpdate, btnDelete, btnFilterStudent, btnFilterClass, btnShowAll;
    private DataGridView dgvInscriptions;
}