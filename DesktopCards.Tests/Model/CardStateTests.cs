// Copyright © John Gietzen. All Rights Reserved. This source is subject to the MIT license. Please see license.md for more information.

namespace DesktopCards.Tests.Model
{
    using DesktopCards.Model;
    using NUnit.Framework;

    [TestFixture]
    public class CardStateTests
    {
        [Test]
        public void Who_When_What()
        {
            var subject = new CardState();
            Assert.That(subject, Is.Not.Null);
        }
    }
}
