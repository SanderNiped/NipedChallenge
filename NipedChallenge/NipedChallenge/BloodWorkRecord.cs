namespace NipedChallenge
{
    public class BloodWorkRecord
    {
        #region Property Definitions

        /// <summary>
        /// Private backing for <c>Cholesterol</c> property.
        /// </summary>
        private CholesterolLevels? _cholesterol;

        /// <summary>
        /// Results of a cholesterol blood test.
        /// </summary>
        public CholesterolLevels? Cholesterol
        {
            get { return _cholesterol; }
            set { _cholesterol = value; }
        }

        /// <summary>
        /// Private backing for <c>BloodSugar</c> property.
        /// </summary>
        private int? _bloodSugar;

        /// <summary>
        /// Results of a blood sugar test.
        /// </summary>
        public int? BloodSugar
        {
            get { return _bloodSugar; }
            set { _bloodSugar = value; }
        }

        /// <summary>
        /// Private backing for <c>BloodPressure</c> property.
        /// </summary>
        private BloodPressureValue? _bloodPressure;

        /// <summary>
        /// Results of a blood pressure test.
        /// </summary>
        public BloodPressureValue? BloodPressure
        {
            get { return _bloodPressure; }
            set { _bloodPressure = value; }
        }

        /// <summary>
        /// Private backing for the <c>DatabaseID</c> property.
        /// </summary>
        private long? _databaseID;

        /// <summary>
        /// ID of this record in the database, null if not yet entered.
        /// </summary>
        public long? DatabaseID
        {
            get => _databaseID;
            set => _databaseID = value;
        }

        #endregion Property Definitions

        /// <summary>
        /// Constructor. Sets Database ID to null.
        /// </summary>
        public BloodWorkRecord()
        {
            _databaseID = null;
        }

        /// <summary>
        /// Adds this BloodWorkRecord object to the database, sets DatabaseID to the ID in the database.
        /// </summary>
        public void AddToDatabase()
        {
            DatabaseID = MainWindow.DatabaseConnection!.AddBloodWorkRecord(this);
        }
    }
}
