namespace NipedChallenge
{
    /// <summary>
    /// For Deserializing json.
    /// </summary>
    internal class GuidelinesWrapper
    {
        public MedicalGuidelines guidelines { get; set; }

        public GuidelinesWrapper()
        {
            guidelines = new MedicalGuidelines();
        }
    }
}
