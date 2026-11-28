using System.Globalization;
using System.Threading;
using NUnit.Framework;

namespace ITKamianets.Engine.UI.Tests
{
    public class UiTests
    {
        [TestCase(0f, "0:00.0")]
        [TestCase(5.25f, "0:05.3")]
        [TestCase(59.96f, "1:00.0")]
        [TestCase(61.04f, "1:01.0")]
        [TestCase(3599.99f, "60:00.0")]
        [TestCase(-3f, "0:00.0")]
        public void Times_are_rounded_once(float seconds, string expected)
        {
            Assert.AreEqual(expected, UiBuilder.FormatTime(seconds));
        }

        [Test]
        public void Times_look_the_same_in_every_language()
        {
            var culture = Thread.CurrentThread.CurrentCulture;
            try
            {
                Thread.CurrentThread.CurrentCulture = CultureInfo.GetCultureInfo("uk-UA");
                Assert.AreEqual("1:05.5", UiBuilder.FormatTime(65.5f));
            }
            finally
            {
                Thread.CurrentThread.CurrentCulture = culture;
            }
        }

        [Test]
        public void The_circle_sprite_is_made_once()
        {
            Assert.AreSame(UiShapes.Circle(true), UiShapes.Circle(true));
            Assert.AreNotSame(UiShapes.Circle(true), UiShapes.Circle(false));
        }
    }
}
