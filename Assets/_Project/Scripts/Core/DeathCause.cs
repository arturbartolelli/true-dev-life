namespace TrueDevLife.Core
{
    /// <summary>O que matou o jogador; decide o texto da tela de reinício.</summary>
    public enum DeathCause { Generic, SyntaxBug, InfiniteLoop, NullPointer, ElectricCable, Fall }

    /// <summary>Título e mensagem da tela de reinício para cada motivo e causa. Lógica pura, para os testes.</summary>
    public static class RestartMessages
    {
        public static (string title, string message) For(RestartReason reason, DeathCause cause = DeathCause.Generic)
        {
            if (reason == RestartReason.Timeout) return ("TIMEOUT ERROR", "O prazo venceu. O café não fez milagre.");
            if (reason == RestartReason.Manual) return ("RECOMPILANDO...", "Limpando o console e organizando as ideias.");
            if (reason == RestartReason.Undecided) return ("DEADLOCK", "Travou entre a carteira e... nada. O tempo acabou: corre de novo!");
            return cause switch
            {
                DeathCause.SyntaxBug => ("RUNTIME ERROR", "O desenvolvedor encontrou um bug... e o bug ganhou."),
                DeathCause.InfiniteLoop => ("INFINITE LOOP", "Cuidado com os laços infinitos, hein! Esse while True não perdoa."),
                DeathCause.NullPointer => ("NULL POINTER", "Você acessou algo que nem existia. Confere o None antes!"),
                DeathCause.ElectricCable => ("CURTO-CIRCUITO", "Cuidado com a fiação! Cabo desencapado não é feature."),
                DeathCause.Fall => ("INDEX OUT OF RANGE", "Cuidado com os vãos no código! Você caiu pra fora da lista."),
                _ => ("RUNTIME ERROR", "Exceção não tratada: desenvolvedor encontrou um bug.")
            };
        }
    }
}
