namespace NipedChallenge
{
    public class BloodPressureValue
    {
        #region Property Definitions

        /// <summary>
        /// Private backing for the <c>Systolic</c> property.
        /// </summary>
        private int _systolic;

        /// <summary>
        /// Systolic blood pressure reading.
        /// </summary>
        public int Systolic
        {
            get { return _systolic; }
            set { _systolic = value; }
        }

        /// <summary>
        /// Private backing for the <c>Diastolic</c> property.
        /// </summary>
        private int _diastolic;

        /// <summary>
        /// Diastolic blood pressure reading.
        /// </summary>
        public int Diastolic
        {
            get { return _diastolic; }
            set { _diastolic = value; }
        }

        #endregion Property Definitions
    }
}
