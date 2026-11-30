using Legado.Client.Logic.Hud;

namespace Legado.Client.Logic.Tests
{
    public class HudFormatTests
    {
        [Theory]
        [InlineData(0.0, "")]
        [InlineData(-3.0, "")]
        [InlineData(1.2, "1.2")]
        [InlineData(1.25, "1.3")]
        [InlineData(0.04, "0.0")]
        [InlineData(2.0, "2")]
        [InlineData(5.01, "6")]
        [InlineData(6.0, "6")]
        [InlineData(5.5, "6")]
        public void Cooldown(double remaining, string expected)
        {
            Assert.Equal(expected, HudFormat.Cooldown(remaining));
        }

        [Fact]
        public void Cooldown_ignores_current_culture()
        {
            var prev = System.Globalization.CultureInfo.CurrentCulture;
            try
            {
                System.Globalization.CultureInfo.CurrentCulture = new System.Globalization.CultureInfo("es-ES");
                Assert.Equal("1.2", HudFormat.Cooldown(1.2));
            }
            finally { System.Globalization.CultureInfo.CurrentCulture = prev; }
        }

        [Fact]
        public void Health()
        {
            Assert.Equal("350 / 500", HudFormat.Health(350, 500));
            Assert.Equal("0 / 500", HudFormat.Health(0, 500));
        }
    }
}
