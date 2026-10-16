using AxCrypt.Api.Model.MFA;
using AxCrypt.Core.Crypto;
using Newtonsoft.Json;
using NUnit.Framework;
using System.Text;

namespace AxCrypt.Core.Test
{
    [TestFixture]
    public class TestTransientProtectedData
    {
        private static readonly byte[] _key = Encoding.UTF8.GetBytes("transient-protected-data-test-ky");

        [SetUp]
        public void Setup()
        {
            SetupAssembly.AssemblySetup();
        }

        [TearDown]
        public void Teardown()
        {
            SetupAssembly.AssemblyTeardown();
        }

        [TestCase("passphrase")]
        [TestCase("lösenord-€-密码")]
        public void KeyedStringRoundTripsUnchanged(string value)
        {
            TransientProtectedData protectedData = new TransientProtectedData(null);
            byte[] protectedBytes = protectedData.Protect(value, _key);

            bool unprotected = protectedData.TryUnprotect(protectedBytes, _key, out string roundTrip);

            Assert.That(unprotected, Is.True);
            Assert.That(roundTrip, Is.EqualTo(value));
        }

        [TestCase("passphrase")]
        [TestCase("lösenord-€-密码")]
        public void UnkeyedStringRoundTripsUnchanged(string value)
        {
            TransientProtectedData protectedData = new TransientProtectedData(_key);
            byte[] protectedBytes = protectedData.Protect(value);

            bool unprotected = protectedData.TryUnprotect(protectedBytes, out string roundTrip);

            Assert.That(unprotected, Is.True);
            Assert.That(roundTrip, Is.EqualTo(value));
        }

        [Test]
        public void MultiFactorStatusWithoutRememberUntilDeserializes()
        {
            MultiFactorAuthApiModel model = JsonConvert.DeserializeObject<MultiFactorAuthApiModel>("{\"rememberuntil\":null}")!;

            Assert.That(model.RememberUntil, Is.EqualTo(default(DateTime)), "a null from the server is ignored instead of failing the MFA status");
        }
    }
}
