using System.Drawing;
using System.Windows.Forms;

namespace ListaZadan;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new ListaZadanForm());
    }
}

internal sealed class ListaZadanForm : Form
{
    private readonly TextBox noweZadanie = new();
    private readonly CheckedListBox zadania = new();

    public ListaZadanForm()
    {
        Text = "Lista zadań";
        Width = 520;
        Height = 500;
        StartPosition = FormStartPosition.CenterScreen;

        var panelDodawania = new TableLayoutPanel { Dock = DockStyle.Top, Height = 48, ColumnCount = 2, Padding = new Padding(8) };
        panelDodawania.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        panelDodawania.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 100));
        noweZadanie.Dock = DockStyle.Fill;
        noweZadanie.Font = new Font("Segoe UI", 11);
        noweZadanie.PlaceholderText = "Wpisz nowe zadanie";
        var dodaj = new Button { Text = "Dodaj", Dock = DockStyle.Fill };
        dodaj.Click += (_, _) => DodajZadanie();
        noweZadanie.KeyDown += (_, e) =>
        {
            if (e.KeyCode == Keys.Enter)
            {
                DodajZadanie();
                e.SuppressKeyPress = true;
            }
        };
        panelDodawania.Controls.Add(noweZadanie, 0, 0);
        panelDodawania.Controls.Add(dodaj, 1, 0);

        zadania.Dock = DockStyle.Fill;
        zadania.Font = new Font("Segoe UI", 11);
        zadania.CheckOnClick = true;

        var panelDolny = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 48, Padding = new Padding(8) };
        var usun = new Button { Text = "Usuń zaznaczone", AutoSize = true };
        usun.Click += (_, _) => UsunZaznaczone();
        panelDolny.Controls.Add(usun);

        Controls.Add(zadania);
        Controls.Add(panelDodawania);
        Controls.Add(panelDolny);
    }

    private void DodajZadanie()
    {
        string tekst = noweZadanie.Text.Trim();
        if (tekst.Length == 0)
        {
            MessageBox.Show("Wpisz treść zadania.", "Brak zadania", MessageBoxButtons.OK, MessageBoxIcon.Information);
            noweZadanie.Focus();
            return;
        }

        zadania.Items.Add(tekst);
        noweZadanie.Clear();
        noweZadanie.Focus();
    }

    private void UsunZaznaczone()
    {
        for (int i = zadania.Items.Count - 1; i >= 0; i--)
        {
            if (zadania.GetItemChecked(i))
                zadania.Items.RemoveAt(i);
        }
    }
}
