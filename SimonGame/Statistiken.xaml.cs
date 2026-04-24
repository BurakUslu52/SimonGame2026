using Microsoft.Research.DynamicDataDisplay;
using Microsoft.Research.DynamicDataDisplay.DataSources;
using Microsoft.Research.DynamicDataDisplay.PointMarkers;
using System.Windows;
using System.Windows.Media;

namespace SimonGame
{
    public partial class Statistiken : Window
    {
        private readonly DatabaseHandler dbHandler;

        // Pass the DatabaseHandler instance and player name to the constructor
        public Statistiken(DatabaseHandler db, int patient_id)
        {
            InitializeComponent();
            this.dbHandler = db;
            LoadDataAndPlot(patient_id);
        }

        private void LoadDataAndPlot(int patient_id)
        {
            var data = dbHandler.LoadDataFromPatient(patient_id);

            // X und Y Listen bauen
            List<DateTime> dates = new List<DateTime>();
            List<int> scores = new List<int>();

            foreach (var entry in data)
            {
                dates.Add(entry.Datum);
                scores.Add(entry.Score);
            }

            // Datenquelle für D3
            var xData = new EnumerableDataSource<DateTime>(dates);
            xData.SetXMapping(x => dateAxis.ConvertToDouble(x));

            var yData = new EnumerableDataSource<int>(scores);
            yData.SetYMapping(y => y);

            var composite = new CompositeDataSource(xData, yData);

            // Verwende den Spielernamen für die Legende
            plotter.AddLineGraph(composite, Colors.Cyan, 2, $"Patient {patient_id}");

            var markers = new ElementMarkerPointsGraph
            {
                DataSource = xData,
                Marker = new CircleElementPointMarker
                {
                    Size = 10,
                    Brush = Brushes.Cyan,
                    Fill = Brushes.Cyan
                }
            };
            plotter.Children.Add( markers );
        }

        private void btnZurueck_Click(object sender, RoutedEventArgs e)
        {
            // Schließt das Statistik-Fenster
            this.Close();
        }
    }
}
