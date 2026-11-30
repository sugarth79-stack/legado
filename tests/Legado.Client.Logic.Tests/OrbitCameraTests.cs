using Legado.Client.Logic.Camera;

namespace Legado.Client.Logic.Tests
{
    public class OrbitCameraTests
    {
        [Fact]
        public void Initial_values()
        {
            var c = new OrbitCamera();
            Assert.Equal(0.0, c.Yaw);
            Assert.Equal(20.0, c.Pitch);
            Assert.Equal(8.0, c.Distance);
        }

        [Fact]
        public void Rotate_wraps_yaw_into_0_360()
        {
            var c = new OrbitCamera();
            c.Rotate(370, 0);
            Assert.Equal(10.0, c.Yaw, 1e-9);
            c.Rotate(-20, 0);
            Assert.Equal(350.0, c.Yaw, 1e-9);
            c.Rotate(-720, 0);
            Assert.Equal(350.0, c.Yaw, 1e-9);
        }

        [Fact]
        public void Rotate_clamps_pitch()
        {
            var c = new OrbitCamera();
            c.Rotate(0, 500);
            Assert.Equal(75.0, c.Pitch);
            c.Rotate(0, -500);
            Assert.Equal(-30.0, c.Pitch);
        }

        [Fact]
        public void Zoom_clamps_distance()
        {
            var c = new OrbitCamera();
            c.Zoom(-100);
            Assert.Equal(2.0, c.Distance);
            c.Zoom(100);
            Assert.Equal(20.0, c.Distance);
            c.Zoom(-5);
            Assert.Equal(15.0, c.Distance);
        }

        [Fact]
        public void Offset_yaw0_pitch0_is_behind_target()
        {
            var c = new OrbitCamera();
            c.Rotate(0, -20);
            var (x, y, z) = c.OffsetFromTarget();
            Assert.Equal(0.0, x, 1e-9);
            Assert.Equal(0.0, y, 1e-9);
            Assert.Equal(-8.0, z, 1e-9);
        }

        [Fact]
        public void Offset_yaw90_is_on_minus_x()
        {
            var c = new OrbitCamera();
            c.Rotate(90, -20);
            var (x, y, z) = c.OffsetFromTarget();
            Assert.Equal(-8.0, x, 1e-9);
            Assert.Equal(0.0, y, 1e-9);
            Assert.Equal(0.0, z, 1e-9);
        }

        [Fact]
        public void Offset_pitch_raises_camera_and_keeps_distance()
        {
            var c = new OrbitCamera();
            c.Rotate(33, 10);
            var (x, y, z) = c.OffsetFromTarget();
            Assert.Equal(8.0 * System.Math.Sin(30 * System.Math.PI / 180), y, 1e-9);
            Assert.Equal(8.0, System.Math.Sqrt(x * x + y * y + z * z), 1e-9);
        }
    }
}
