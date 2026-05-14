using Microsoft.Maui.Controls;
using System.Collections.Generic;
using System.Linq;
namespace Oyun;

public partial class MainPage : ContentPage
{
    string currentPlayer = "X";
    bool isGameOver = false;

    public MainPage()
    {
        InitializeComponent();
    }

    // Kareye tıklandığında çalışan fonksiyon
    private void OnSquareClicked(object sender, EventArgs e)
    {
        var button = (Button)sender;

        // Eğer oyun bittiyse veya buton doluysa işlem yapma
        if (isGameOver || !string.IsNullOrEmpty(button.Text))
            return;

        // Hamleyi yap
        MakeMove(button);

        // Eğer oyun bitmediyse ve bilgisayara karşı modundaysak
        if (!isGameOver && VsComputerSwitch.IsToggled && currentPlayer == "O")
        {
            ComputerMove();
        }
    }

    private void MakeMove(Button button)
    {
        button.Text = currentPlayer;
        button.TextColor = currentPlayer == "X" ? Colors.Red : Colors.Blue;

        if (CheckWinner())
        {
            StatusLabel.Text = $"Tebrikler! Kazanan: {currentPlayer}";
            isGameOver = true;
            DisplayAlert("Oyun Bitti", $"Kazanan: {currentPlayer}", "Tamam");
        }
        else if (IsBoardFull())
        {
            StatusLabel.Text = "Berabere!";
            isGameOver = true;
            DisplayAlert("Oyun Bitti", "Beraberlik!", "Tamam");
        }
        else
        {
            // Sırayı değiştir
            currentPlayer = (currentPlayer == "X") ? "O" : "X";
            StatusLabel.Text = $"Sıra: {currentPlayer}";
        }
    }

    private void ComputerMove()
    {
        // Boş olan butonları bul
        var emptyButtons = GameGrid.Children
            .OfType<Button>()
            .Where(b => string.IsNullOrEmpty(b.Text))
            .ToList();

        if (emptyButtons.Any())
        {
            // Rastgele bir boş kare seç
            var random = new Random();
            int index = random.Next(emptyButtons.Count);
            MakeMove(emptyButtons[index]);
        }
    }

    private bool CheckWinner()
    {
        var buttons = GameGrid.Children.OfType<Button>().ToList();

        // Kazanma kombinasyonları (indisler)
        int[][] winners = new int[][]
        {
            new[] {0,1,2}, new[] {3,4,5}, new[] {6,7,8}, // Yatay
            new[] {0,3,6}, new[] {1,4,7}, new[] {2,5,8}, // Dikey
            new[] {0,4,8}, new[] {2,4,6}             // Çapraz
        };

        foreach (var w in winners)
        {
            if (!string.IsNullOrEmpty(buttons[w[0]].Text) &&
                buttons[w[0]].Text == buttons[w[1]].Text &&
                buttons[w[0]].Text == buttons[w[2]].Text)
            {
                return true;
            }
        }
        return false;
    }

    private bool IsBoardFull()
    {
        return GameGrid.Children.OfType<Button>().All(b => !string.IsNullOrEmpty(b.Text));
    }

    private void OnResetClicked(object sender, EventArgs e)
    {
        foreach (var child in GameGrid.Children)
        {
            if (child is Button btn) btn.Text = "";
        }
        currentPlayer = "X";
        isGameOver = false;
        StatusLabel.Text = "Sıra: X";
    }
}
