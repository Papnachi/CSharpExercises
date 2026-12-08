using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace Notatnik;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new NotatnikForm());
    }
}

internal sealed class NotatnikForm : Form
{
    private readonly TextBox tresc = new();

    public NotatnikForm()
    {
        Text = "Notatnik";
        Width = 800;
        Height = 600;
        StartPosition = FormStartPosition.CenterScreen;

        tresc.Dock = DockStyle.Fill;
        tresc.Multiline = true;
        tresc.AcceptsReturn = true;
        tresc.AcceptsTab = true;
        tresc.ScrollBars = ScrollBars.Both;
        tresc.WordWrap = false;
        tresc.Font = new Font("Consolas", 12);

        var pasek = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 48, Padding = new Padding(6) };
        DodajPrzycisk(pasek, "Zapisz", Zapisz);
        DodajPrzycisk(pasek, "Wczytaj", Wczytaj);
        DodajPrzycisk(pasek, "Wyczyść", (_, _) => tresc.Clear());
        Controls.Add(tresc);
        Controls.Add(pasek);
    }

    private static void DodajPrzycisk(FlowLayoutPanel pasek, string tekst, EventHandler klik)
    {
        var przycisk = new Button { Text = tekst, AutoSize = true, Height = 30 };
        przycisk.Click += klik;
        pasek.Controls.Add(przycisk);
    }

    private void Zapisz(object? sender, EventArgs e)
    {
        using var okno = new SaveFileDialog { Filter = "Pliki tekstowe (*.txt)|*.txt|Wszystkie pliki (*.*)|*.*", DefaultExt = "txt" };
        if (okno.ShowDialog(this) != DialogResult.OK)
            return;

        try
        {
            File.WriteAllText(okno.FileName, tresc.Text, Encoding.UTF8);
        }
        catch (IOException ex)
        {
            PokazBlad("Nie udało się zapisać pliku", ex);
        }
        catch (UnauthorizedAccessException ex)
        {
            PokazBlad("Brak uprawnień do zapisania pliku", ex);
        }
    }

    private void Wczytaj(object? sender, EventArgs e)
    {
        using var okno = new OpenFileDialog { Filter = "Pliki tekstowe (*.txt)|*.txt|Wszystkie pliki (*.*)|*.*" };
        if (okno.ShowDialog(this) != DialogResult.OK)
            return;

        try
        {
            tresc.Text = File.ReadAllText(okno.FileName, Encoding.UTF8);
        }
        catch (IOException ex)
        {
            PokazBlad("Nie udało się wczytać pliku", ex);
        }
        catch (UnauthorizedAccessException ex)
        {
            PokazBlad("Brak uprawnień do odczytu pliku", ex);
        }
    }

    private void PokazBlad(string opis, Exception ex) =>
        MessageBox.Show($"{opis}: {ex.Message}", "Błąd", MessageBoxButtons.OK, MessageBoxIcon.Error);
}
