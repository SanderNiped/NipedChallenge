using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NipedChallenge
{
    /// <summary>
    /// This is a set of guidelines for Blood Pressure. For each <c>GuidelineRange</c>, has a 
    /// value for systolic and diastolic blood pressure.
    /// </summary>
    public class BloodPressureGuidelineSet
    {
        #region Property Definitions

        /// <summary>
        /// Private backing for <c>Optimal</c> property.
        /// </summary>
        private BloodPressureSet _optimal;

        /// <summary>
        /// Guidelines for optimal blood pressure.
        /// </summary>
        public BloodPressureSet Optimal
        {
            get => _optimal;
            set => _optimal = value;
        }

        /// <summary>
        /// Private backing for <c>NeedsAttention</c> property.
        /// </summary>
        private BloodPressureSet _needsAttention;

        /// <summary>
        /// Guidelines for blood pressure that needs attention.
        /// </summary>
        public BloodPressureSet NeedsAttention
        {
            get => _needsAttention;
            set => _needsAttention = value;
        }

        /// <summary>
        /// Private backing for <c>SeriousIssue</c> property.
        /// </summary>
        private BloodPressureSet _seriousIssue;

        /// <summary>
        /// Guidelines for blood pressure that indicates a serious
        /// issue.
        /// </summary>
        public BloodPressureSet SeriousIssue
        {
            get => _seriousIssue;
            set => _seriousIssue = value;
        }

        #endregion Property Definitions

        /// <summary>
        /// Constructor. Initializes all properties to new <c>BloodPressureSet</c>s.
        /// </summary>
        public BloodPressureGuidelineSet()
        {
            _optimal = new BloodPressureSet();
            _needsAttention = new BloodPressureSet();
            _seriousIssue = new BloodPressureSet();
        }
    }
}
