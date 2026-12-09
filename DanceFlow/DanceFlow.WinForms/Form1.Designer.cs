namespace DanceFlow.WinForms;

partial class Form1
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        pnlHeader = new Panel();
        lblSystem = new Label();
        lblTitle = new Label();
        flpMenu = new FlowLayoutPanel();
        btnStudents = new Button();
        btnClasses = new Button();
        btnInscriptions = new Button();
        btnExit = new Button();
        pnlHeader.SuspendLayout();
        flpMenu.SuspendLayout();
        SuspendLayout();
        // 
        // pnlHeader
        // 
        pnlHeader.BackColor = Color.FromArgb(106, 27, 154);
        pnlHeader.Controls.Add(lblSystem);
        pnlHeader.Controls.Add(lblTitle);
        pnlHeader.Dock = DockStyle.Top;
        pnlHeader.Location = new Point(0, 0);
        pnlHeader.Name = "pnlHeader";
        pnlHeader.Size = new Size(449, 180);
        pnlHeader.TabIndex = 1;
        // 
        // lblSystem
        // 
        lblSystem.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
        lblSystem.ForeColor = Color.White;
        lblSystem.Location = new Point(102, 95);
        lblSystem.Name = "lblSystem";
        lblSystem.Size = new Size(449, 55);
        lblSystem.TabIndex = 1;
        lblSystem.Text = "System";
        lblSystem.TextAlign = ContentAlignment.TopCenter;
        lblSystem.Click += lblSystem_Click;
        // 
        // lblTitle
        // 
        lblTitle.Dock = DockStyle.Top;
        lblTitle.Font = new Font("Segoe UI", 34F, FontStyle.Bold);
        lblTitle.ForeColor = Color.White;
        lblTitle.Location = new Point(0, 0);
        lblTitle.Name = "lblTitle";
        lblTitle.Size = new Size(449, 107);
        lblTitle.TabIndex = 2;
        lblTitle.Text = "DanceFlow";
        lblTitle.TextAlign = ContentAlignment.BottomCenter;
        // 
        // flpMenu
        // 
        flpMenu.Controls.Add(btnStudents);
        flpMenu.Controls.Add(btnClasses);
        flpMenu.Controls.Add(btnInscriptions);
        flpMenu.Controls.Add(btnExit);
        flpMenu.Dock = DockStyle.Fill;
        flpMenu.FlowDirection = FlowDirection.TopDown;
        flpMenu.Location = new Point(0, 180);
        flpMenu.Name = "flpMenu";
        flpMenu.Padding = new Padding(50, 35, 50, 20);
        flpMenu.Size = new Size(449, 374);
        flpMenu.TabIndex = 0;
        flpMenu.WrapContents = false;
        // 
        // btnStudents
        // 
        btnStudents.BackColor = Color.FromArgb(106, 27, 154);
        btnStudents.Cursor = Cursors.Hand;
        btnStudents.FlatAppearance.BorderSize = 0;
        btnStudents.FlatStyle = FlatStyle.Flat;
        btnStudents.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        btnStudents.ForeColor = Color.White;
        btnStudents.Location = new Point(50, 35);
        btnStudents.Margin = new Padding(0, 0, 0, 20);
        btnStudents.Name = "btnStudents";
        btnStudents.Size = new Size(340, 60);
        btnStudents.TabIndex = 0;
        btnStudents.Text = "Students";
        btnStudents.UseVisualStyleBackColor = false;
        btnStudents.Click += btnStudents_Click;
        // 
        // btnClasses
        // 
        btnClasses.BackColor = Color.FromArgb(106, 27, 154);
        btnClasses.Cursor = Cursors.Hand;
        btnClasses.FlatAppearance.BorderSize = 0;
        btnClasses.FlatStyle = FlatStyle.Flat;
        btnClasses.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        btnClasses.ForeColor = Color.White;
        btnClasses.Location = new Point(50, 115);
        btnClasses.Margin = new Padding(0, 0, 0, 20);
        btnClasses.Name = "btnClasses";
        btnClasses.Size = new Size(340, 60);
        btnClasses.TabIndex = 1;
        btnClasses.Text = "Dance Classes";
        btnClasses.UseVisualStyleBackColor = false;
        // 
        // btnInscriptions
        // 
        btnInscriptions.BackColor = Color.FromArgb(106, 27, 154);
        btnInscriptions.Cursor = Cursors.Hand;
        btnInscriptions.FlatAppearance.BorderSize = 0;
        btnInscriptions.FlatStyle = FlatStyle.Flat;
        btnInscriptions.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        btnInscriptions.ForeColor = Color.White;
        btnInscriptions.Location = new Point(50, 195);
        btnInscriptions.Margin = new Padding(0, 0, 0, 20);
        btnInscriptions.Name = "btnInscriptions";
        btnInscriptions.Size = new Size(340, 60);
        btnInscriptions.TabIndex = 2;
        btnInscriptions.Text = "Inscriptions";
        btnInscriptions.UseVisualStyleBackColor = false;
        // 
        // btnExit
        // 
        btnExit.BackColor = Color.FromArgb(120, 120, 120);
        btnExit.Cursor = Cursors.Hand;
        btnExit.FlatAppearance.BorderSize = 0;
        btnExit.FlatStyle = FlatStyle.Flat;
        btnExit.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        btnExit.ForeColor = Color.White;
        btnExit.Location = new Point(50, 275);
        btnExit.Margin = new Padding(0, 0, 0, 20);
        btnExit.Name = "btnExit";
        btnExit.Size = new Size(340, 60);
        btnExit.TabIndex = 3;
        btnExit.Text = "Exit";
        btnExit.UseVisualStyleBackColor = false;
        // 
        // Form1
        // 
        AutoScaleDimensions = new SizeF(9F, 23F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(248, 245, 250);
        ClientSize = new Size(449, 554);
        Controls.Add(flpMenu);
        Controls.Add(pnlHeader);
        Font = new Font("Segoe UI", 10F);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        Name = "Form1";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "DanceFlow System";
        pnlHeader.ResumeLayout(false);
        flpMenu.ResumeLayout(false);
        ResumeLayout(false);
    }

    private Panel pnlHeader;
    private Label lblTitle, lblSystem;
    private FlowLayoutPanel flpMenu;
    private Button btnStudents, btnClasses, btnInscriptions, btnExit;
}