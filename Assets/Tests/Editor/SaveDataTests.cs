using NUnit.Framework;
using ProjectOrigin.Persistence;

namespace ProjectOrigin.Tests
{
    public sealed class SaveDataTests
    {
        [Test]
        public void NewProfileStartsAtSchemaOneWithNoDiscoveries()
        {
            var data = new OriginSaveData();
            Assert.That(data.schemaVersion, Is.EqualTo(1));
            Assert.That(data.discoveries, Is.Not.Null);
            Assert.That(data.discoveries, Is.Empty);
        }
    }
}
