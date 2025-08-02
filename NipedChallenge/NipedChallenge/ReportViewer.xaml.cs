using System.Windows;

namespace NipedChallenge
{
    /// <summary>
    /// Interaction logic for ReportViewer.xaml. Displays a report for a single client.
    /// </summary>
    public partial class ReportViewer : Window
    {
        /// <summary>
        /// Constructor. Sets TextBlocks to display the results for each item in the report.
        /// </summary>
        /// <param name="DisplayReport">Report to display</param>
        public ReportViewer(Report DisplayReport)
        {
            InitializeComponent();

            TotalCholesterolResults.Text = DisplayReport.TotalCholesterolDesc.ToString();
            HDLCholesterolResults.Text = DisplayReport.HDLCholesterolDesc.ToString();
            LDLCholesterolResults.Text = DisplayReport.LDLCholesterolDesc.ToString();
            BloodSugarResults.Text = DisplayReport.BloodSugarDesc.ToString();
            BloodPressureResults.Text = DisplayReport.BloodPressureDesc.ToString();
            ExerciseResults.Text = DisplayReport.ExerciseWeeklyMinutesDesc.ToString();
            SleepQualityResults.Text = DisplayReport.SleepQualityDesc.ToString();
            StressLevelsResults.Text = DisplayReport.StressLevelDesc.ToString();
            DietQualityResults.Text = DisplayReport.DietQualityDesc.ToString();
        }

        /// <summary>
        ///  Closes this window
        /// </summary>
        /// <param name="sender">unused parameter</param>
        /// <param name="e">unused parameter</param>
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
