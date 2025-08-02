namespace NipedChallenge
{
    public class CholesterolLevels
    {
        #region Property Definitions

        /// <summary>
        /// Private backing for <c>Total</c> property.
        /// </summary>
        private int _total;

        /// <summary>
        /// Total cholesterol level as reported by a blood test.
        /// </summary>
        public int Total
        {
            get { return _total; }
            set { _total = value; }
        }

        /// <summary>
        /// Private backing for <c>HDL</c> property.
        /// </summary>
        private int _hdl;

        /// <summary>
        /// HDL cholesterol level as reported by a blood test.
        /// </summary>
        public int HDL
        {
            get { return _hdl; }
            set { _hdl = value; }
        }

        /// <summary>
        /// Private backing for <c>LDL</c> property.
        /// </summary>
        private int _ldl;

        /// <summary>
        /// LDL cholesterol level as reported by a blood test.
        /// </summary>
        public int LDL
        {
            get { return _ldl; }
            set { _ldl = value; }
        }

        #endregion Property Definitions

        /// <summary>
        /// Constructor.
        /// </summary>
        public CholesterolLevels()
        {

        }

    }
}
