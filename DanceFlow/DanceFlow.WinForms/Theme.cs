// Mariana Alejandra López Rodríguez 2026-0911

namespace DanceFlow.WinForms;

public static class Theme
{
    public static readonly Color Primary = Color.FromArgb(106, 27, 154);
    public static readonly Color Background = Color.FromArgb(248, 245, 250);

    // Aplica el mismo estilo a todos los controles de un formulario
    public static void Apply(Form form)
    {
        form.BackColor = Background;
        form.Font = new Font("Segoe UI", 10);
        Style(form);
    }

    private static void Style(Control parent)
    {
        foreach (Control control in parent.Controls)
        {
            if (control is Button button)
            {
                button.BackColor = Primary;
                button.ForeColor = Color.White;
                button.FlatStyle = FlatStyle.Flat;
                button.FlatAppearance.BorderSize = 0;
                button.FlatAppearance.MouseOverBackColor = ControlPaint.Light(Primary, 0.2f);
                button.Cursor = Cursors.Hand;
                button.Height = 28;
            }
            else if (control is DataGridView grid)
            {
                grid.BackgroundColor = Color.White;
                grid.BorderStyle = BorderStyle.None;
                grid.EnableHeadersVisualStyles = false;
                grid.ColumnHeadersDefaultCellStyle.BackColor = Primary;
                grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
                grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
                grid.ColumnHeadersHeight = 36;
                grid.RowTemplate.Height = 30;
                grid.RowHeadersVisible = false;
                grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(225, 200, 240);
                grid.DefaultCellStyle.SelectionForeColor = Color.Black;
                grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(250, 245, 252);
            }

            Style(control);
        }
    }
}