using DanceFlow.Entities;

namespace DanceFlow.WinForms;

public partial class InscriptionsForm : Form
{
    private ApiClient _api = null!;

    // Lo usa el diseñador de Visual Studio
    public InscriptionsForm()
    {
        InitializeComponent();
    }

    // Lo usa el programa
    public InscriptionsForm(ApiClient api) : this()
    {
        _api = api;
        Theme.Apply(this);

        btnAdd.Click += async (_, _) => await RunAsync(AddAsync);
        btnUpdate.Click += async (_, _) => await RunAsync(UpdateAsync);
        btnDelete.Click += async (_, _) => await RunAsync(DeleteAsync);
        btnFilterStudent.Click += async (_, _) => await RunAsync(FilterByStudentAsync);
        btnFilterClass.Click += async (_, _) => await RunAsync(FilterByClassAsync);
        btnShowAll.Click += async (_, _) => await RunAsync(LoadAsync);

        Load += async (_, _) => await RunAsync(InitAsync);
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

    // Carga los desplegables y la lista
    private async Task InitAsync()
    {
        var students = await _api.GetStudentsAsync();
        var classes = (await _api.GetClassesAsync()).Select(c => c.DanceClass).ToList();

        Fill(cmbStudent, students.Select(s => new Option(s.Id, $"{s.Id} - {s.Name}")));
        Fill(cmbFilterStudent, students.Select(s => new Option(s.Id, $"{s.Id} - {s.Name}")));
        Fill(cmbClass, classes.Select(c => new Option(c.Id, $"{c.Id} - {c.Name}")));
        Fill(cmbFilterClass, classes.Select(c => new Option(c.Id, $"{c.Id} - {c.Name}")));

        await LoadAsync();
    }

    private record Option(int Id, string Text)
    {
        public override string ToString() => Text;
    }

    private static void Fill(ComboBox box, IEnumerable<Option> options)
    {
        box.Items.Clear();
        box.Items.AddRange(options.ToArray());
        if (box.Items.Count > 0) box.SelectedIndex = 0;
    }

    private void ShowInscriptions(List<Inscription> list)
    {
        dgvInscriptions.DataSource = list
            .Select(i => new
            {
                i.Id,
                Student = i.Student?.Name,
                StudentId = i.StudentId,
                DanceClass = i.DanceClass?.Name,
                ClassId = i.DanceClassId,
                Date = i.InscriptionDate.ToString("dd/MM/yyyy")
            })
            .ToList();
    }

    private async Task LoadAsync() => ShowInscriptions(await _api.GetInscriptionsAsync());

    private async Task FilterByStudentAsync()
    {
        if (cmbFilterStudent.SelectedItem is not Option o) return;
        ShowInscriptions(await _api.GetInscriptionsByStudentAsync(o.Id));
    }

    private async Task FilterByClassAsync()
    {
        if (cmbFilterClass.SelectedItem is not Option o) return;
        ShowInscriptions(await _api.GetInscriptionsByClassAsync(o.Id));
    }

    private Inscription ReadFields(int id = 0)
    {
        if (cmbStudent.SelectedItem is not Option s || cmbClass.SelectedItem is not Option c)
            throw new ApiException("Select a student and a class first.");

        return new Inscription
        {
            Id = id,
            StudentId = s.Id,
            DanceClassId = c.Id,
            InscriptionDate = dtpDate.Value.Date
        };
    }

    private int? SelectedId() =>
        dgvInscriptions.CurrentRow?.Cells["Id"].Value is int id ? id : null;

    private async Task AddAsync()
    {
        await _api.AddInscriptionAsync(ReadFields());
        MessageBox.Show("Inscription added successfully!");
        await InitAsync();
    }

    private async Task UpdateAsync()
    {
        int? id = SelectedId();
        if (id == null)
        {
            MessageBox.Show("Select an inscription from the list first.");
            return;
        }

        await _api.UpdateInscriptionAsync(ReadFields(id.Value));
        MessageBox.Show("Inscription modified successfully!");
        await InitAsync();
    }

    private async Task DeleteAsync()
    {
        int? id = SelectedId();
        if (id == null)
        {
            MessageBox.Show("Select an inscription from the list first.");
            return;
        }

        var answer = MessageBox.Show("Are you sure you want to delete this inscription?", "Confirm",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (answer != DialogResult.Yes) return;

        await _api.DeleteInscriptionAsync(id.Value);
        MessageBox.Show("Inscription deleted successfully.");
        await InitAsync();
    }
}