using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NipedChallenge
{
    public class QuestionnaireRecord
    {
        #region Property Definitions

        /// <summary>
        /// Private backing for <c>ExcerciseWeeklyMinutes</c> property.
        /// </summary>
        private int _exerciseWeeklyMinutes;

        /// <summary>
        /// Number of minutes of exercise in a week filled in on the <c>Questionnaire</c>.
        /// </summary>
        public int ExerciseWeeklyMinutes
        {
            get => _exerciseWeeklyMinutes; 
            set => _exerciseWeeklyMinutes = value; 
        }

        /// <summary>
        /// Private backing for <c>SleepQuality</c> property.
        /// </summary>
        private string _sleepQuality;

        /// <summary>
        /// Description of the average night of sleep as filled in on the <c>Questionnaire</c>. Includes
        /// number of hours and the quality of those hours.
        /// </summary>
        public string SleepQuality
        {
            get => _sleepQuality; 
            set => _sleepQuality = value; 
        }

        /// <summary>
        /// Private backing for <c>StressLevels</c> property.
        /// </summary>
        private string _stressLevels;

        /// <summary>
        /// Description of a person's current stress levels as self-reported on the <c>Questionnaire</c>.
        /// </summary>
        public string StressLevels
        {
            get => _stressLevels; 
            set => _stressLevels = value; 
        }

        /// <summary>
        /// Private backing for <c>DietQuality</c> property.
        /// </summary>
        private string _dietQuality;

        /// <summary>
        /// Description of the quality of a person's diet as self-reported on the <c>Questionnaire</c>.
        /// </summary>
        public string DietQuality
        {
            get => _dietQuality; 
            set => _dietQuality = value; 
        }

        /// <summary>
        /// Private backing for <c>DatabaseID</c> property.
        /// </summary>
        private long? _databaseID;

        /// <summary>
        /// ID of this record in the database, null if not entered.
        /// </summary>
        public long? DatabaseID
        {
            get => _databaseID;
            set => _databaseID = value;
        }

        #endregion Property Definitions

        /// <summary>
        /// Constructor. Sets all strings to the empty string, sets database ID to null.
        /// </summary>
        public QuestionnaireRecord()
        {
            _sleepQuality = string.Empty;
            _stressLevels = string.Empty;
            _dietQuality = string.Empty;
            DatabaseID = null;
        }

        /// <summary>
        /// Adds the medical questionnaire to the database.
        /// </summary>
        public void AddToDatabase()
        {
            DatabaseID = MainWindow.DatabaseConnection!.AddQuestionnaireRecord(this);
        }
    }
}
