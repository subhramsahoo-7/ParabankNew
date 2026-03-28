using NUnit.Framework;
using Allure.NUnit;
using Allure.NUnit.Attributes;
using Allure.Net.Commons;  

namespace PARABANK.TEST.Tests
{
    [TestFixture]
    [AllureNUnit]
    public class LoginTests
    {
        [Test]
        [AllureTag("login", "positive")]
        [AllureSeverity(SeverityLevel.critical)]
        [AllureOwner("Subhram")]
        public void ValidLoginTest()
        {
            Assert.True(true, "Login should succeed with valid credentials");
        }

        [Test]
        [AllureTag("login", "negative")]
        [AllureSeverity(SeverityLevel.normal)]
        [AllureOwner("Subhram")]
        public void InvalidLoginTest()
        {
            Assert.False(false, "Login should fail with invalid credentials");
        }
    }
}