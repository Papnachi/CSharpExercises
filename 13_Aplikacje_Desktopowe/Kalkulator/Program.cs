using System.Globalization;
using System.Drawing;
using System.Windows.Forms;

namespace Kalkulator;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new KalkulatorForm());
    }
}

internal sealed class KalkulatorForm : Form
{
    private readonly TextBox wyswietlacz = new();
    private decimal poprzedniaWartosc;
    private string? dzialanie;
    private bool nowaLiczba = true;

    public KalkulatorForm()
    {
        Text = "Kalkulator";
        ClientSize = new Size(320, 420);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;

        wyswietlacz.Dock = DockStyle.Fill;
        wyswietlacz.Font = new Font("Segoe UI", 24);
        wyswietlacz.ReadOnly = true;
        wyswietlacz.TextAlign = HorizontalAlignment.Right;
        wyswietlacz.Text = "0";

        var siatka = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 4,
            RowCount = 6,
            Padding = new Padding(8)
        };
        for (int i = 0; i < 4; i++)
            siatka.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
        siatka.RowStyles.Add(new RowStyle(SizeType.Absolute, 72));
        for (int i = 1; i < 6; i++)
            siatka.RowStyles.Add(new RowStyle(SizeType.Percent, 25));

        siatka.Controls.Add(wyswietlacz, 0, 0);
        siatka.SetColumnSpan(wyswietlacz, 4);
        string[,] przyciski =
        {
            { "7", "8", "9", "/" },
            { "4", "5", "6", "*" },
            { "1", "2", "3", "-" },
            { "C", "0", ",", "+" }
        };

        for (int wiersz = 0; wiersz < 4; wiersz++)
        {
            for (int kolumna = 0; kolumna < 4; kolumna++)
            {
                string etykieta = przyciski[wiersz, kolumna];
                var przycisk = new Button
                {
                    Text = etykieta,
                    Dock = DockStyle.Fill,
                    Font = new Font("Segoe UI", 16),
                    Margin = new Padding(3)
                };
                przycisk.Click += (_, _) => Kliknieto(etykieta);
                siatka.Controls.Add(przycisk, kolumna, wiersz + 1);
            }
        }

        var rownaSie = new Button { Text = "=", Dock = DockStyle.Fill, Font = new Font("Segoe UI", 16), Margin = new Padding(3) };
        rownaSie.Click += (_, _) => Oblicz();
        siatka.Controls.Add(rownaSie, 0, 5);
        siatka.SetColumnSpan(rownaSie, 4);
        Controls.Add(siatka);
    }

    private void Kliknieto(string znak)
    {
        if (znak == "C")
        {
            wyswietlacz.Text = "0";
            poprzedniaWartosc = 0;
            dzialanie = null;
            nowaLiczba = true;
            return;
        }

        if (znak is "+" or "-" or "*" or "/")
        {
            if (!decimal.TryParse(wyswietlacz.Text, NumberStyles.Number, CultureInfo.CurrentCulture, out poprzedniaWartosc))
                return;
            dzialanie = znak;
            nowaLiczba = true;
            return;
        }

        if (nowaLiczba)
        {
            wyswietlacz.Text = znak == "," ? "0," : znak;
            nowaLiczba = false;
        }
        else if (znak != "," || !wyswietlacz.Text.Contains(','))
        {
            wyswietlacz.Text = wyswietlacz.Text == "0" && znak != "," ? znak : wyswietlacz.Text + znak;
        }
    }

    private void Oblicz()
    {
        if (dzialanie is null || !decimal.TryParse(wyswietlacz.Text, NumberStyles.Number, CultureInfo.CurrentCulture, out decimal b))
            return;

        if (dzialanie == "/" && b == 0)
        {
            MessageBox.Show("Nie można dzielić przez zero.", "Błąd", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            decimal wynik = dzialanie switch
            {
                "+" => poprzedniaWartosc + b,
                "-" => poprzedniaWartosc - b,
                "*" => poprzedniaWartosc * b,
                "/" => poprzedniaWartosc / b,
                _ => b
            };
            wyswietlacz.Text = wynik.ToString(CultureInfo.CurrentCulture);
            dzialanie = null;
            nowaLiczba = true;
        }
        catch (OverflowException)
        {
            MessageBox.Show("Wynik jest poza zakresem kalkulatora.", "Błąd", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
