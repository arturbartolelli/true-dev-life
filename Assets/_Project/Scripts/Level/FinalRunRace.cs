namespace TrueDevLife.Level
{
    public enum Ending { None, Office, Farm }

    // The first portal entered fixes the ending, even if multiple contacts arrive in the same frame.
    public sealed class FinalRunRace
    {
        public Ending Result { get; private set; }

        public bool Choose(Ending ending)
        {
            if (Result != Ending.None || (ending != Ending.Office && ending != Ending.Farm))
                return false;

            Result = ending;
            return true;
        }
    }
}
