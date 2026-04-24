using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;

namespace SimonGame
{
    /// <summary>
    /// Interaktionslogik für MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private readonly List<int> sequence = new();
        private readonly List<int> userInput = new();
        private int turn;
        private int highscore = 0;
        private int patient_id;
        private bool playerTurn = false;
        private readonly Ellipse[] leds;
        private readonly Button[] buttons;
        private readonly Brush[] ledColors = { Brushes.Red, Brushes.Yellow, Brushes.Green, Brushes.Blue };

        // NEU: Eine Instanz des DatabaseHandler
        private readonly DatabaseHandler dbHandler;

        public MainWindow(int patient_id)
        {
            InitializeComponent();

            this.KeyDown += MainWindow_KeyDown;
            this.Focusable = true;
            this.Focus();

            leds = new[] { ledRed, ledYellow, ledGreen, ledBlue };
            buttons = new[] { btnRed, btnYellow, btnGreen, btnBlue };

            // NEU: Initialisierung des DatabaseHandler
            dbHandler = new DatabaseHandler("localhost", "simonsgame", "root", "123456");
            this.patient_id = patient_id;
            // NEU: Highscore aus der Datenbank laden
            highscore = dbHandler.LoadHighScore(patient_id);
            txtHighS.Text = $"High Score: {highscore}";


            toggleButtons(false);
        }

        // NEU: Hiermit können Sie den Highscore in der DB auf 0 setzen
        // oder Sie löschen einfach alle Einträge. Der Einfachheit halber lassen wir dies hier weg.
        private void MainWindow_KeyDown(object sender, KeyEventArgs e)
        {
            if (Keyboard.Modifiers == ModifierKeys.Control && e.Key == Key.R)
            {
                MessageBox.Show("Highscore wird aus der Datenbank geladen. Lokales Zurücksetzen nicht möglich.", "Info", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private async void btnStart_Click(object sender, RoutedEventArgs e)
        {
            sequence.Clear();
            userInput.Clear();
            turn = 0;
            playerTurn = false;
            btnStart.IsEnabled = false;
            //updateDisplay();
            await nextTurn();
        }

        private async Task nextTurn()
        {
            userInput.Clear();
            sequence.Add(new Random().Next(0, 4));
            //turn++;
            playerTurn = false;
            toggleButtons(false);
            await showSequence();
        }

        private async Task showSequence()
        {
            toggleButtons(false);
            foreach (var index in sequence)
            {
                leds[index].Fill = ledColors[index];
                System.Media.SystemSounds.Beep.Play();
                await Task.Delay(500);
                leds[index].Fill = Brushes.Gray;
                await Task.Delay(300);
            }
            playerTurn = true;
            toggleButtons(true);
        }

        private async void Button_Click(object sender, RoutedEventArgs e)
        {
            if (!playerTurn) return;

            int index = int.Parse(((Button)sender).Tag.ToString());
            leds[index].Fill = ledColors[index];
            System.Media.SystemSounds.Beep.Play();
            await Task.Delay(500);
            leds[index].Fill = Brushes.Gray;
            userInput.Add(index);

            if (sequence[userInput.Count - 1] != index)
            {
                await GameOver();
                return;
            }

            if (userInput.Count == sequence.Count)
            {
                turn++;
                updateDisplay();
                await Task.Delay(500);
                await nextTurn();
            }
        }

        private async Task GameOver()
        {
            playerTurn = false;
            toggleButtons(false);

            playerTurn = false;
            toggleButtons(false);

            highscore = turn;
            updateDisplay();

            // NEU: Highscore in die Datenbank speichern
            dbHandler.SaveHighScore(highscore, patient_id);

            // UPDATEDISPLAY();
            for (int i = 0; i < 4; i++)
            {
                foreach (var led in leds)
                {
                    led.Fill = Brushes.Red;
                    System.Media.SystemSounds.Beep.Play();
                }
                await Task.Delay(100);
                foreach (var led in leds)
                {
                    led.Fill = Brushes.Gray;
                }
                await Task.Delay(100);

                btnStart.IsEnabled = true;
                txtCurrentS.Text = $"Your Score: 0";
            }
        }


        private void toggleButtons(bool enabled)
        {
            foreach (var btn in buttons)
            {
                btn.IsEnabled = enabled;
            }

        }
        private void updateDisplay()
        {
            txtHighS.Text = $"High Score: {highscore}";
            txtCurrentS.Text = $"Your Score: {turn}";
        }

        private void btnAdmin_Click(object sender, RoutedEventArgs e)
        {
            Statistiken st = new Statistiken(dbHandler, patient_id);
            st.Show();

        }

        private void btnZurueck_Click(object sender, RoutedEventArgs e)
        {
            // Schließt das aktuelle Fenster (d.h. dieses Fenster)
            // und kehrt zum vorherigen Fenster zurück, das es aufgerufen hat.
            StartWindow startWindow = new StartWindow();
            startWindow.Show();
            this.Close();
        }
    }


}