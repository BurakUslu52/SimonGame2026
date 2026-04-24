using System.Windows;

namespace SimonGame
{
    public partial class StartWindow : Window
    {
        DatabaseHandler db;// Eine Instanz, die für die Datenbankkommunikation zuständig ist.
        public StartWindow()
        {
            InitializeComponent();
            db = new DatabaseHandler("localhost", "simonsgame", "root", "123456");// Stellt die Verbindung zur Datenbank her.
            PatientListBox.ItemsSource = db.LoadPatients();// Lädt die Patienten aus der Datenbank und füllt die Liste.

        }


        private void PlayButton_Click(object sender, RoutedEventArgs e)
        {
            Patient selectedPatient = PatientListBox.SelectedItem as Patient;// Holt den ausgewählten Patienten.

            if (selectedPatient == null)
            {
                MessageBox.Show("Bitte einen Patienten auswählen", "Name erforderlich",
                               MessageBoxButton.OK, MessageBoxImage.Warning);

                return;
            }

            // Hauptspiel öffnen
            MainWindow gameWindow = new MainWindow(selectedPatient.Id);
            gameWindow.Show();

            // Startfenster schließen
            this.Close();
        }

        private void NameTextBox_KeyDown(object sender, System.Windows.Input.KeyEventArgs e)
        // Dieser Code wird ausgeführt, wenn eine Taste im Textfeld 'NameTextBox' gedrückt wird.
        {
            // Überprüft, ob die gedrückte Taste die 'Enter'-Taste war.
            if (e.Key == System.Windows.Input.Key.Enter)
            {
                // Wenn 'Enter' gedrückt wurde, wird der Code des 'Play'-Buttons ausgelöst.
                // Dies startet das Spiel, als hätte man den Button geklickt.
                PlayButton_Click(sender, e);
            }
        }

        private void ScrollBar_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {

        }

        private void ManageButton_Click(object sender, RoutedEventArgs e)
        {
            ManagementDialog managementWindow = new ManagementDialog(this);
            managementWindow.Show();
        }


        private void Delete_Button_Click(object sender, RoutedEventArgs e)
        {
            Patient selectedPatient = PatientListBox.SelectedItem as Patient;
            db.deletePatient(selectedPatient);
            PatientListBox.ItemsSource = db.LoadPatients();

        }

        public void loadListBox()
        {
            PatientListBox.ItemsSource = db.LoadPatients();// Methode zum Neuladen der Patientenliste.
        
    }
     }
}