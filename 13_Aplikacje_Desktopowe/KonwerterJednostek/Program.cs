using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace KonwerterJednostek;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new KonwerterForm());
    }
}

internal sealed class KonwerterForm : Form
{
    private readonly TextBox wartosc = new();
    private readonly ComboBox zJednostki = new();
    private readonly ComboBox naJednostke = new();
    private readonly Label wynik = new();

    public KonwerterForm()
    {
        Text = "Konwerter temperatury";
        ClientSize = new Size(460, 270);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;

        var uklad = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(18), ColumnCount = 2, RowCount = 5 };
        uklad.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38));
        uklad.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 62));
        uklad.RowStyles.Add(new RowStyle(SizeType.Absolute, 45));
        uklad.RowStyles.Add(new RowStyle(SizeType.Absolute, 45));
        uklad.RowStyles.Add(new RowStyle(SizeType.Absolute, 45));
        uklad.RowStyles.Add(new RowStyle(SizeType.Absolute, 55));
        uklad.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        wartosc.Dock = DockStyle.Fill;
        wartosc.Font = new Font("Segoe UI", 11);
        wartosc.Text = "0";
        UstawJednostki(zJednostki);
        UstawJednostki(naJednostke);
        zJednostki.SelectedIndex = 0;
        naJednostke.SelectedIndex = 1;
        wynik.Dock = DockStyle.Fill;
        wynik.Font = new Font("Segoe UI", 14, FontStyle.Bold);
        wynik.TextAlign = ContentAlignment.MiddleCenter;

        uklad.Controls.Add(new Label { Text = "Wartość:", AutoSize = true, Anchor = AnchorStyles.Left }, 0, 0);
        uklad.Controls.Add(wartosc, 1, 0);
        uklad.Controls.Add(new Label { Text = "Z jednostki:", AutoSize = true, Anchor = AnchorStyles.Left }, 0, 1);
        uklad.Controls.Add(zJednostki, 1, 1);
        uklad.Controls.Add(new Label { Text = "Na jednostkę:", AutoSize = true, Anchor = AnchorStyles.Left }, 0, 2);
        uklad.Controls.Add(naJednostke, 1, 2);
        var konwertuj = new Button { Text = "Konwertuj", Dock = DockStyle.Fill };
        konwertuj.Click += (_, _) => Konwertuj();
        uklad.Controls.Add(konwertuj, 0, 3);
        uklad.SetColumnSpan(konwertuj, 2);
        uklad.Controls.Add(wynik, 0, 4);
        uklad.SetColumnSpan(wynik, 2);
        Controls.Add(uklad);
    }

    private static void UstawJednostki(ComboBox lista)
    {
        lista.Dock = DockStyle.Fill;
        lista.DropDownStyle = ComboBoxStyle.DropDownList;
        lista.Items.AddRange(["Celsjusz (°C)", "Fahrenheit (°F)", "Kelwin (K)"]);
    }

    private void Konwertuj()
    {
        if (!double.TryParse(wartosc.Text, NumberStyles.Float, CultureInfo.CurrentCulture, out double liczba) || !double.IsFinite(liczba))
        {
            MessageBox.Show("Wpisz poprawną, skończoną wartość liczbową.", "Nieprawidłowa wartość", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            wartosc.Focus();
            return;
        }

        double celsius = zJednostki.SelectedIndex switch
        {
            0 => liczba,
            1 => (liczba - 32) * 5 / 9,
            2 => liczba - 273.15,
            _ => liczba
        };

        if (celsius < -273.15)
        {
            MessageBox.Show("Temperatura nie może być niższa od zera bezwzględnego.", "Nieprawidłowa temperatura", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        double rezultat = naJednostke.SelectedIndex switch
        {
            0 => celsius,
            1 => celsius * 9 / 5 + 32,
            2 => celsius + 273.15,
            _ => celsius
        };
        wynik.Text = $"Wynik: {rezultat.ToString("0.##", CultureInfo.CurrentCulture)} {Symbol(naJednostke.SelectedIndex)}";
    }

    private static string Symbol(int indeks) => indeks switch
    {
        0 => "°C",
        1 => "°F",
        2 => "K",
        _ => ""
    };
}
