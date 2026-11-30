using System.Collections.Generic;
using NUnit.Framework;
using TrueDevLife.Core;

namespace TrueDevLife.Tests
{
    public class RestartMessageTests
    {
        [Test]
        public void EachDeathCauseHasItsOwnMessage()
        {
            var seen = new HashSet<string>();
            foreach (DeathCause cause in System.Enum.GetValues(typeof(DeathCause)))
            {
                var (title, message) = RestartMessages.For(RestartReason.Damage, cause);
                Assert.IsNotEmpty(title, cause.ToString());
                Assert.IsTrue(seen.Add(message), "mensagem repetida para " + cause);
            }
        }

        [Test]
        public void CauseMessagesMatchTheTheme()
        {
            StringAssert.Contains("fiação", RestartMessages.For(RestartReason.Damage, DeathCause.ElectricCable).message);
            StringAssert.Contains("vãos", RestartMessages.For(RestartReason.Damage, DeathCause.Fall).message);
            StringAssert.Contains("laços infinitos", RestartMessages.For(RestartReason.Damage, DeathCause.InfiniteLoop).message);
            StringAssert.Contains("bug", RestartMessages.For(RestartReason.Damage, DeathCause.SyntaxBug).message);
        }

        [Test]
        public void TimeoutAndManualIgnoreTheCause()
        {
            Assert.AreEqual("TIMEOUT ERROR", RestartMessages.For(RestartReason.Timeout, DeathCause.Fall).title);
            Assert.AreEqual("RECOMPILANDO...", RestartMessages.For(RestartReason.Manual, DeathCause.SyntaxBug).title);
        }
    }
}
