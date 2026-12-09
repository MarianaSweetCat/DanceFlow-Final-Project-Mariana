namespace DanceFlow.WinForms;

partial class ClassesForm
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
        lblSchedule = new Label(); txtSchedule = new TextBox();
        lblInstructor = new Label(); txtInstructor = new TextBox();
        lblCapacity = new Label(); nudCapacity = new NumericUpDown();
        btnAdd = new Button(); btnUpdate = new Button(); btnDelete = new Button(); btnClear = new Button();
        lblSearch = new Label(); txtSearch = new TextBox(); cmbSearchBy = new ComboBox();
        btnSearch = new Button(); btnShowAll = new Button();
        dgvClasses = new DataGridView();

        ((System.ComponentModel.ISupportInitialize)nudCapacity).BeginInit();
        ((System.ComponentModel.ISupportInitialize)dgvClasses).BeginInit();
        pnlTop.SuspendLayout();
        SuspendLayout();

        // pnlTop
        pnlTop.Dock = DockStyle.Top; pnlTop.Height = 250; pnlTop.Name = "pnlTop";
        pnlTop.Controls.Add(lblTitle);
        pnlTop.Controls.Add(lblName); pnlTop.Controls.Add(txtName);
        pnlTop.Controls.Add(lblSchedule); pnlTop.Controls.Add(txtSchedule);
        pnlTop.Controls.Add(lblInstructor); pnlTop.Controls.Add(txtInstructor);
        pnlTop.Controls.Add(lblCapacity); pnlTop.Controls.Add(nudCapacity);
        pnlTop.Controls.Add(btnAdd); pnlTop.Controls.Add(btnUpdate);
        pnlTop.Controls.Add(btnDelete); pnlTop.Controls.Add(btnClear);
        pnlTop.Controls.Add(lblSearch); pnlTop.Controls.Add(txtSearch); pnlTop.Controls.Add(cmbSearchBy);
        pnlTop.Controls.Add(btnSearch); pnlTop.Controls.Add(btnShowAll);

        // lblTitle
        lblTitle.Text = "Dance Classes"; lblTitle.AutoSize = true; lblTitle.Name = "lblTitle";
        lblTitle.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
        lblTitle.ForeColor = Color.FromArgb(106, 27, 154);
        lblTitle.Location = new Point(20, 12);

        // Fila 1
        lblName.Text = "Name:"; lblName.AutoSize = true; lblName.Name = "lblName"; lblName.Location = new Point(20, 68);
        txtName.Name = "txtName"; txtName.Location = new Point(110, 65); txtName.Width = 200;
        lblSchedule.Text = "Schedule:"; lblSchedule.AutoSize = true; lblSchedule.Name = "lblSchedule"; lblSchedule.Location = new Point(360, 68);
        txtSchedule.Name = "txtSchedule"; txtSchedule.Location = new Point(450, 65); txtSchedule.Width = 200;

        // Fila 2
        lblInstructor.Text = "Instructor:"; lblInstructor.AutoSize = true; lblInstructor.Name = "lblInstructor"; lblInstructor.Location = new Point(20, 108);
        txtInstructor.Name = "txtInstructor"; txtInstructor.Location = new Point(110, 105); txtInstructor.Width = 200;
        lblCapacity.Text = "Capacity:"; lblCapacity.AutoSize = true; lblCapacity.Name = "lblCapacity"; lblCapacity.Location = new Point(360, 108);
        nudCapacity.Name = "nudCapacity"; nudCapacity.Location = new Point(450, 105); nudCapacity.Width = 80;
        nudCapacity.Minimum = 1; nudCapacity.Maximum = 1000; nudCapacity.Value = 10;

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
        lblSearch.Text = "Search:"; lblSearch.AutoSize = true; lblSearch.Name = "lblSearch"; lblSearch.Location = new Point(20, 208);
        txtSearch.Name = "txtSearch"; txtSearch.Location = new Point(100, 205); txtSearch.Width = 200;
        cmbSearchBy.Name = "cmbSearchBy"; cmbSearchBy.Location = new Point(320, 205); cmbSearchBy.Width = 100;
        cmbSearchBy.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbSearchBy.Items.AddRange(new object[] { "Name", "Instructor" });
        cmbSearchBy.SelectedIndex = 0;
        btnSearch.Name = "btnSearch"; btnSearch.Text = "Search"; btnSearch.Location = new Point(440, 204); btnSearch.Size = new Size(100, 28);
        btnSearch.BackColor = Color.FromArgb(106, 27, 154); btnSearch.ForeColor = Color.White; btnSearch.FlatStyle = FlatStyle.Flat; btnSearch.FlatAppearance.BorderSize = 0;
        btnShowAll.Name = "btnShowAll"; btnShowAll.Text = "Show all"; btnShowAll.Location = new Point(555, 204); btnShowAll.Size = new Size(100, 28);
        btnShowAll.BackColor = Color.FromArgb(106, 27, 154); btnShowAll.ForeColor = Color.White; btnShowAll.FlatStyle = FlatStyle.Flat; btnShowAll.FlatAppearance.BorderSize = 0;

        // dgvClasses
        dgvClasses.Name = "dgvClasses"; dgvClasses.Dock = DockStyle.Fill;
        dgvClasses.ReadOnly = true; dgvClasses.AllowUserToAddRows = false; dgvClasses.MultiSelect = false;
        dgvClasses.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvClasses.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

        // Form
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1100, 700);
        Controls.Add(dgvClasses);
        Controls.Add(pnlTop);
        Name = "ClassesForm"; Text = "Dance Classes";
        StartPosition = FormStartPosition.CenterParent;

        ((System.ComponentModel.ISupportInitialize)nudCapacity).EndInit();
        ((System.ComponentModel.ISupportInitialize)dgvClasses).EndInit();
        pnlTop.ResumeLayout(false); pnlTop.PerformLayout();
        ResumeLayout(false);
    }

    private Panel pnlTop;
    private Label lblTitle, lblName, lblSchedule, lblInstructor, lblCapacity, lblSearch;
    private TextBox txtName, txtSchedule, txtInstructor, txtSearch;
    private NumericUpDown nudCapacity;
    private ComboBox cmbSearchBy;
    private Button btnAdd, btnUpdate, btnDelete, btnClear, btnSearch, btnShowAll;
    private DataGridView dgvClasses;
}