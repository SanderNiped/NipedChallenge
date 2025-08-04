namespace NipedChallenge
{
    /// <summary>
    /// This is set of guidelines for cholesterol values. It has a <c>GuidelineSet</c> for each reading:
    /// total, HDL, and LDL.
    /// </summary>
    public class CholesterolGuidelineSet
    {
        #region Property Definitions

        /// <summary>
        /// Private backing for <c>Total</c> property.
        /// </summary>
        private GuidelineSet _total;

        /// <summary>
        /// Guidelines for Total cholesterol.
        /// </summary>
        public GuidelineSet Total
        {
            get => _total;
            set => _total = value;
        }

        /// <summary>
        /// Private backing for <c>HDL</c> property.
        /// </summary>
        private GuidelineSet _hDL;

        /// <summary>
        /// Guidelines for HDL Cholesterol.
        /// </summary>
        public GuidelineSet HDL
        {
            get => _hDL;
            set => _hDL = value;
        }

        /// <summary>
        /// Private backing for <c>LDL</c> property.
        /// </summary>
        private GuidelineSet _lDL;

        /// <summary>
        /// Guidelines for LDL Cholesterol.
        /// </summary>
        public GuidelineSet LDL
        {
            get => _lDL;
            set => _lDL = value;
        }

        #endregion Property Definitions

        /// <summary>
        /// Public constructor. Creates a new <c>GuidelineSet</c> for each property.
        /// </summary>
        public CholesterolGuidelineSet()
        {
            _total = new GuidelineSet();
            _hDL = new GuidelineSet();
            _lDL = new GuidelineSet();
        }
    }
}
