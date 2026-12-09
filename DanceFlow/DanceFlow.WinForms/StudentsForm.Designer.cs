namespace DanceFlow.WinForms;

partial class StudentsForm
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        pnlTop = new Panel(); lblTitle = new Label();
        lblName = new Label(); txtName = new TextBox();
        lblPhone = new Label(); txtPhone = new TextBox();
        lblAge = new Label(); nudAge = new NumericUpDown();
        lblEmail = new Label(); txtEmail = new TextBox();
        btnAdd = new Button(); btnUpdate = new Button(); btnDelete = new Button(); btnClear = new Button();
        lblSearch = new Label(); txtSearch = new TextBox();
        btnSearch = new Button(); btnShowAll = new Button();
        dgvStudents = new DataGridView();

        ((System.ComponentModel.ISupportInitialize)nudAge).BeginInit();
        ((System.ComponentModel.ISupportInitialize)dgvStudents).BeginInit();
        pnlTop.SuspendLayout();
        SuspendLayout();

        // pnlTop
        pnlTop.Dock = DockStyle.Top; pnlTop.Height = 250; pnlTop.Name = "pnlTop";
        pnlTop.Controls.Add(lblTitle);
        pnlTop.Controls.Add(lblName); pnlTop.Controls.Add(txtName);
        pnlTop.Controls.Add(lblPhone); pnlTop.Controls.Add(txtPhone);
        pnlTop.Controls.Add(lblAge); pnlTop.Controls.Add(nudAge);
        pnlTop.Controls.Add(lblEmail); pnlTop.Controls.Add(txtEmail);
        pnlTop.Controls.Add(btnAdd); pnlTop.Controls.Add(btnUpdate);
        pnlTop.Controls.Add(btnDelete); pnlTop.Controls.Add(btnClear);
        pnlTop.Controls.Add(lblSearch); pnlTop.Controls.Add(txtSearch);
        pnlTop.Controls.Add(btnSearch); pnlTop.Controls.Add(btnShowAll);

        // lblTitle
        lblTitle.Text = "Students"; lblTitle.AutoSize = true; lblTitle.Name = "lblTitle";
        lblTitle.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
        lblTitle.ForeColor = Color.FromArgb(106, 27, 154);
        lblTitle.Location = new Point(20, 12);

        // Fila 1
        lblName.Text = "Name:"; lblName.AutoSize = true; lblName.Name = "lblName"; lblName.Location = new Point(20, 68);
        txtName.Name = "txtName"; txtName.Location = new Point(100, 65); txtName.Width = 200;
        lblPhone.Text = "Phone:"; lblPhone.AutoSize = true; lblPhone.Name = "lblPhone"; lblPhone.Location = new Point(340, 68);
        txtPhone.Name = "txtPhone"; txtPhone.Location = new Point(410, 65); txtPhone.Width = 320;

        // Fila 2
        lblAge.Text = "Age:"; lblAge.AutoSize = true; lblAge.Name = "lblAge"; lblAge.Location = new Point(20, 108);
        nudAge.Name = "nudAge"; nudAge.Location = new Point(100, 105); nudAge.Width = 60;
        nudAge.Minimum = 3; nudAge.Maximum = 100; nudAge.Value = 18;
        lblEmail.Text = "Email:"; lblEmail.AutoSize = true; lblEmail.Name = "lblEmail"; lblEmail.Location = new Point(340, 108);
        txtEmail.Name = "txtEmail"; txtEmail.Location = new Point(410, 105); txtEmail.Width = 320;

        // Fila 3: botones
        btnAdd.Name = "btnAdd"; btnAdd.Text = "Add"; btnAdd.Location = new Point(20, 150); btnAdd.Size = new Size(100, 28);
        btnAdd.BackColor = Color.FromArgb(106, 27, 154); btnAdd.ForeColor = Color.White; btnAdd.FlatStyle = FlatStyle.Flat; btnAdd.FlatAppearance.BorderSize = 0;
        btnUpdate.Name = "btnUpdate"; btnUpdate.Text = "Update"; btnUpdate.Location = new Point(135, 150); btnUpdate.Size = new Size(100, 28);
        btnUpdate.BackColor = Color.FromArgb(106, 27, 154); btnUpdate.ForeColor = Color.White; btnUpdate.FlatStyle = FlatStyle.Flat; btnUpdate.FlatAppearance.BorderSize = 0;
        btnDelete.Name = "btnDelete"; btnDelete.Text = "Delete"; btnDelete.Location = new Point(250, 150); btnDelete.Size = new Size(100, 28);
        btnDelete.BackColor = Color.FromArgb(106, 27, 154); btnDelete.ForeColor = Color.White; btnDelete.FlatStyle = FlatStyle.Flat; btnDelete.FlatAppearance.BorderSize = 0;
        btnClear.Name = "btnClear"; btnClear.Text = "Clear"; btnClear.Location = new Point(365, 150); btnClear.Size = new Size(100, 28);
        btnClear.BackColor = Color.FromArgb(106, 27, 154); btnClear.ForeColor = Color.White; btnClear.FlatStyle = FlatStyle.Flat; btnClear.FlatAppearance.BorderSize = 0;

        // Fila 4: búsqueda
        lblSearch.Text = "Search by name:"; lblSearch.AutoSize = true; lblSearch.Name = "lblSearch"; lblSearch.Location = new Point(20, 208);
        txtSearch.Name = "txtSearch"; txtSearch.Location = new Point(170, 205); txtSearch.Width = 200;
        btnSearch.Name = "btnSearch"; btnSearch.Text = "Search"; btnSearch.Location = new Point(390, 204); btnSearch.Size = new Size(100, 28);
        btnSearch.BackColor = Color.FromArgb(106, 27, 154); btnSearch.ForeColor = Color.White; btnSearch.FlatStyle = FlatStyle.Flat; btnSearch.FlatAppearance.BorderSize = 0;
        btnShowAll.Name = "btnShowAll"; btnShowAll.Text = "Show all"; btnShowAll.Location = new Point(505, 204); btnShowAll.Size = new Size(100, 28);
        btnShowAll.BackColor = Color.FromArgb(106, 27, 154); btnShowAll.ForeColor = Color.White; btnShowAll.FlatStyle = FlatStyle.Flat; btnShowAll.FlatAppearance.BorderSize = 0;

        // dgvStudents
        dgvStudents.Name = "dgvStudents"; dgvStudents.Dock = DockStyle.Fill;
        dgvStudents.ReadOnly = true; dgvStudents.AllowUserToAddRows = false; dgvStudents.MultiSelect = false;
        dgvStudents.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvStudents.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

        // Form
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1100, 700);
        Controls.Add(dgvStudents);
        Controls.Add(pnlTop);
        Name = "StudentsForm"; Text = "Students";
        StartPosition = FormStartPosition.CenterParent;

        ((System.ComponentModel.ISupportInitialize)nudAge).EndInit();
        ((System.ComponentModel.ISupportInitialize)dgvStudents).EndInit();
        pnlTop.ResumeLayout(false); pnlTop.PerformLayout();
        ResumeLayout(false);
    }

    private Panel pnlTop;
    private Label lblTitle, lblName, lblPhone, lblAge, lblEmail, lblSearch;
    private TextBox txtName, txtPhone, txtEmail, txtSearch;
    private NumericUpDown nudAge;
    private Button btnAdd, btnUpdate, btnDelete, btnClear, btnSearch, btnShowAll;
    private DataGridView dgvStudents;
}