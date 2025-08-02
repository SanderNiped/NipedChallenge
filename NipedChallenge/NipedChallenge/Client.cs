using System.Text.Json.Serialization;

namespace NipedChallenge
{
    /// <summary>
    /// Enum representing available genders for <c>Client</c>s.
    /// </summary>
    public enum GenderEnum
    {
        Female,
        Male
    }
    public class Client
    {

        #region Property Definitions

        /// <summary>
        /// Private backing for <c>ID</c> property.
        /// </summary>
        private string _id;

        /// <summary>
        /// Unique identifier for the <c>Client</c>.
        /// </summary>
        public string ID
        {
            get => _id;
            set => _id = value;
        }

        /// <summary>
        /// Private backing for <c>Name</c> property.
        /// </summary>
        private string _name;

        /// <summary>
        /// Name of the <c>Client</c>.
        /// </summary>
        public string Name
        {
            get => _name;
            set => _name = value;
        }

        /// <summary>
        /// Private backing for <c>DateOfBirth</c> property.
        /// </summary>
        private DateOnly _dateOfBirth;

        /// <summary>
        /// Birth Date of the <c>Client</c>.
        /// </summary>
        public DateOnly DateOfBirth
        {
            get => _dateOfBirth;
            set => _dateOfBirth = value;
        }

        /// <summary>
        /// Private backing for <c>Gender</c> property.
        /// </summary>
        private GenderEnum _gender;


        /// <summary>
        /// The gender of the <c>Client</c>.
        /// </summary>
        [JsonConverter(typeof(JsonStringEnumConverter))]
        public GenderEnum Gender
        {
            get => _gender;
            set => _gender = value;
        }

        /// <summary>
        /// Private backing for <c>MedicalData</c> property.
        /// </summary>
        private MedicalDataRecord _medicalData;

        /// <summary>
        /// The <c>MedicalDataRecord</c> for the <c>Client</c>.
        /// </summary>
        public MedicalDataRecord MedicalData
        {
            get => _medicalData;
            set => _medicalData = value;
        }

        #endregion Property Definitions

        /// <summary>
        /// Constructor. Sets strings to the empty string, creates new <c>MedicalDataRecord</c>.
        /// </summary>
        public Client()
        {
            _id = string.Empty;
            _name = string.Empty;
            _medicalData = new MedicalDataRecord();
        }

        /// <summary>
        /// Inserts the Client into the database. First inserts the <c>MedicalData</c>, then inserts
        /// the <c>Client</c>.
        /// </summary>
        internal void AddToDatabase()
        {
            MedicalData.AddToDatabase();
            MainWindow.DatabaseConnection!.AddClient(this);
        }
    }
}
