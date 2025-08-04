using Microsoft.Data.Sqlite;
using Microsoft.Win32;
using System.IO;
using System.Text.Json;
using System.Windows;

namespace NipedChallenge
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        /// <summary>
        /// Path to the database file.
        /// </summary>
        private string DatabasePath
        {
            get; set;
        }

        /// <summary>
        /// This is the class that handles all communication with and connections to the database.
        /// </summary>
        internal static DBConnection? DatabaseConnection { get; set; }

        /// <summary>
        /// Constructor. Initializes all xaml components, disables bottom two buttons (until database
        /// connection is set). Sets <c>DatabasePath</c> to the empty string, sets <c>DatabaseConnection</c>
        /// to <c>null</c>.
        /// </summary>
        public MainWindow()
        {
            InitializeComponent();
            LoadFromFileButton.IsEnabled = false;
            GetReportButton.IsEnabled = false;
            DatabasePath = string.Empty;
            DatabaseConnection = null;
        }

        /// <summary>
        /// Handles a <c>Click</c> of the <c>CreateNewButton</c>. Prompts user to save new database file
        /// somewhere, then prompts user to point to the NipedChallengeDatabase.sqlite3 template file,
        /// copies the template file to the selected file path, then sets up the database connection.
        /// </summary>
        /// <param name="sender">unused parameter</param>
        /// <param name="e">unused parameter</param>
        private void CreateNewButton_Click(object sender, RoutedEventArgs e)
        {
            // Prompt user to save new database file
            SaveFileDialog saveFileDialog = new()
            {
                AddExtension = true,
                OverwritePrompt = true,
                Filter = "SQLite Files (*.sqlite3)|*.sqlite3",
                ValidateNames = true,
                Title = "Save new Database File"
            };
            if (saveFileDialog.ShowDialog() == true)
            {
                // Set database path, then prompt user to find the template database
                DatabasePath = saveFileDialog.FileName;
                OpenFileDialog openFileDialog = new()
                {
                    Filter = "SQLite Files (*.sqlite3)|*.sqlite3",
                    Title = "Open NipedChallengeDatabase.sqlite3 in this project"
                };
                if (openFileDialog.ShowDialog() == true)
                {
                    // Copy the template file to the new database file path
                    File.Copy(openFileDialog.FileName, DatabasePath);

                    // Set up the database connection
                    SetDatabaseConnection();
                }
            }
        }

        private void OpenExistingButton_Click(object sender, RoutedEventArgs e)
        {
            // Prompt user to open the existing database
            OpenFileDialog openFileDialog = new()
            {
                Filter = "SQLite Files (*.sqlite3)|*.sqlite3",
                Title = "Open Existing Database File"
            };
            if (openFileDialog.ShowDialog() == true)
            {
                // Set DatabasePath
                DatabasePath = openFileDialog.FileName;

                // Set up database connection
                SetDatabaseConnection();
            }
        }

        /// <summary>
        /// This should be called after the <c>DatabasePath</c> property is set. Creates database connection
        /// strings and the <c>DatabaseConnection</c> property, displays database path in window. Checks to 
        /// see if data is already loaded into the database. If so, enables reporting button. If not, enables load
        /// data button.
        /// </summary>
        private void SetDatabaseConnection()
        {
            // Set up DatabaseConnection with connection strings
            DatabaseConnection = new(CreateReadOnlyDatabaseConnectionString(), CreateReadWriteDatabaseConnectionString());

            // Display database path in window
            DatabasePathBlock.Text = DatabasePath;

            // See if database has data loaded
            if (DatabaseConnection.DatabaseHasDataLoaded())
            {
                // Data is loaded so disable load, enable report
                LoadFromFileButton.IsEnabled = false;
                GetReportButton.IsEnabled = true;
            }
            else
            {
                // Data is not loaded so enable load, disable report
                LoadFromFileButton.IsEnabled = true;
                GetReportButton.IsEnabled = false;
            }
        }

        /// <summary>
        /// Prompts user to find the .json data directory. Then, loads the .json data
        /// into the database. Disables load button, enables report button.
        /// </summary>
        /// <param name="sender">unused parameter</param>
        /// <param name="e">unused parameter</param>
        private void LoadFromFileButton_Click(object sender, RoutedEventArgs e)
        {
            // Prompt user to find Data directory with .json files
            OpenFileDialog openFileDialog = new()
            {
                Filter = "Json files (*.json)|*.json",
                Title = "Select one of the two .json input files in the Data directory"
            };
            if (openFileDialog.ShowDialog() == true)
            {
                // Parse just the path to the files
                string DataDirectoryPath = openFileDialog.FileName;
                int EndIndex = DataDirectoryPath.LastIndexOf('\\');
                DataDirectoryPath = DataDirectoryPath[..EndIndex];

                // Set up FileStream to read clientData.json file
                FileStream ClientStream = new(DataDirectoryPath + "\\clientData.json", FileMode.Open);

                // Set up JsonSerializerOptions for Deserialize operations
                JsonSerializerOptions jsonSerializerOptions = new()
                {
                    PropertyNameCaseInsensitive = true
                };

                // Get Client list from .json file, close and dispose of file stream
                ClientDataList CDL = JsonSerializer.Deserialize<ClientDataList>(ClientStream, jsonSerializerOptions)!;
                ClientStream.Close();
                ClientStream.Dispose();

                // Loop through each client in the list, add it to the database
                int numClients = CDL.clients.Count;
                for (int i = 0; i < numClients; i++)
                {
                    CDL.clients[i].AddToDatabase();
                }

                // Set up FileStream to read medicalGuidelines.json file
                FileStream GuidelinesStream = new(DataDirectoryPath + "\\medicalGuidelines.json", FileMode.Open);

                // Get Medical Guidelines from .json file, close and dispose of file stream
                GuidelinesWrapper GW = JsonSerializer.Deserialize<GuidelinesWrapper>(GuidelinesStream, jsonSerializerOptions)!;
                GuidelinesStream.Close();
                GuidelinesStream.Dispose();

                // Add medical guidelines to database
                GW.guidelines.AddToDatabase();

                // Enable report button, disable load button
                LoadFromFileButton.IsEnabled = false;
                GetReportButton.IsEnabled = true;
            }
        }

        /// <summary>
        /// Opens a new window so user can select a client to view the report for.
        /// </summary>
        /// <param name="sender">unused parameter</param>
        /// <param name="e">unused parameter</param>
        private void GetReportButton_Click(object sender, RoutedEventArgs e)
        {
            ReportSelect RS = new();
            RS.ShowDialog();
        }

        /// <summary>
        /// Creates a connection string for the database in <c>DatabasePath</c> for 
        /// read-only connections.
        /// </summary>
        /// <returns>Read-only connection string for the database</returns>
        private string CreateReadOnlyDatabaseConnectionString()
        {
            SqliteConnectionStringBuilder sqliteConnectionStringBuilder = new()
            {
                DataSource = DatabasePath,
                Mode = SqliteOpenMode.ReadOnly
            };
            return sqliteConnectionStringBuilder.ToString();
        }

        /// <summary>
        /// Creates a connection string for the database in <c>DatabasePath</c> for
        /// read/write connections.
        /// </summary>
        /// <returns>Read/write connection string for the database</returns>
        private string CreateReadWriteDatabaseConnectionString()
        {
            SqliteConnectionStringBuilder sqliteConnectionStringBuilder = new()
            {
                DataSource = DatabasePath,
                Mode = SqliteOpenMode.ReadWrite
            };
            return sqliteConnectionStringBuilder.ToString();
        }
    }
}