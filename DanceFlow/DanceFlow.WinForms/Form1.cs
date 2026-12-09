namespace DanceFlow.WinForms;

public partial class Form1 : Form
{
    private readonly ApiClient _api = new();

    public Form1()
    {
        InitializeComponent();

        string imagePath = System.IO.Path.Combine(
            AppContext.BaseDirectory,
            "dancestudio_banner_crop.jpg"
        );

        if (System.IO.File.Exists(imagePath))
        {
            pnlHeader.BackgroundImage = Image.FromFile(imagePath);
            pnlHeader.BackgroundImageLayout = ImageLayout.Zoom;

            lblTitle.BackColor = Color.Transparent;
            lblSystem.BackColor = Color.Transparent;
        }
        else
        {
            MessageBox.Show("No se encontró la imagen: " + imagePath);
        }

        btnStudents.Click += (_, _) => new StudentsForm(_api).ShowDialog();
        btnClasses.Click += (_, _) => new ClassesForm(_api).ShowDialog();
        btnInscriptions.Click += (_, _) => new InscriptionsForm(_api).ShowDialog();
        btnExit.Click += (_, _) => Close();
    }

    private void btnStudents_Click(object sender, EventArgs e)
    {

    }

    private void lblSystem_Click(object sender, EventArgs e)
    {

    }
}