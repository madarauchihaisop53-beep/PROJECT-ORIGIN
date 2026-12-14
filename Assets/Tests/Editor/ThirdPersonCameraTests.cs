using NUnit.Framework;
using ProjectOrigin.Player;

namespace ProjectOrigin.Tests
{
    public sealed class ThirdPersonCameraTests
    {
        [Test]
        public void UpwardSwipeDecreasesEulerPitchAndLooksUp()
        {
            var pitch = ThirdPersonCamera.CalculatePitchFromSwipe(13f, 0.1f, 180f);
            Assert.That(pitch, Is.EqualTo(-5f).Within(0.001f));
            Assert.That(pitch, Is.LessThan(13f));
        }

        [Test]
        public void SwipePitchIsClampedAtBothLimits()
        {
            Assert.That(ThirdPersonCamera.CalculatePitchFromSwipe(0f, 2f, 180f), Is.EqualTo(-8f));
            Assert.That(ThirdPersonCamera.CalculatePitchFromSwipe(0f, -2f, 180f), Is.EqualTo(58f));
        }
    }
}
