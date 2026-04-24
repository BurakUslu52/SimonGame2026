using MySql.Data.MySqlClient;
using System.Windows;

namespace SimonGame
{
    public class DatabaseHandler
    {
        private readonly string connectionString;

        public DatabaseHandler(string server, string database, string uid, string password)
        {
            connectionString = $"SERVER={server};DATABASE={database};UID={uid};PASSWORD={password};";
        }

        // Methode zum Laden des höchsten Highscores aus der Datenbank
        public int LoadHighScore(int patient_id)
        {
            int highScore = 0;// Initialisiert die Variable für den Highscore mit 0.
            string sql = "SELECT MAX(Erreichter_Score) FROM Spielstand WHERE patient_id = @patient_id";

            try
            {
                // Erstellt eine Verbindung zur MySQL-Datenbank.
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    connection.Open();
                    MySqlCommand command = new MySqlCommand(sql, connection);
                    command.Parameters.AddWithValue("@patient_id", patient_id);
                    object result = command.ExecuteScalar();
                    if (result != DBNull.Value && result != null)
                    {
                        highScore = Convert.ToInt32(result);
                    }
                }
            }
            catch (Exception ex)
            {
                // Fehlerbehandlung – hier können Sie z.B. eine Fehlermeldung ausgeben
                MessageBox.Show($"Fehler beim Laden des Highscores: {ex.Message}");
            }

            return highScore;
        }

        // Methode zum Speichern eines neuen Highscores in der Datenbank
        public void SaveHighScore(int score, int patient_id)
        {
            string sql = "INSERT INTO spielstand (patient_id, Datum, Uhrzeit, Erreichter_Score) VALUES (@patient_id, @Datum, @Uhrzeit, @Erreichter_Score);";

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    connection.Open();
                    MySqlCommand command = new MySqlCommand(sql, connection);
                    command.Parameters.AddWithValue("@patient_id", patient_id);
                    command.Parameters.AddWithValue("@Datum", DateOnly.FromDateTime(DateTime.Now).ToString("yyyy-MM-dd"));
                    command.Parameters.AddWithValue("@Uhrzeit", TimeOnly.FromDateTime(DateTime.Now));
                    command.Parameters.AddWithValue("@Erreichter_Score", score);
                    command.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                // Fehlerbehandlung – hier können Sie z.B. eine Fehlermeldung ausgeben
                MessageBox.Show($"Fehler beim Speichern des Highscores: {ex.Message}");
            }
        }

        public List<Patient> LoadPatients()
        {
            List<Patient> patients = new List<Patient>();
            string sql = "SELECT * From Patienten";

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    connection.Open();
                    MySqlCommand command = new MySqlCommand(sql, connection);
                    using (MySqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            int id = reader.GetInt32("id");
                            string vorname = reader.GetString("vorname");
                            string nachname = reader.GetString("nachname");
                            DateTime geburtsdatum = reader.GetDateTime("geburtsdatum");

                            patients.Add(new Patient(id, vorname, nachname, geburtsdatum));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Fehler beim Laden der Patienten: {ex.Message}");
            }
            return patients;
        }
        public List<ScoreEntry> LoadDataFromPatient(int patient_id)
        {
            List<ScoreEntry> result = new List<ScoreEntry>();
            using (var connection = new MySqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    string query = "SELECT Datum, Erreichter_Score FROM spielstand WHERE patient_id = @patient_id ORDER BY Datum";
                    MySqlCommand cmd = new MySqlCommand(query, connection);
                    cmd.Parameters.AddWithValue("@patient_id", patient_id);

                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            // In this case, we load the highest score per player.
                            result.Add(new ScoreEntry
                            {
                                Score = reader.GetInt32("Erreichter_Score"),
                                Datum = reader.GetDateTime("Datum")
                                // Date is not relevant for this query, so we don't load it.
                            });
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Fehler beim Laden der Highscore-Liste: {ex.Message}");
                }
            }
            return result;
        }

        public bool createPatient(string firstname, string lastname, string birthday)
        {
            string sql = "INSERT INTO Patienten (vorname, nachname, geburtsdatum) VALUES (@vorname , @nachname, @geburtsdatum)";
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    connection.Open();
                    MySqlCommand command = new MySqlCommand(sql, connection);
                    command.Parameters.AddWithValue("@vorname", firstname);
                    command.Parameters.AddWithValue("@nachname", lastname);
                    command.Parameters.AddWithValue("@geburtsdatum", birthday);
                    command.ExecuteNonQuery();
                    return true;
                }
            }
            catch (Exception ex)
            {
                // Fehlerbehandlung – hier können Sie z.B. eine Fehlermeldung ausgeben
                MessageBox.Show($"Fehler beim Speichern eines neuen Patienten: {ex.Message}");
                return false;
            }
        }

        public bool deletePatient(Patient patient)
        {
            deleteSpielstaende(patient);
            string sql = "DELETE FROM Patienten WHERE id = @patient_id";
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    connection.Open();
                    MySqlCommand command = new MySqlCommand(sql, connection);
                    command.Parameters.AddWithValue("@patient_id", patient.Id);
                    command.ExecuteNonQuery();
                    return true;
                }
            }
            catch (Exception ex)
            {
                // Fehlerbehandlung – hier können Sie z.B. eine Fehlermeldung ausgeben
                MessageBox.Show($"Fehler beim Löschen eines Patienten: {ex.Message}");
                return false;
            }
        }

        public bool deleteSpielstaende(Patient patient)
        {
            string sql = "DELETE FROM Spielstand WHERE patient_id = @patient_id";
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    connection.Open();
                    MySqlCommand command = new MySqlCommand(sql, connection);
                    command.Parameters.AddWithValue("@patient_id", patient.Id);
                    command.ExecuteNonQuery();
                    return true;
                }
            }
            catch (Exception ex)
            {
                // Fehlerbehandlung – hier können Sie z.B. eine Fehlermeldung ausgeben
                MessageBox.Show($"Fehler beim Löschen des Spielstandes: {ex.Message}");
                return false;
            }
        }
    }

}
