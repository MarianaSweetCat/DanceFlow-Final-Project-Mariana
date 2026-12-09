using DanceFlow.Entities;

namespace DanceFlow.WinForms;

public partial class StudentsForm : Form
{
    private ApiClient _api = null!;
    private List<Student> _students = new();

    // Lo usa el diseñador de Visual Studio
    public StudentsForm()
    {
        InitializeComponent();
    }

    // Lo usa el programa
    public StudentsForm(ApiClient api) : this()
    {
        _api = api;
        Theme.Apply(this);

        btnAdd.Click += async (_, _) => await RunAsync(AddAsync);
        btnUpdate.Click += async (_, _) => await RunAsync(UpdateAsync);
        btnDelete.Click += async (_, _) => await RunAsync(DeleteAsync);
        btnClear.Click += (_, _) => ClearFields();
        btnSearch.Click += async (_, _) => await RunAsync(SearchAsync);
        btnShowAll.Click += async (_, _) => await RunAsync(LoadAsync);
        dgvStudents.SelectionChanged += (_, _) => FillFieldsFromSelection();

        Load += async (_, _) => await RunAsync(LoadAsync);
    }

    private async Task RunAsync(Func<Task> action)
    {
        try
        {
            await action();
        }
        catch (ApiException ex)
        {
            MessageBox.Show(ex.Message, "DanceFlow", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (HttpRequestException)
        {
            MessageBox.Show("Cannot reach the API. Is DanceFlow.Api running?", "DanceFlow",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void ShowStudents(List<Student> students)
    {
        _students = students;
        dgvStudents.DataSource = students
            .Select(s => new { s.Id, s.Name, s.Age, s.Phone, s.Email })
            .ToList();
    }

    private async Task LoadAsync() => ShowStudents(await _api.GetStudentsAsync());

    private async Task SearchAsync()
    {
        if (string.IsNullOrWhiteSpace(txtSearch.Text))
        {
            await LoadAsync();
            return;
        }

        ShowStudents(await _api.FindStudentAsync(txtSearch.Text));
    }

    private Student ReadFields(int id = 0) => new()
    {
        Id = id,
        Name = txtName.Text,
        Age = (int)nudAge.Value,
        Phone = txtPhone.Text,
        Email = txtEmail.Text
    };

    private async Task AddAsync()
    {
        await _api.AddStudentAsync(ReadFields());
        MessageBox.Show("Student added successfully!");
        ClearFields();
        await LoadAsync();
    }

    private async Task UpdateAsync()
    {
        int? id = SelectedId();
        if (id == null)
        {
            MessageBox.Show("Select a student from the list first.");
            return;
        }

        await _api.UpdateStudentAsync(ReadFields(id.Value));
        MessageBox.Show("Student modified successfully!");
        await LoadAsync();
    }

    private async Task DeleteAsync()
    {
        int? id = SelectedId();
        if (id == null)
        {
            MessageBox.Show("Select a student from the list first.");
            return;
        }

        var answer = MessageBox.Show("Are you sure you want to delete this student?", "Confirm",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (answer != DialogResult.Yes) return;

        await _api.DeleteStudentAsync(id.Value);
        MessageBox.Show("Student deleted successfully.");
        ClearFields();
        await LoadAsync();
    }

    private int? SelectedId() =>
        dgvStudents.CurrentRow?.Cells["Id"].Value is int id ? id : null;

    private void FillFieldsFromSelection()
    {
        int? id = SelectedId();
        var student = _students.FirstOrDefault(s => s.Id == id);
        if (student == null) return;

        txtName.Text = student.Name;
        nudAge.Value = student.Age is >= 3 and <= 100 ? student.Age : 18;
        txtPhone.Text = student.Phone;
        txtEmail.Text = student.Email;
    }

    private void ClearFields()
    {
        txtName.Clear();
        txtPhone.Clear();
        txtEmail.Clear();
        nudAge.Value = 18;
        dgvStudents.ClearSelection();
    }
}