using AxCrypt.Abstractions;
using AxCrypt.Core.Header;
using AxCrypt.Core.Secrets;
using Microsoft.AspNetCore.DataProtection;
using Moq;
using NUnit.Framework;
using System;
using System.Linq;
using System.Security.Cryptography;
using System.Text;

namespace AxCrypt.Core.Test
{
    [TestFixture]
    public class TestDataProtectionProtectedData
    {
        private static readonly byte[] _dpapiBlob = Convert.FromBase64String("AQAAANCMnd8BFdERjHoAwE/Cl+sBAAAAAAAAAAAAAAAAAAAAAAAAAA==");

        private Mock<IReport> _report = null!;

        [SetUp]
        public void Setup()
        {
            SetupAssembly.AssemblySetup();
            _report = new Mock<IReport>();
            TypeMap.Register.Singleton<IReport>(() => _report.Object);
        }

        [TearDown]
        public void Teardown()
        {
            SetupAssembly.AssemblyTeardown();
        }

        [Test]
        public void ProtectThenUnprotectReturnsTheOriginalBytes()
        {
            DataProtectionProtectedData protectedData = new DataProtectionProtectedData(new EphemeralDataProtectionProvider());
            byte[] plain = Encoding.UTF8.GetBytes("-----BEGIN RSA PRIVATE KEY-----");

            byte[] roundTrip = protectedData.Unprotect(protectedData.Protect(plain));

            Assert.That(roundTrip, Is.EqualTo(plain));
        }

        [Test]
        public void EntropyMustMatchToUnprotect()
        {
            DataProtectionProtectedData protectedData = new DataProtectionProtectedData(new EphemeralDataProtectionProvider());
            byte[] plain = Encoding.UTF8.GetBytes("value");
            byte[] protectedBytes = protectedData.Protect(plain, new byte[] { 1, 2, 3 });

            Assert.That(protectedData.Unprotect(protectedBytes, new byte[] { 1, 2, 3 }), Is.EqualTo(plain));
            Assert.That(protectedData.Unprotect(protectedBytes, new byte[] { 4, 5, 6 }), Is.Null);
            Assert.That(protectedData.Unprotect(protectedBytes), Is.Null);
        }

        [Test]
        public void AxCryptEncryptedDataIsNotMachineProtected()
        {
            DataProtectionProtectedData protectedData = new DataProtectionProtectedData(new EphemeralDataProtectionProvider());
            byte[] axCryptData = AxCrypt1Guid.GetBytes().Concat(new byte[] { 1, 2, 3 }).ToArray();

            Assert.That(protectedData.Unprotect(axCryptData), Is.Null);
            _report.Verify(report => report.Exception(It.IsAny<Exception>()), Times.Never);
        }

        [Test]
        public void UnmigratedDpapiDataReturnsNullWithoutReporting()
        {
            DataProtectionProtectedData protectedData = new DataProtectionProtectedData(new EphemeralDataProtectionProvider());

            Assert.That(protectedData.Unprotect(_dpapiBlob), Is.Null);
            _report.Verify(report => report.Exception(It.IsAny<Exception>()), Times.Never);
        }

        [Test]
        public void DataFromAnotherKeyRingReturnsNullAndIsReported()
        {
            byte[] protectedElsewhere = new DataProtectionProtectedData(new EphemeralDataProtectionProvider()).Protect(new byte[] { 1, 2, 3 });
            DataProtectionProtectedData protectedData = new DataProtectionProtectedData(new EphemeralDataProtectionProvider());

            Assert.That(protectedData.Unprotect(protectedElsewhere), Is.Null);
            _report.Verify(report => report.Exception(It.IsAny<CryptographicException>()), Times.Once);
        }

        [TestCase("AQAAANCMnd8BFdERjHoAwE/Cl+sBAAAAAAAAAAAAAAAAAAAAAAAAAA==", ExpectedResult = true)]
        [TestCase("AQAAANCMnd8BFdERjHoAwE/Cl+s=", ExpectedResult = true)]
        [TestCase("AQAAANCMnd8BFdERjHoAwE8=", ExpectedResult = false)]
        [TestCase("CfDJ8AAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAA", ExpectedResult = false)]
        [TestCase("not base64!", ExpectedResult = false)]
        [TestCase("", ExpectedResult = false)]
        [TestCase(null, ExpectedResult = false)]
        public bool IsWindowsDpapiBlobRecognisesTheDpapiHeader(string? base64)
        {
            return DataProtectionProtectedData.IsWindowsDpapiBlob(base64!);
        }
    }
}
