using Legado.Client.Logic.Input;

namespace Legado.Client.Logic.Tests
{
    public class MovementMapperTests
    {
        // w, s, a, d, q, e, space, left, right -> forward, strafe, turn, jump
        [Theory]
        [InlineData(false, false, false, false, false, false, false, false, false, 0.0, 0.0, 0.0, false)]
        [InlineData(true, false, false, false, false, false, false, false, false, 1.0, 0.0, 0.0, false)]
        [InlineData(false, true, false, false, false, false, false, false, false, -1.0, 0.0, 0.0, false)]
        [InlineData(true, true, false, false, false, false, false, false, false, 0.0, 0.0, 0.0, false)]
        [InlineData(false, false, true, false, false, false, false, false, false, 0.0, 0.0, -1.0, false)]
        [InlineData(false, false, false, true, false, false, false, false, false, 0.0, 0.0, 1.0, false)]
        [InlineData(false, false, true, true, false, false, false, false, false, 0.0, 0.0, 0.0, false)]
        [InlineData(false, false, true, false, false, false, false, false, true, 0.0, -1.0, 0.0, false)]
        [InlineData(false, false, false, true, false, false, false, false, true, 0.0, 1.0, 0.0, false)]
        [InlineData(false, false, true, true, false, false, false, false, true, 0.0, 0.0, 0.0, false)]
        [InlineData(false, false, true, false, false, false, false, true, false, 0.0, 0.0, -1.0, false)]
        [InlineData(false, false, false, false, true, false, false, false, false, 0.0, -1.0, 0.0, false)]
        [InlineData(false, false, false, false, false, true, false, false, false, 0.0, 1.0, 0.0, false)]
        [InlineData(false, false, false, false, true, true, false, false, false, 0.0, 0.0, 0.0, false)]
        [InlineData(false, false, false, false, true, false, false, false, true, 0.0, -1.0, 0.0, false)]
        [InlineData(false, false, true, false, true, false, false, false, true, 0.0, -1.0, 0.0, false)]
        [InlineData(false, false, true, false, false, true, false, false, true, 0.0, 0.0, 0.0, false)]
        [InlineData(false, false, false, true, false, true, false, false, true, 0.0, 1.0, 0.0, false)]
        [InlineData(false, false, false, false, false, false, false, true, true, 1.0, 0.0, 0.0, false)]
        [InlineData(false, false, false, false, false, false, false, true, false, 0.0, 0.0, 0.0, false)]
        [InlineData(false, false, false, false, false, false, false, false, true, 0.0, 0.0, 0.0, false)]
        [InlineData(false, true, false, false, false, false, false, true, true, 0.0, 0.0, 0.0, false)]
        [InlineData(true, true, false, false, false, false, false, true, true, 0.0, 0.0, 0.0, false)]
        [InlineData(true, false, false, false, false, false, false, true, true, 1.0, 0.0, 0.0, false)]
        [InlineData(false, false, false, false, false, false, true, false, false, 0.0, 0.0, 0.0, true)]
        [InlineData(true, false, false, true, false, false, true, false, false, 1.0, 0.0, 1.0, true)]
        public void Map_table(bool w, bool s, bool a, bool d, bool q, bool e, bool space, bool left, bool right,
            double forward, double strafe, double turn, bool jump)
        {
            var m = MovementMapper.Map(w, s, a, d, q, e, space, left, right);
            Assert.Equal(forward, m.Forward);
            Assert.Equal(strafe, m.Strafe);
            Assert.Equal(turn, m.Turn);
            Assert.Equal(jump, m.Jump);
        }

        [Fact]
        public void Strafe_is_clamped_when_keys_add_up()
        {
            // A (lateral con botón derecho) + Q: ambos -1, el resultado se limita a -1.
            var m = MovementMapper.Map(false, false, true, false, true, false, false, false, true);
            Assert.Equal(-1.0, m.Strafe);
        }
    }
}
