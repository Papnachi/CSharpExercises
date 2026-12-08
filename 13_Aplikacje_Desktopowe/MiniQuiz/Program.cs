using System.Drawing;
using System.Windows.Forms;

namespace MiniQuiz;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new QuizForm());
    }
}

internal sealed class QuizForm : Form
{
    private sealed record Pytanie(string Tresc, string[] Odpowiedzi, int Poprawna);

    private static readonly Pytanie[] Pytania =
    [
        new("Ile wynosi 7 × 8?", ["54", "56", "64", "48"], 1),
        new("Która planeta jest najbliżej Słońca?", ["Wenus", "Mars", "Merkury", "Ziemia"], 2),
        new("Ile boków ma sześciokąt?", ["5", "6", "7", "8"], 1),
        new("Jaki jest wynik 15 + 27?", ["32", "40", "42", "52"], 2),
        new("Który ocean jest największy?", ["Atlantycki", "Indyjski", "Arktyczny", "Spokojny"], 3)
    ];

    private readonly Label naglowek = new();
    private readonly Label trescPytania = new();
    private readonly RadioButton[] odpowiedzi = new RadioButton[4];
    private readonly Button dalej = new();
    private int indeksPytania;
    private int punkty;
    private bool zakonczony;

    public QuizForm()
    {
        Text = "Mini-quiz";
        ClientSize = new Size(560, 390);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;

        var uklad = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(20), RowCount = 4 };
        uklad.RowStyles.Add(new RowStyle(SizeType.Absolute, 40));
        uklad.RowStyles.Add(new RowStyle(SizeType.Absolute, 70));
        uklad.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        uklad.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));

        naglowek.Dock = DockStyle.Fill;
        naglowek.Font = new Font("Segoe UI", 11, FontStyle.Bold);
        trescPytania.Dock = DockStyle.Fill;
        trescPytania.Font = new Font("Segoe UI", 14);
        trescPytania.TextAlign = ContentAlignment.MiddleLeft;

        var grupa = new GroupBox { Text = "Wybierz jedną odpowiedź", Dock = DockStyle.Fill };
        var panelOdpowiedzi = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, Padding = new Padding(10), WrapContents = false };
        for (int i = 0; i < odpowiedzi.Length; i++)
        {
            odpowiedzi[i] = new RadioButton { AutoSize = true, Font = new Font("Segoe UI", 11), Margin = new Padding(3, 5, 3, 5) };
            panelOdpowiedzi.Controls.Add(odpowiedzi[i]);
        }
        grupa.Controls.Add(panelOdpowiedzi);

        dalej.Text = "Dalej";
        dalej.Dock = DockStyle.Right;
        dalej.Width = 120;
        dalej.Click += (_, _) => Dalej();

        uklad.Controls.Add(naglowek, 0, 0);
        uklad.Controls.Add(trescPytania, 0, 1);
        uklad.Controls.Add(grupa, 0, 2);
        uklad.Controls.Add(dalej, 0, 3);
        Controls.Add(uklad);
        PokazPytanie();
    }

    private void PokazPytanie()
    {
        naglowek.Text = $"Pytanie {indeksPytania + 1} z {Pytania.Length}    Wynik: {punkty}";
        Pytanie pytanie = Pytania[indeksPytania];
        trescPytania.Text = pytanie.Tresc;
        for (int i = 0; i < odpowiedzi.Length; i++)
        {
            odpowiedzi[i].Text = pytanie.Odpowiedzi[i];
            odpowiedzi[i].Checked = false;
            odpowiedzi[i].Visible = true;
        }
        dalej.Text = indeksPytania == Pytania.Length - 1 ? "Zakończ" : "Dalej";
    }

    private void Dalej()
    {
        if (zakonczony)
        {
            indeksPytania = 0;
            punkty = 0;
            zakonczony = false;
            PokazPytanie();
            return;
        }

        int wybrana = Array.FindIndex(odpowiedzi, odpowiedz => odpowiedz.Checked);
        if (wybrana < 0)
        {
            MessageBox.Show("Zaznacz odpowiedź, zanim przejdziesz dalej.", "Brak odpowiedzi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        if (wybrana == Pytania[indeksPytania].Poprawna)
            punkty++;

        indeksPytania++;
        if (indeksPytania < Pytania.Length)
        {
            PokazPytanie();
            return;
        }

        zakonczony = true;
        naglowek.Text = $"Koniec quizu — wynik: {punkty} / {Pytania.Length}";
        trescPytania.Text = punkty == Pytania.Length ? "Świetnie! Wszystkie odpowiedzi są poprawne." : "Dziękujemy za rozwiązanie quizu!";
        foreach (RadioButton odpowiedz in odpowiedzi)
            odpowiedz.Visible = false;
        dalej.Text = "Zagraj ponownie";
    }
}
