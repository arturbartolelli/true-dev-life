namespace TrueDevLife.Level
{
    public enum Ending
    {
        None,
        /// <summary>"O Dev": pegou a carteira de trabalho.</summary>
        Bad,
        /// <summary>"A Fazenda": pulou a carteira e entrou no portal da fazenda (só existe com as 5 sementes).</summary>
        Good,
    }

    /// <summary>
    /// Regra da corrida final: o primeiro destino alcançado decide o final, e a decisão não muda mais.
    /// Carteira de trabalho = final ruim; portal da fazenda (atrás da carteira) = final bom.
    /// Se o tempo acabar sem nenhum dos dois, não há final: a corrida recomeça.
    /// </summary>
    public sealed class FinalRunRace
    {
        public Ending Result { get; private set; }
        public bool IsDecided => Result != Ending.None;

        /// <returns>true se este evento decidiu o final.</returns>
        public bool ReachWorkCard() => Decide(Ending.Bad);

        /// <returns>true se este evento decidiu o final.</returns>
        public bool EnterFarmPortal() => Decide(Ending.Good);

        /// <returns>true se a corrida deve recomeçar (o tempo acabou sem nenhum final decidido).</returns>
        public bool RunOutOfTime() => !IsDecided;

        /// <summary>O portal da fazenda só aparece com todas as sementes secretas.</summary>
        public static bool FarmPortalUnlocked(int seedsFound, int seedsTotal) => seedsTotal > 0 && seedsFound >= seedsTotal;

        bool Decide(Ending ending)
        {
            if (IsDecided) return false;
            Result = ending;
            return true;
        }
    }
}
