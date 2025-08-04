namespace NipedChallenge
{
    /// <summary>
    /// Enum representing the ranges that guidelines can fall into
    /// </summary>
    internal enum GuidelinesRanges
    {
        Optimal = 0,
        NeedsAttention = 1,
        SeriousIssue = 2
    }
    public class MedicalGuidelines
    {
        #region Property Definitions

        /// <summary>
        /// Private backing for <c>Cholesterol</c> property.
        /// </summary>
        private CholesterolGuidelineSet _cholesterol;

        /// <summary>
        /// Cholesterol guidelines.
        /// </summary>
        public CholesterolGuidelineSet Cholesterol
        {
            get => _cholesterol;
            set => _cholesterol = value;
        }

        /// <summary>
        /// Private backing for <c>BloodSugar</c> property.
        /// </summary>
        private GuidelineSet _bloodSugar;

        /// <summary>
        /// Blood sugar guidelines.
        /// </summary>
        public GuidelineSet BloodSugar
        {
            get => _bloodSugar;
            set => _bloodSugar = value;
        }

        /// <summary>
        /// Private backing for <c>BloodPressure</c> property.
        /// </summary>
        private BloodPressureGuidelineSet _bloodPressure;

        /// <summary>
        /// Blood pressure guidelines.
        /// </summary>
        public BloodPressureGuidelineSet BloodPressure
        {
            get => _bloodPressure;
            set => _bloodPressure = value;
        }

        /// <summary>
        /// Private backing for <c>ExerciseWeeklyMinutes</c> property.
        /// </summary>
        private GuidelineSet _exerciseWeeklyMinutes;

        /// <summary>
        /// Exercise guidelines.
        /// </summary>
        public GuidelineSet ExerciseWeeklyMinutes
        {
            get => _exerciseWeeklyMinutes;
            set => _exerciseWeeklyMinutes = value;
        }

        /// <summary>
        /// Private backing for <c>SleepQuality</c> property.
        /// </summary>
        private GuidelineSet _sleepQuality;

        /// <summary>
        /// Sleep quality guidelines.
        /// </summary>
        public GuidelineSet SleepQuality
        {
            get => _sleepQuality;
            set => _sleepQuality = value;
        }

        /// <summary>
        /// Private backing for <c>StressLevels</c> property.
        /// </summary>
        private GuidelineSet _stressLevels;

        /// <summary>
        /// Stress levels guidelines.
        /// </summary>
        public GuidelineSet StressLevels
        {
            get => _stressLevels;
            set => _stressLevels = value;
        }

        /// <summary>
        /// Private backing for <c>DietQuality</c> property.
        /// </summary>
        private GuidelineSet _dietQuality;

        /// <summary>
        /// Diet quality guidelines.
        /// </summary>
        public GuidelineSet DietQuality
        {
            get => _dietQuality;
            set => _dietQuality = value;
        }

        #endregion Property Definitions

        /// <summary>
        /// Constructor. Initializes all properties.
        /// </summary>
        public MedicalGuidelines()
        {
            _cholesterol = new();
            _bloodPressure = new();
            _exerciseWeeklyMinutes = new();
            _sleepQuality = new();
            _dietQuality = new();
            _bloodSugar = new();
            _stressLevels = new();
        }

        /// <summary>
        /// Returns the <c>GuidelinesRanges</c> describing the total cholesterol level <paramref name="totalCholesterol"/>.
        /// </summary>
        /// <param name="totalCholesterol">Total cholesterol value to check</param>
        /// <returns><c>GuidelinesRanges</c> for the total cholesterol level</returns>
        internal GuidelinesRanges TotalCholesterolRange(int totalCholesterol)
        {
            return NumValueRange(totalCholesterol, Cholesterol.Total);
        }

        /// <summary>
        /// Returns the <c>GuidelinesRanges</c> describing the HDL cholesterol level <paramref name="hDLCholesterol"/>.
        /// </summary>
        /// <param name="hDLCholesterol">HDL cholesterol level to check</param>
        /// <returns><c>GuidelinesRanges</c> for the HDL cholesterol level</returns>
        internal GuidelinesRanges HDLCholesterolRange(int hDLCholesterol)
        {
            return NumValueRange(hDLCholesterol, Cholesterol.HDL);
        }

        /// <summary>
        /// Returns the <c>GuidelinesRanges</c> describing the LDL cholesterol level <paramref name="lDLCholesterol"/>.
        /// </summary>
        /// <param name="lDLCholesterol">LDL cholesterol level to check</param>
        /// <returns><c>GuidelinesRanges</c> for the LDL cholesterol level</returns>
        internal GuidelinesRanges LDLCholesterolRange(int lDLCholesterol)
        {
            return NumValueRange(lDLCholesterol, Cholesterol.LDL);
        }

        /// <summary>
        /// Returns the <c>GuidelinesRanges</c> describing the Blood Sugar level <paramref name="bloodSugar"/>.
        /// </summary>
        /// <param name="bloodSugar">Blood sugar level to check</param>
        /// <returns><c>GuidelinesRanges</c> for the blood sugar level</returns>
        internal GuidelinesRanges BloodSugarRange(int bloodSugar)
        {
            return NumValueRange(bloodSugar, BloodSugar);
        }

        /// <summary>
        /// Returns the <c>GuidelinesRanges</c> describing the blood pressure with systolic pressure <paramref name="systolic"/> 
        /// and diastolic pressure <paramref name="diastolic"/>.
        /// </summary>
        /// <param name="systolic">systolic blood pressure to check</param>
        /// <param name="diastolic">diastolic blood pressure to check</param>
        /// <returns><c>GuidelinesRanges</c> for the blood pressure</returns>
        internal GuidelinesRanges BloodPressureRange(int systolic, int diastolic)
        {
            return BloodPressureValueRange(systolic, diastolic, BloodPressure);
        }

        /// <summary>
        /// Returns the <c>GuidelinesRanges</c> describing the weekly amount of exercise <paramref name="exerciseWeekly"/>.
        /// </summary>
        /// <param name="exerciseWeekly">weekly amount of exercise to check</param>
        /// <returns><c>GuidelinesRanges</c> for the exercise amount</returns>
        internal GuidelinesRanges ExerciseRange(int exerciseWeekly)
        {
            return NumValueRange(exerciseWeekly, ExerciseWeeklyMinutes);
        }

        /// <summary>
        /// Returns the <c>GuidelinesRanges</c> describing the sleep quality.
        /// </summary>
        /// <param name="sleepDesc">description of sleep quality</param>
        /// <returns><c>GuidelinesRanges</c> for the sleep quality</returns>
        internal GuidelinesRanges SleepRange(string sleepDesc)
        {
            return SleepQualityRange(sleepDesc, SleepQuality);
        }

        /// <summary>
        /// Returns the <c>GuidelinesRanges</c> describing the stress level <paramref name="stressDesc"/>.
        /// </summary>
        /// <param name="stressDesc">self-reported amount of stress</param>
        /// <returns><c>GuidelinesRanges</c> for the stress levels</returns>
        internal GuidelinesRanges StressRange(string stressDesc)
        {
            return StringValueRange(stressDesc, StressLevels);
        }

        /// <summary>
        /// Returns the <c>GuidelinesRanges</c> describing the diet quality <paramref name="dietDesc"/>.
        /// </summary>
        /// <param name="dietDesc">description of diet quality</param>
        /// <returns><c>GuidelinesRanges</c> for the diet quality</returns>
        internal GuidelinesRanges DietRange(string dietDesc)
        {
            return StringValueRange(dietDesc, DietQuality);
        }

        /// <summary>
        /// Static method that consumes an <c>float <paramref name="value"/></c> and the guidelines for that
        /// value, <paramref name="guidelines"/>. Returns the <c>GuidelinesRanges</c> value of the range the value should be in.
        /// </summary>
        /// <param name="value"><c>float</c> value to find a <c>GuidelinesRanges</c> for</param>
        /// <param name="guidelines">the guidelines string array for the value</param>
        /// <returns><c>GuidelinesRanges</c> describing the value</returns>
        private static GuidelinesRanges NumValueRange(float value, GuidelineSet guidelines)
        {
            // First, look at optimal range. It will start with a comparison (<, >=, etc) or the first number in a range.
            if (guidelines.Optimal.Length > 0)
            {
                if (guidelines.Optimal.StartsWith('<') || guidelines.Optimal.StartsWith('>'))
                {
                    // Optimal range starts with a comparison, see what it is
                    if (guidelines.Optimal.StartsWith("<="))
                    {
                        // Get num that value should be <=, see if value is in the optimal range
                        if (float.TryParse(guidelines.Optimal.AsSpan(2), out float comparisonVal))
                        {
                            if (value <= comparisonVal)
                            {
                                return GuidelinesRanges.Optimal;
                            }
                        }
                    }
                    else if (guidelines.Optimal.StartsWith('<'))
                    {
                        // Get num that value should be <, see if value is in the optimal range
                        if (float.TryParse(guidelines.Optimal.AsSpan(1), out float comparisonVal))
                        {
                            if (value > comparisonVal)
                            {
                                return GuidelinesRanges.Optimal;
                            }
                        }
                    }
                    else if (guidelines.Optimal.StartsWith(">="))
                    {
                        // Get num that value should be >=, see if value is in the optimal range
                        if (float.TryParse(guidelines.Optimal.AsSpan(2), out float comparisonVal))
                        {
                            if (value >= comparisonVal)
                            {
                                return GuidelinesRanges.Optimal;
                            }
                        }
                    }
                    else // guidelines[0].StartsWith(">") should be true
                    {
                        // Get num that value should be >, see if value is in the optimal range
                        if (float.TryParse(guidelines.Optimal.AsSpan(1), out float comparisonVal))
                        {
                            if (value > comparisonVal)
                            {
                                return GuidelinesRanges.Optimal;
                            }
                        }
                    }
                }
                else
                {
                    // Optimal range is a range of numbers. Look for - character in string, parse nums before and after
                    int splitIndex = guidelines.Optimal.IndexOf('-');
                    if (float.TryParse(guidelines.Optimal.AsSpan(new Range(0, splitIndex - 1)), out float lowNum) &&
                        float.TryParse(guidelines.Optimal.AsSpan(new Range(splitIndex + 1, guidelines.Optimal.Length - 1)), out float highNum))
                    {
                        // Return GuidelinesRanges.Optimal if value is in the parsed range
                        if ((lowNum <= value) && (value <= highNum))
                        {
                            return GuidelinesRanges.Optimal;
                        }
                    }
                }
            }

            // If the value was in the Optimal range, optimal range has already been returned. Control is only here
            // if the value is in the NeedsAttention or SeriousIssue range. Check NeedsAttention Next. It will be a range
            // of numbers.
            if (guidelines.NeedsAttention.Length > 0)
            {
                // Get index of the hyphen, then attempt to parse the ints before and after it.
                int splitIndex = guidelines.NeedsAttention.IndexOf('-');

                if ((splitIndex > 0) && float.TryParse(guidelines.NeedsAttention.AsSpan(new Range(0, splitIndex - 1)), out float lowNum) &&
                    float.TryParse(guidelines.NeedsAttention.AsSpan(new Range(splitIndex + 1, guidelines.NeedsAttention.Length - 1)), out float highNum))
                {
                    if ((lowNum <= value) && (value <= highNum))
                    {
                        return GuidelinesRanges.NeedsAttention;
                    }
                }
            }

            // If the value was in the Optimal or NeedsAttention range, they have already been returned. Control is only here
            // if the value is in the SeriousIssue range. Return that value.
            return GuidelinesRanges.SeriousIssue;
        }

        /// <summary>
        /// Static method that consumes the systolic and diasystolic blood pressure values <paramref name="systolic"/> and 
        /// <paramref name="diastolic"/> and returns the <c>GuidelinesRanges</c> value for the total blood pressure. Also
        /// consumes the guidelines for systolic and diastolic values <paramref name="systolicGuidelines"/> and 
        /// <paramref name="diastolicGuidelines"/> which determine what the blood pressure guidelines are.
        /// </summary>
        /// <param name="systolic">systolic blood pressure value to find a <c>GuidelinesRanges</c> for</param>
        /// <param name="diastolic">diastolic blood pressure value to find a <c>GuidelinesRanges</c> for</param>
        /// <param name="systolicGuidelines">Guidelines for systolic blood pressure</param>
        /// <param name="diastolicGuidelines">Guidelines for diastolic blood pressure</param>
        /// <returns><c>GuidelinesRanges</c> describing the blood pressure value</returns>
        private static GuidelinesRanges BloodPressureValueRange(int systolic, int diastolic, BloodPressureGuidelineSet bloodPressureGuidelines)
        {
            // Set up GuidelineSets for systolic an diastolic blood pressure
            GuidelineSet systolicGuidelines = new();
            GuidelineSet diastolicGuidelines = new();

            // Get systolic guidelines
            systolicGuidelines.Optimal = bloodPressureGuidelines.Optimal.Systolic;
            systolicGuidelines.NeedsAttention = bloodPressureGuidelines.NeedsAttention.Systolic;
            systolicGuidelines.SeriousIssue = bloodPressureGuidelines.SeriousIssue.Systolic;

            // Get diastolic guidelines
            diastolicGuidelines.Optimal = bloodPressureGuidelines.Optimal.Diastolic;
            diastolicGuidelines.NeedsAttention = bloodPressureGuidelines.NeedsAttention.Diastolic;
            diastolicGuidelines.SeriousIssue = bloodPressureGuidelines.SeriousIssue.Diastolic;

            // First, get GuidelinesRanges for systolic value.
            GuidelinesRanges systolicRange = NumValueRange(systolic, systolicGuidelines);

            // Get GuidelinesRanges for diastolic value.
            GuidelinesRanges diastolicRange = NumValueRange(diastolic, diastolicGuidelines);

            // Now return worst (max) of systolic and diastolic ranges
            return (GuidelinesRanges)Math.Max((int)systolicRange, (int)diastolicRange);

        }

        /// <summary>
        /// Static method that consumes a sleep quality description <paramref name="value"/> and sleep quality evaluation guidelines <paramref name="guidelines"/> 
        /// and returns a <c>GuidelinesRanges</c> for the sleep quality.
        /// </summary>
        /// <param name="value">sleep quality description</param>
        /// <param name="guidelines">evaluation guidelines for sleep quality</param>
        /// <returns><c>GuidelinesRanges</c> describing the sleep quality</returns>
        private static GuidelinesRanges SleepQualityRange(string value, GuidelineSet guidelines)
        {
            // sleep quality description consists of a number of hours and a quality description. Find the word
            // hour in value, Parse the number before it, description after.
            GuidelinesRanges? hoursRange = null;
            int hourIndex = value.IndexOf("hour", StringComparison.InvariantCultureIgnoreCase);
            if (hourIndex >= 0)
            {
                if (float.TryParse(value[..(hourIndex - 1)].Trim(), out float hours))
                {
                    // Got a number of hours from the value. Parse the hour ranges for the different options, 
                    // altering ranges to include non-integer values. Start with optimal range, if it is two numbers with a hyphen between
                    // them, get the first, lower number.
                    int hoursIndex = guidelines.Optimal.IndexOf("hours", StringComparison.InvariantCultureIgnoreCase);
                    if (hoursIndex >= 0)
                    {
                        string optimalHours = guidelines.Optimal[..(hoursIndex - 1)];
                        float optimalHoursStart = 0;

                        // See if the hours description for optimal sleep contains a hyphen
                        int hyphenIndex = optimalHours.IndexOf('-');
                        if (hyphenIndex > 0)
                        {
                            // It does contain a hyphen so this is a range between two numbers. That means we could end up with a gap between this
                            // range and the needs attention range. Parse the first number in the range.
                            optimalHoursStart = float.Parse(optimalHours.AsSpan(0, hyphenIndex));
                        }

                        // Start checking the NeedsAttention description. First, look for the word hours and separate the part of the string before that
                        hoursIndex = guidelines.NeedsAttention.IndexOf("hours", StringComparison.InvariantCultureIgnoreCase);
                        if (hoursIndex >= 0)
                        {
                            string needsAttentionHours = guidelines.NeedsAttention[..(hoursIndex - 1)];
                            hyphenIndex = needsAttentionHours.IndexOf('-');
                            if ((hyphenIndex > 0) && (optimalHoursStart > 0))
                            {
                                // Optimal hours is a range and so is needs Attention. Replace second number in needsAttention range
                                // with the lower end of the optimal range.
                                needsAttentionHours = string.Concat(needsAttentionHours.AsSpan(0, hyphenIndex + 1), (optimalHoursStart).ToString());
                            }

                            // Now set seriousIssueHours to the empty string to start, try to retrieve the hours description for seriousIssues.
                            string seriousIssueHours = string.Empty;
                            hoursIndex = guidelines.SeriousIssue.IndexOf("hours", StringComparison.InvariantCultureIgnoreCase);
                            if (hoursIndex >= 0)
                            {
                                seriousIssueHours = guidelines.SeriousIssue[..(hoursIndex - 1)];
                            }

                            // Have all values needed to figure out what range the value hours fall into. First, set up a 
                            // GuidelineSet for the number of hours.
                            GuidelineSet hoursGuideline = new()
                            {
                                Optimal = optimalHours,
                                NeedsAttention = needsAttentionHours,
                                SeriousIssue = seriousIssueHours
                            };

                            // Figure out what range the number of hours fall into.
                            hoursRange = NumValueRange(hours, hoursGuideline);
                        }
                    }
                }
            }

            // Now look at string description of sleep. Need to parse the strings it's looking for and see which of those strings are
            // in the sleep description. First, look for the words "or" or "with" to find the string description part after that word
            // in the sleep description string.
            int optimalStartIndex = guidelines.Optimal.IndexOf("or", StringComparison.InvariantCultureIgnoreCase);
            if (optimalStartIndex >= 0)
            {
                // Add 2 to start index so the word "or" is not included in the resulting string
                optimalStartIndex += 2;
            }
            else
            {
                optimalStartIndex = guidelines.Optimal.IndexOf("with", StringComparison.InvariantCultureIgnoreCase);
                if (optimalStartIndex >= 0)
                {
                    // Add 4 to start index so the word "with" is not included in the resulting string
                    optimalStartIndex += 4;
                }
                else
                {
                    // Didn't find a joining word so just start description at 0
                    optimalStartIndex = 0;
                }
            }

            // Now check NeedsAttention guidelines 
            int needsAttentionStartIndex = guidelines.NeedsAttention.IndexOf("or", StringComparison.InvariantCultureIgnoreCase);
            if (needsAttentionStartIndex >= 0)
            {
                // Add 2 to start index so the word "or" is not included in the resulting string
                needsAttentionStartIndex += 2;
            }
            else
            {
                needsAttentionStartIndex = guidelines.NeedsAttention.IndexOf("with", StringComparison.InvariantCultureIgnoreCase);
                if (needsAttentionStartIndex >= 0)
                {
                    // Add 4 to start index so the word "with" is not included in the resulting string
                    needsAttentionStartIndex += 4;
                }
                else
                {
                    // Didn't find a joining word so just start description at 0
                    needsAttentionStartIndex = 0;
                }
            }

            // Now check SeriousIssue guidelines
            int seriousIssueStartIndex = guidelines.SeriousIssue.IndexOf("or", StringComparison.InvariantCultureIgnoreCase);
            if (seriousIssueStartIndex >= 0)
            {
                // Add 2 to start index so the word "or" is not included in the resulting string
                seriousIssueStartIndex += 2;
            }
            else
            {
                seriousIssueStartIndex = guidelines.SeriousIssue.IndexOf("with", StringComparison.InvariantCultureIgnoreCase);
                if (seriousIssueStartIndex >= 0)
                {
                    // Add 4 to start index so the word "with" is not included in the resulting string
                    seriousIssueStartIndex += 4;
                }
                else
                {
                    // Didn't find a joining word so just start description at 0
                    seriousIssueStartIndex = 0;
                }
            }

            // Set up GuidelineSet for the sleep descriptions
            GuidelineSet descGuidelines = new()
            {
                Optimal = guidelines.Optimal[optimalStartIndex..],
                NeedsAttention = guidelines.NeedsAttention[needsAttentionStartIndex..],
                SeriousIssue = guidelines.SeriousIssue[seriousIssueStartIndex..]
            };

            // Figure out what range the sleep description falls into
            GuidelinesRanges descriptionRange = StringValueRange(value, descGuidelines);

            // Got a nullable range for the hours, a range for the description. Look at both to figure out return value
            if (hoursRange == null)
            {
                // Only have a description range so return it
                return descriptionRange;
            }

            // hoursRange is not null so return max (worst) of two range values
            return (GuidelinesRanges)Math.Max((int)hoursRange, (int)descriptionRange);
        }

        /// <summary>
        /// Static method that consumes a <c>string <paramref name="value"/></c> and the guidelines for that
        /// value, <paramref name="guidelines"/>. Returns the <c>GuidelinesRanges</c> value of the range the value should be in.
        /// </summary>
        /// <param name="value"><c>string</c> to find a <c>GuidelinesRanges</c> for</param>
        /// <param name="guidelines">the guidelines string array for the value</param>
        /// <returns><c>GuidelinesRanges</c> describing the value</returns>
        private static GuidelinesRanges StringValueRange(string value, GuidelineSet guidelines)
        {
            // Check value against optimal value
            if (value.Contains(guidelines.Optimal, StringComparison.InvariantCultureIgnoreCase))
            {
                return GuidelinesRanges.Optimal;
            }

            // Check value against needs attention value
            if (value.Contains(guidelines.NeedsAttention, StringComparison.InvariantCultureIgnoreCase))
            {
                return GuidelinesRanges.NeedsAttention;
            }

            // Didn't find either other value so return Serious Issue
            return GuidelinesRanges.SeriousIssue;
        }

        /// <summary>
        /// Inserts the MedicalGuidelines into the database.
        /// </summary>
        internal void AddToDatabase()
        {
            MainWindow.DatabaseConnection?.AddGuidelines(this);
        }
    }
}
