namespace NipedChallenge
{
    /// <summary>
    /// This is a class for providing guidelines for both systolic and diastolic blood pressure.
    /// </summary>
    public class BloodPressureSet
    {
        #region Property Definitions

        /// <summary>
        /// Private backing for <c>Systolic</c> property.
        /// </summary>
        private string _systolic;

        /// <summary>
        /// Guidelines for Systolic blood pressure.
        /// </summary>
        public string Systolic
        {
            get => _systolic;
            set => _systolic = value;
        }

        /// <summary>
        /// Private backing for <c>Diastolic</c> property.
        /// </summary>
        private string _diastolic;

        /// <summary>
        /// Guidelines for Diastolic blood pressure.
        /// </summary>
        public string Diastolic
        {
            get => _diastolic;
            set => _diastolic = value;
        }

        #endregion Property Definitions

        /// <summary>
        /// Constructor. Initializes private strings to the empty string.
        /// </summary>
        public BloodPressureSet()
        {
            _systolic = string.Empty;
            _diastolic = string.Empty;
        }
    }
}
