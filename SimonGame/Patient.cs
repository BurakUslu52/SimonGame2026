namespace SimonGame
{
    public class Patient

    {

        public int Id { get; set; }

        public string Vorname { get; set; }

        public string Nachname { get; set; }

        public DateTime Geburtsdatum { get; set; }

        public string VollerName => $"{Vorname} {Nachname}";

        public Patient(int id, string vorname, string nachname, DateTime geburtsdatum)

        {

            Id = id;

            Vorname = vorname;

            Nachname = nachname;

            Geburtsdatum = geburtsdatum;

        }

        public override string ToString()

        {

            return $"{Vorname} {Nachname} ({Geburtsdatum: yyyy-MM-dd})";

        }

    }

}
