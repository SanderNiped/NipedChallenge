using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MedicalEvaluator.Models
{
    namespace MedicalEvaluator.Models
    {
        public sealed class MedicalData
        {
            public Bloodwork Bloodwork { get; init; } = default!;
            public Questionnaire Questionnaire { get; init; } = default!;
        }

        public sealed class Bloodwork
        {
            public Cholesterol Cholesterol { get; init; } = default!;
            public int BloodSugar { get; init; }
            public BloodPressure BloodPressure { get; init; } = default!;
        }

        public sealed class Cholesterol
        {
            public int Total { get; init; }
            public int Hdl { get; init; }
            public int Ldl { get; init; }
        }

        public sealed class BloodPressure
        {
            public int Systolic { get; init; }
            public int Diastolic { get; init; }
        }

        public sealed class Questionnaire
        {
            public int ExerciseWeeklyMinutes { get; init; }
            public string SleepQuality { get; init; } = "";
            public string StressLevels { get; init; } = "";
            public string DietQuality { get; init; } = "";
        }
    }

}
