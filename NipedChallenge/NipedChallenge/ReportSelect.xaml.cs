using System.Windows;

namespace NipedChallenge
{
    /// <summary>
    /// Interaction logic for ReportSelect.xaml. Allows user to select a client and open their
    /// report.
    /// </summary>
    public partial class ReportSelect : Window
    {
        /// <summary>
        /// Items Source for combo box to select client.
        /// </summary>
        List<Client> clients { get; set; }

        /// <summary>
        /// Constructor. Gets list of clients and displays them in the combo box.
        /// </summary>
        public ReportSelect()
        {
            InitializeComponent();
            clients = MainWindow.DatabaseConnection!.GetClients();
            ClientBox.ItemsSource = clients;
        }

        /// <summary>
        /// Makes sure a client is selected, if so, generates and displays
        /// their report in another window.
        /// </summary>
        /// <param name="sender">unused parameter</param>
        /// <param name="e">unused parameter</param>
        private void ReportButton_Click(object sender, RoutedEventArgs e)
        {
            if (ClientBox.SelectedIndex != -1)
            {
                // Get medical guidelines from the database for the report
                MedicalGuidelines MG = MainWindow.DatabaseConnection!.GetMedicalGuidelines();

                Client SelectedClient = (Client)ClientBox.SelectedItem;
                Report ClientReport = new(SelectedClient.MedicalData.BloodWork, SelectedClient.MedicalData.Questionnaire, MG);

                ReportViewer RV = new(ClientReport);
                RV.ShowDialog();
            }
        }

        /// <summary>
        /// Closes the window.
        /// </summary>
        /// <param name="sender">unused parameter</param>
        /// <param name="e">unused parameter</param>
        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
