using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NipedChallenge
{
    /// <summary>
    /// Contains all the data for a single report about what Guideline range each value or
    /// set of values falls into.
    /// </summary>
    public class Report
    {
        #region Property Definitions

        /// <summary>
        /// Private backing for <c>TotalCholesterolDesc</c> property.
        /// </summary>
        private readonly GuidelinesRanges _totalCholesterolDesc;

        /// <summary>
        /// Description of the total cholesterol level for the <c>Report</c>.
        /// </summary>
        internal GuidelinesRanges TotalCholesterolDesc
        {
            get => _totalCholesterolDesc;
        }

        /// <summary>
        /// Private backing for <c>HDLCholesterolDesc</c> property.
        /// </summary>
        private readonly GuidelinesRanges _hdlCholesterolDesc;

        /// <summary>
        /// Description of the HDL cholesterol level for the <c>Report</c>.
        /// </summary>
        internal GuidelinesRanges HDLCholesterolDesc
        {
            get => _hdlCholesterolDesc;
        }

        /// <summary>
        /// Private backing for <c>LDLCholesterolDesc</c> property.
        /// </summary>
        private readonly GuidelinesRanges _ldlCholesterolDesc;

        /// <summary>
        /// Description of the LDL cholesterol level for the <c>Report</c>.
        /// </summary>
        internal GuidelinesRanges LDLCholesterolDesc
        {
            get => _ldlCholesterolDesc;
        }

        /// <summary>
        /// Private backing for <c>BloodSugarDesc</c> property.
        /// </summary>
        private readonly GuidelinesRanges _bloodSugarDesc;

        /// <summary>
        /// Description of the blood sugar level for the <c>Report</c>.
        /// </summary>
        internal GuidelinesRanges BloodSugarDesc
        {
            get => _bloodSugarDesc;
        }

        /// <summary>
        /// Private backing for <c>BloodPressureDesc</c> property.
        /// </summary>
        private readonly GuidelinesRanges _bloodPressureDesc;

        /// <summary>
        /// Description of the blood pressure for the <c>Report</c>.
        /// </summary>
        internal GuidelinesRanges BloodPressureDesc
        {
            get => _bloodPressureDesc;
        }

        /// <summary>
        /// Private backing for the <c>ExerciseWeeklyMinutesDesc</c> property.
        /// </summary>
        private readonly GuidelinesRanges _exerciseWeeklyMinutesDesc;

        /// <summary>
        /// Description of the exercise level for the <c>Report</c>.
        /// </summary>
        internal GuidelinesRanges ExerciseWeeklyMinutesDesc
        {
            get => _exerciseWeeklyMinutesDesc;
        }

        /// <summary>
        /// Private backing for the <c>SleepQualityDesc</c> property.
        /// </summary>
        private readonly GuidelinesRanges _sleepQualityDesc;

        /// <summary>
        /// Description of the sleep quality for the <c>Report</c>.
        /// </summary>
        internal GuidelinesRanges SleepQualityDesc
        {
            get => _sleepQualityDesc;
        }

        /// <summary>
        /// Private backing for the <c>StressLevelDesc</c> property.
        /// </summary>
        private readonly GuidelinesRanges _stressLevelDesc;

        /// <summary>
        /// Description of the stress level for the <c>Report</c>.
        /// </summary>
        internal GuidelinesRanges StressLevelDesc
        {
            get => _stressLevelDesc;
        }

        /// <summary>
        /// Private backing for the <c>DietQualityDesc</c> property.
        /// </summary>
        private readonly GuidelinesRanges _dietQualityDesc;

        /// <summary>
        /// Description of the diet quality for the <c>Report</c>.
        /// </summary>
        internal GuidelinesRanges DietQualityDesc
        {
            get => _dietQualityDesc;
        }

        #endregion Property Definitions

        /// <summary>
        /// Constructor for a report for a <c>Client</c> with <c>CurrentBloodWork</c> property <paramref name="bloodWork"/> 
        /// and <c>CurrentQuestionnaire</c> property <paramref name="questionnaire"/>. Whole <c>Client</c> object is not needed, 
        /// only its <c>CurrentBloodWork</c> and <c>CurrentQuestionnaire</c> properties.
        /// </summary>
        /// <param name="bloodWork"><c>BloodWork?</c> to generate a report for</param>
        /// <param name="questionnaire"><c>Questionnaire?</c> to generate a report for</param>
        /// <param name="medicalGuidelines"><c>MedicalGuidelines</c> for creating the report</param>
        internal Report(BloodWorkRecord? bloodWork, QuestionnaireRecord? questionnaire, MedicalGuidelines medicalGuidelines)
        {
            _totalCholesterolDesc = medicalGuidelines.TotalCholesterolRange(bloodWork!.Cholesterol!.Total);
            _hdlCholesterolDesc = medicalGuidelines.HDLCholesterolRange(bloodWork!.Cholesterol!.HDL);
            _ldlCholesterolDesc = medicalGuidelines.LDLCholesterolRange(bloodWork!.Cholesterol!.LDL);
            _bloodSugarDesc = medicalGuidelines.BloodSugarRange((int)bloodWork!.BloodSugar!);
            _bloodPressureDesc = medicalGuidelines.BloodPressureRange(bloodWork.BloodPressure!.Systolic, bloodWork.BloodPressure.Diastolic);
            _exerciseWeeklyMinutesDesc = medicalGuidelines.ExerciseRange(questionnaire!.ExerciseWeeklyMinutes);
            _sleepQualityDesc = medicalGuidelines.SleepRange(questionnaire!.SleepQuality);
            _stressLevelDesc = medicalGuidelines.StressRange(questionnaire.StressLevels);
            _dietQualityDesc = medicalGuidelines.DietRange(questionnaire.DietQuality);
        }
    }
}
