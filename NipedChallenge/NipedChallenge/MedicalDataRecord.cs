using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Navigation;

namespace NipedChallenge
{
    /// <summary>
    /// This class encapsulates all the test and questionnaire results for a single client.
    /// </summary>
    public class MedicalDataRecord
    {
        #region Property Definitions

        /// <summary>
        /// Private backing for <c>BloodWork</c> property.
        /// </summary>
        private BloodWorkRecord _bloodWork;

        /// <summary>
        /// All information regarding a set of bloodwork for the client.
        /// </summary>
        public BloodWorkRecord BloodWork
        {
            get => _bloodWork;
            set => _bloodWork = value;
        }

        /// <summary>
        /// Private backing for <c>Questionnaire</c> property.
        /// </summary>
        private QuestionnaireRecord _questionnaire;

        /// <summary>
        /// All information contained in a medical questionnaire for a client.
        /// </summary>
        public QuestionnaireRecord Questionnaire
        {
            get => _questionnaire;
            set => _questionnaire = value;
        }

        #endregion Property Definitions

        /// <summary>
        /// Constructor. Creates new BloodWorkRecord and QuestionnaireRecord objects for
        /// the properties.
        /// </summary>
        public MedicalDataRecord()
        {
            _bloodWork = new();
            _questionnaire = new();
        }

        /// <summary>
        /// Adds the medical data to the database.
        /// </summary>
        public void AddToDatabase()
        {
            BloodWork.AddToDatabase();
            Questionnaire.AddToDatabase();
        }
    }
}
