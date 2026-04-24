using System.Globalization;
using System.Windows;
using System.Windows.Controls;

namespace SimonGame
{
    /// <summary>
    /// Interaktionslogik für Window1.xaml
    /// </summary>
    public partial class ManagementDialog : Window
    {
        private StartWindow startWindow;
        public ManagementDialog(StartWindow startwindow)
        {
            InitializeComponent();
            this.startWindow = startwindow;
        }

        private void txtVorname_TextChanged(object sender, TextChangedEventArgs e)
        {

        }

        private void txtNachname_TextChanged(object sender, TextChangedEventArgs e)
        {

        }

        private void btnSpeichern_Click(object sender, RoutedEventArgs e)
        {
            // 1. Prüft, ob der Name oder Nachname fehlt.
            bool nameFehlt = string.IsNullOrWhiteSpace(txtVorname.Text);
            bool nachnameFehlt = string.IsNullOrWhiteSpace(txtNachname.Text);

            // 2. Prüft, ob das Geburtsdatum nicht geändert wurde.
            bool geburtsdatumFehlt = dpGeburtsdatum.SelectedDate == null;

            // Wenn eines der Felder fehlt, wird ein Pop-up-Fehler angezeigt.
            if (nameFehlt || nachnameFehlt || geburtsdatumFehlt)
            {
                MessageBox.Show("Bitte geben Sie alle erforderlichen Daten ein: Name, Nachname und Geburtsdatum.", "Fehlende Eingabe");
            }
            else
            {
                DatabaseHandler dbHandler = new DatabaseHandler("localhost", "simonsgame", "root", "123456");
                string givenDate = dpGeburtsdatum.Text;
                DateTime date = DateTime.ParseExact(givenDate, "dd.MM.yyyy", CultureInfo.InvariantCulture);
                string output = date.ToString("yyyy-MM-dd");
                bool success = dbHandler.createPatient(txtVorname.Text, txtNachname.Text, output);
                if (success)
                {
                    this.Close();
                    this.startWindow.loadListBox();


                }
            }
        }


        private void btnZurueck_Click(object sender, RoutedEventArgs e)
        {
            btnSpeichern.IsEnabled = false;
            this.Close();
        }

    }
}
