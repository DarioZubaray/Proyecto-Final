using System;
using System.Security.Cryptography;
using System.Text;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using BLL.Helpers;
using BLL.Strategy;


namespace BLL.Tests
{
    [TestClass]
    public class StrategyTests
    {
        #region Tests BcryptPasswordStrategy
        [TestMethod]
        public void BcryptStrategy_Verify_CorrectPassword_ReturnsTrue()
        {
            var strategy = new BcryptPasswordStrategyBLL();
            string hash = strategy.Hash("password123");

            bool result = strategy.Verify("password123", hash);

            Assert.IsTrue(result);
        }

        [TestMethod]
        public void BcryptStrategy_Verify_WrongPassword_ReturnsFalse()
        {
            var strategy = new BcryptPasswordStrategyBLL();
            string hash = strategy.Hash("password123");

            bool result = strategy.Verify("wrongpassword", hash);

            Assert.IsFalse(result);
        }

        [TestMethod]
        public void BcryptStrategy_Matches_OnNull_ReturnsFalse()
        {
            var strategy = new BcryptPasswordStrategyBLL();

            Assert.IsFalse(strategy.Matches(null));
        }
        #endregion

        #region Tests LegacySha256PasswordStrategy
        [TestMethod]
        public void LegacyStrategy_Verify_CorrectPassword_ReturnsTrue()
        {
            var strategy = new LegacySha256PasswordStrategyBLL();
            string legacyHash = ComputeSHA256("password123");

            bool result = strategy.Verify("password123", legacyHash);

            Assert.IsTrue(result);
        }

        [TestMethod]
        public void LegacyStrategy_Verify_WrongPassword_ReturnsFalse()
        {
            var strategy = new LegacySha256PasswordStrategyBLL();
            string legacyHash = ComputeSHA256("password123");

            bool result = strategy.Verify("wrongpassword", legacyHash);

            Assert.IsFalse(result);
        }

        [TestMethod]
        public void LegacyStrategy_Matches_OnLegacyHash_ReturnsTrue()
        {
            var strategy = new LegacySha256PasswordStrategyBLL();
            string legacyHash = ComputeSHA256("password123");

            Assert.IsTrue(strategy.Matches(legacyHash));
        }

        [TestMethod]
        public void LegacyStrategy_Matches_OnBcryptHash_ReturnsFalse()
        {
            var strategy = new LegacySha256PasswordStrategyBLL();
            string bcryptHash = new BcryptPasswordStrategyBLL().Hash("password123");

            Assert.IsFalse(strategy.Matches(bcryptHash));
        }

        [TestMethod]
        public void LegacyStrategy_Hash_DelegatesOnHashPayloadWithUtf8()
        {
            var strategy = new LegacySha256PasswordStrategyBLL();

            Assert.AreEqual(
                strategy.HashPayload(Encoding.UTF8.GetBytes("password123")),
                strategy.Hash("password123"));
        }

        [TestMethod]
        public void LegacyStrategy_HashPayload_ReturnsSha256HexOfBytes()
        {
            var strategy = new LegacySha256PasswordStrategyBLL();
            byte[] payload = Encoding.Unicode.GetBytes("1,admin,1,0");

            string result = strategy.HashPayload(payload);

            string expected;
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] hash = sha256.ComputeHash(payload);
                var builder = new StringBuilder();
                for (int i = 0; i < hash.Length; i++)
                {
                    builder.Append(hash[i].ToString("x2"));
                }
                expected = builder.ToString();
            }

            Assert.AreEqual(expected, result);
            Assert.AreEqual(64, result.Length);
        }
        #endregion

        #region Tests PasswordHasher (contexto)
        [TestMethod]
        public void PasswordHasher_Hash_IsVerifiableByBcrypt()
        {
            var hasher = new PasswordHasherBLL();

            string hash = hasher.Hash("password123");

            Assert.IsTrue(BCrypt.Net.BCrypt.Verify("password123", hash));
        }

        [TestMethod]
        public void PasswordHasher_Verify_SelectsBcryptForBcryptHash()
        {
            var hasher = new PasswordHasherBLL();
            string hash = hasher.Hash("password123");

            bool result = hasher.Verify("password123", hash);

            Assert.IsTrue(result);
        }

        [TestMethod]
        public void PasswordHasher_Verify_SelectsLegacyForLegacyHash()
        {
            var hasher = new PasswordHasherBLL();
            string legacyHash = ComputeSHA256("password123");

            bool result = hasher.Verify("password123", legacyHash);

            Assert.IsTrue(result);
        }

        [TestMethod]
        public void PasswordHasher_Verify_NullHash_ThrowsArgumentNullException()
        {
            var hasher = new PasswordHasherBLL();

            Assert.ThrowsException<ArgumentNullException>(() => hasher.Verify("password", null));
        }

        [TestMethod]
        public void PasswordHasher_Verify_EmptyHash_ThrowsArgumentException()
        {
            var hasher = new PasswordHasherBLL();

            Assert.ThrowsException<ArgumentException>(() => hasher.Verify("password", ""));
        }
        #endregion

        #region Tests unificación Strategy + DVH
        [TestMethod]
        public void DvhCompute_DelegatesHashingOnSha256Strategy()
        {
            var strategy = new LegacySha256PasswordStrategyBLL();
            string payload = string.Join(DVHHelperBLL.Separator, "1", "admin", "1");

            string expected = strategy.HashPayload(Encoding.Unicode.GetBytes(payload));
            string actual = DVHHelperBLL.Compute("1", "admin", true);

            Assert.AreEqual(expected, actual);
        }

        [TestMethod]
        public void DvhCompute_UsesSingleSha256Implementation_Utf16LeParity()
        {
            string dvh = DVHHelperBLL.Compute("1", "admin", true);

            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] hash = sha256.ComputeHash(Encoding.Unicode.GetBytes("1,admin,1"));
                var builder = new StringBuilder();
                for (int i = 0; i < hash.Length; i++)
                {
                    builder.Append(hash[i].ToString("x2"));
                }

                Assert.AreEqual(builder.ToString(), dvh);
            }
        }
        #endregion

        #region Métodos Auxiliares
        private string ComputeSHA256(string input)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(input));
                var builder = new StringBuilder();
                for (int i = 0; i < bytes.Length; i++)
                {
                    builder.Append(bytes[i].ToString("x2"));
                }
                return builder.ToString();
            }
        }
        #endregion
    }
}
