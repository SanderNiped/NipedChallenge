namespace NipedChallenge
{
    /// <summary>
    /// This is a set of guidelines for a single value. There is one string each for Optimal, NeedsAttention,
    /// and SeriousIssue guidelines.
    /// </summary>
    public class GuidelineSet
    {
        #region Property Definitions

        /// <summary>
        /// Private backing for <c>Optimal</c> property.
        /// </summary>
        private string _optimal;

        /// <summary>
        /// Description of what would characterize an optimal value.
        /// </summary>
        public string Optimal
        {
            get => _optimal;
            set => _optimal = value;
        }

        /// <summary>
        /// Private backing for <c>NeedsAttention</c> property.
        /// </summary>
        private string _needsAttention;

        /// <summary>
        /// Description of what would characterize a value that needs attention.
        /// </summary>
        public string NeedsAttention
        {
            get => _needsAttention;
            set => _needsAttention = value;
        }

        /// <summary>
        /// Private backing for <c>SeriousIssue</c> property.
        /// </summary>
        private string _seriousIssue;

        /// <summary>
        /// Description of what would characterize a value that indicates a serious issue.
        /// </summary>
        public string SeriousIssue
        {
            get => _seriousIssue;
            set => _seriousIssue = value;
        }

        #endregion Property Definitions

        /// <summary>
        /// Public constructor. Sets all private strings to the empty string.
        /// </summary>
        public GuidelineSet()
        {
            _optimal = string.Empty;
            _needsAttention = string.Empty;
            _seriousIssue = string.Empty;
        }
    }
}
