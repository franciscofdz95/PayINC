using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Meritus.Common;


namespace MPSUtilTests
{
    [TestClass]
    public class ValidationTest
    {
        #region IsAlphaNumeric TESTS

        [TestMethod]
        public void IsAlphaNumeric_EmptyString()
        {
            Assert.AreEqual("".IsAlphaNumeric(), false);
        }

        [TestMethod]
        public void IsAlphaNumeric_NullString()
        {
            Assert.AreEqual(((string)null).IsAlphaNumeric(), false);
        }

        [TestMethod]
        public void IsAlphaNumeric_OnlyAlpha()
        {
            Assert.AreEqual("abc".IsAlphaNumeric(), true);
            Assert.AreEqual("ABDD".IsAlphaNumeric(), true);
        }

        [TestMethod]
        public void IsAlphaNumeric_OnlyNumeric()
        {
            Assert.AreEqual("1".IsAlphaNumeric(), true);
            Assert.AreEqual("6546481".IsAlphaNumeric(), true);
        }

        [TestMethod]
        public void IsAlphaNumeric_BothAlphaAndNumeric()
        {
            Assert.AreEqual("abc234".IsAlphaNumeric(), true);
            Assert.AreEqual("222333aaaczz".IsAlphaNumeric(), true);
        }

        [TestMethod]
        public void IsAlphaNumeric_NoAlphaAndNoNumeric()
        {
            Assert.AreEqual("+=".IsAlphaNumeric(), false);
            Assert.AreEqual("[".IsAlphaNumeric(), false);
        }


        [TestMethod]
        public void IsAlphaNumeric_EmptyString_WithSize()
        {
            Assert.AreEqual("".IsAlphaNumeric(-1), false);
            Assert.AreEqual("".IsAlphaNumeric(0), false);
            Assert.AreEqual("".IsAlphaNumeric(1), false);
            Assert.AreEqual("".IsAlphaNumeric(20), false);
        }

        [TestMethod]
        public void IsAlphaNumeric_NullString_WithSize()
        {
            Assert.AreEqual(((string)null).IsAlphaNumeric(-1), false);
            Assert.AreEqual(((string)null).IsAlphaNumeric(0), false);
            Assert.AreEqual(((string)null).IsAlphaNumeric(1), false);
            Assert.AreEqual(((string)null).IsAlphaNumeric(20), false);
        }

        [TestMethod]
        public void IsAlphaNumeric_OnlyAlpha_WithSize()
        {
            
            Assert.AreEqual("abcdef".IsAlphaNumeric(-1), true);
            Assert.AreEqual("abcdef".IsAlphaNumeric(0), false);
            Assert.AreEqual("abcdef".IsAlphaNumeric(4), false);
            Assert.AreEqual("abcdef".IsAlphaNumeric(10), true);
        }

        [TestMethod]
        public void IsAlphaNumeric_OnlyNumeric_WithSize()
        {
            
            Assert.AreEqual("6546481".IsAlphaNumeric(-1), true);
            Assert.AreEqual("6546481".IsAlphaNumeric(0), false);
            Assert.AreEqual("6546481".IsAlphaNumeric(4), false);
            Assert.AreEqual("6546481".IsAlphaNumeric(10), true);
        }

        [TestMethod]
        public void IsAlphaNumeric_BothAlphaAndNumeric_WithSize()
        {
            
            Assert.AreEqual("abc123".IsAlphaNumeric(-1), true);
            Assert.AreEqual("abc123".IsAlphaNumeric(0), false);
            Assert.AreEqual("abc123".IsAlphaNumeric(4), false);
            Assert.AreEqual("abc123".IsAlphaNumeric(10), true);
        }

        [TestMethod]
        public void IsAlphaNumeric_NoAlphaAndNoNumeric_WithSize()
        {
            Assert.AreEqual("+=".IsAlphaNumeric(-1), false);
            Assert.AreEqual("+=".IsAlphaNumeric(0), false);
            Assert.AreEqual("+=".IsAlphaNumeric(4), false);
            Assert.AreEqual("+=".IsAlphaNumeric(10), false);

        }

        #endregion


        #region IsUID Test

        [TestMethod]
        public void IsUID_EmptyString()
        {
            Assert.AreEqual("".IsUID(), false);
        }


        [TestMethod]
        public void IsUID_NullString()
        {
            Assert.AreEqual(((string)null).IsUID(), false);
        }

        [TestMethod]
        public void IsUID_Strings()
        {
            Assert.AreEqual("sfsefsefsfs".IsUID(), false);
            Assert.AreEqual("83fb010d-abb7-4880-8787-4fc612fedc95".IsUID(), true);
            Assert.AreEqual("00000000-0000-0000-0000-000000000000".IsUID(), true); // valid, believe it or not!
        }

        #endregion

        #region IsValidDateTime Tests

        public void IsValidDateTime_EmptyString_NullString()
        {
            Assert.AreEqual("".IsValidDateTime(), false);
            Assert.AreEqual(((string)null).IsValidDateTime(), false);
        }

        #endregion

        #region IsValidInt32 Tests

        #endregion

        #region IsValidLong Tests

        #endregion

        #region IsValidDec Tests

        #endregion


    }
}
