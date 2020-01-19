using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Utilities.Test
{
    [TestClass]
    public class NotifyPropetyChangedTests
    {
        [TestMethod]
        public void SetProperty_SetsStringValue_ToSpecifiedField()
        {
            // arrange
            var target = new NotifyPropetyChanged();
            var expected = "fooo";
            var actual = "foo";

            // act
            target.SetProperty(ref actual, expected);

            // assert
            Assert.AreEqual(expected, actual);
        }

        [TestMethod]
        public void SetProperty_SetsIntValue_ToSpecifiedField()
        {
            // arrange
            var target = new NotifyPropetyChanged();
            var expected = 10;
            var actual = 8;

            // act
            target.SetProperty(ref actual, expected);
            // assert
            Assert.AreEqual(expected, actual);
        }

        [TestMethod]
        public void SetProperty_RaisesPropertyChanged_If_FieldAndValue_NotEqual()
        {
            // arrange
            var target = new NotifyPropetyChanged();
            var newValue = 10;
            var oldValue = 8;
            var expected = true;
            var actual = false;

            target.PropertyChanged += (s, r) => actual = expected;
            // act
            target.SetProperty(ref oldValue, newValue);
            // assert
            Assert.AreEqual(expected, actual);
        }

        [TestMethod]
        public void SetProperty_DoesntRaisePropertyChanged_If_FieldAndValue_Equal()
        {
            // arrange
            var target = new NotifyPropetyChanged();
            var newValue = 10;
            var oldValue = 10;
            var expected = true;
            var actual = false;

            target.PropertyChanged += (s, r) => actual = expected;
            // act
            target.SetProperty(ref oldValue, newValue);
            // assert
            Assert.AreNotEqual(expected, actual);
        }

        [TestMethod]
        public void SetProperty_RaisesPropertyChanged_AfterSetting_Field()
        {
            // arrange
            var target = new NotifyPropetyChanged();
            var expected = 10;
            var actual= 8;

            target.PropertyChanged += (s, r) => Assert.AreEqual(expected, actual);
            // act
            target.SetProperty(ref actual, expected);
            
            // assert
            Assert.AreEqual(expected, actual);
        }

        [TestMethod]
        public void SetProperty_RaisesPropertyChanged_WithPropertyName()
        {
            // arrange
            var target = new NotifyPropetyChanged();
            var newValue = 10;
            var oldValue = 8;
            var expected = "prrooop";
            var actual = "foo";

            target.PropertyChanged += (s, r) => actual = r.PropertyName == expected ? expected : actual;
            // act
            target.SetProperty(ref oldValue, newValue, expected);
            // assert
            Assert.AreEqual(expected, actual);
        }
    }
}
