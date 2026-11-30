namespace TrueDevLife.Level
{
    public enum Ending
    {
        None,
        /// <summary>"O Dev": chegou à carteira de trabalho a tempo.</summary>
        Bad,
        /// <summary>"A Fazenda": o tempo acabou antes da carteira.</summary>
        Good,
    }

    /// <summary>
    /// Regra da corrida final: o que acontecer primeiro decide o final, e a decisão não muda mais.
    /// Chegar à carteira a tempo dá o final ruim; deixar o tempo acabar dá o final bom.
    /// </summary>
    public sealed class FinalRunRace
    {
        public Ending Result { get; private set; }
        public bool IsDecided => Result != Ending.None;

        /// <returns>true se este evento decidiu o final.</returns>
        public bool ReachWorkCard() => Decide(Ending.Bad);

        /// <returns>true se este evento decidiu o final.</returns>
        public bool RunOutOfTime() => Decide(Ending.Good);

        bool Decide(Ending ending)
        {
            if (IsDecided) return false;
            Result = ending;
            return true;
        }
    }
}
