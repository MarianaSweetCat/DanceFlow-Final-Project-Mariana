using DanceFlow.Entities;

namespace DanceFlow.WinForms;

public partial class ClassesForm : Form
{
    private ApiClient _api = null!;
    private List<DanceClassItem> _items = new();

    // Lo usa el diseñador de Visual Studio
    public ClassesForm()
    {
        InitializeComponent();
    }

    // Lo usa el programa
    public ClassesForm(ApiClient api) : this()
    {
        _api = api;
        Theme.Apply(this);

        btnAdd.Click += async (_, _) => await RunAsync(AddAsync);
        btnUpdate.Click += async (_, _) => await RunAsync(UpdateAsync);
        btnDelete.Click += async (_, _) => await RunAsync(DeleteAsync);
        btnClear.Click += (_, _) => ClearFields();
        btnSearch.Click += async (_, _) => await RunAsync(SearchAsync);
        btnShowAll.Click += async (_, _) => await RunAsync(LoadAsync);
        dgvClasses.SelectionChanged += (_, _) => FillFieldsFromSelection();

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

    private void ShowItems(List<DanceClassItem> items)
    {
        _items = items;
        dgvClasses.DataSource = items
            .Select(i => new
            {
                i.DanceClass.Id,
                i.DanceClass.Name,
                i.DanceClass.Instructor,
                i.DanceClass.Schedule,
                i.DanceClass.Capacity,
                Registered = i.RegisteredStudents
            })
            .ToList();
    }

    private async Task LoadAsync() => ShowItems(await _api.GetClassesAsync());

    private async Task SearchAsync()
    {
        if (string.IsNullOrWhiteSpace(txtSearch.Text))
        {
            await LoadAsync();
            return;
        }

        var found = await _api.FindClassAsync(txtSearch.Text, cmbSearchBy.SelectedIndex == 1);
        var all = await _api.GetClassesAsync();
        var ids = found.Select(c => c.Id).ToHashSet();
        ShowItems(all.Where(i => ids.Contains(i.DanceClass.Id)).ToList());
    }

    private DanceClass ReadFields(int id = 0) => new()
    {
        Id = id,
        Name = txtName.Text,
        Instructor = txtInstructor.Text,
        Schedule = txtSchedule.Text,
        Capacity = (int)nudCapacity.Value
    };

    private async Task AddAsync()
    {
        await _api.AddClassAsync(ReadFields());
        MessageBox.Show("Dance class added successfully!");
        ClearFields();
        await LoadAsync();
    }

    private async Task UpdateAsync()
    {
        int? id = SelectedId();
        if (id == null)
        {
            MessageBox.Show("Select a class from the list first.");
            return;
        }

        await _api.UpdateClassAsync(ReadFields(id.Value));
        MessageBox.Show("Dance class modified successfully!");
        await LoadAsync();
    }

    private async Task DeleteAsync()
    {
        int? id = SelectedId();
        if (id == null)
        {
            MessageBox.Show("Select a class from the list first.");
            return;
        }

        var answer = MessageBox.Show("Are you sure you want to delete this class?", "Confirm",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (answer != DialogResult.Yes) return;

        await _api.DeleteClassAsync(id.Value);
        MessageBox.Show("Dance class deleted successfully.");
        ClearFields();
        await LoadAsync();
    }

    private int? SelectedId() =>
        dgvClasses.CurrentRow?.Cells["Id"].Value is int id ? id : null;

    private void FillFieldsFromSelection()
    {
        int? id = SelectedId();
        var item = _items.FirstOrDefault(i => i.DanceClass.Id == id);
        if (item == null) return;

        txtName.Text = item.DanceClass.Name;
        txtInstructor.Text = item.DanceClass.Instructor;
        txtSchedule.Text = item.DanceClass.Schedule;
        nudCapacity.Value = Math.Clamp(item.DanceClass.Capacity, 1, 1000);
    }

    private void ClearFields()
    {
        txtName.Clear();
        txtInstructor.Clear();
        txtSchedule.Clear();
        nudCapacity.Value = 10;
        dgvClasses.ClearSelection();
    }
}