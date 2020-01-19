using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Utilities.Test
{
    [TestClass]
    public class CommandTests
    {
        [TestMethod]
        public void RaiseCanExecuteChanged_Raises_CanExecuteChanged()
        {
            // arrange
            var target = new Command(null);
            var actual = 0;
            var expected = 1;
            target.CanExecuteChanged += (s, e) => actual++;

            // act
            target.RaiseCanExecuteChanged();

            // assert
            Assert.AreEqual(expected, actual);
        }

        [TestMethod]
        public void CanExecuteChanged_Sender_IsThis()
        {
            // arrange
            var target = new Command(null);
            var actual = default(Command);
            var expected = target;
            target.CanExecuteChanged += (s, e) => actual = (Command)s;

            // act
            target.RaiseCanExecuteChanged();

            // assert
            Assert.AreEqual(expected, actual);
        }

        [TestMethod]
        public void CanExecute_CallsPassed_OnCanExecuted()
        {
            // arrange
            var actual = 0;
            var expected = 1;

            var target = new Command(null, _=> actual++ > 0);

            // act
            target.CanExecute(null);

            // assert
            Assert.AreEqual(expected, actual);
        }

        [TestMethod]
        public void CanExecute_Returns_WhatPassed_OnCanExecuted_Returns()
        {
            // arrange
            var count = 0;
            var target = new Command(null, _ => count++ > 0);

            // act & assert
            var actual = target.CanExecute(null);
            Assert.IsFalse(actual);
            actual = target.CanExecute(null);
            Assert.IsTrue(actual);
        }

        [TestMethod]
        public void CanExecute_Passees_Parameter_To_OnCanExecuted()
        {
            // arrange
            var actual = default(object);
            var expected = new object();

            var target = new Command(null, p => (actual=p) != null);

            // act
            target.CanExecute(expected);

            // assert
            Assert.AreEqual(expected, actual);
        }

        [TestMethod]
        public void DefaultCanExecute_RetrunsTrue()
        {
            // arrange
            var expected = true;
            var target = new Command(null);

            // act
            var actual = target.CanExecute(null);

            // assert
            Assert.AreEqual(expected, actual);
        }

        [TestMethod]
        public void Execute_CallsPassed_OnExecuted()
        {
            // arrange
            var actual = 0;
            var expected = 1;

            var target = new Command(_ => actual++ );

            // act
            target.Execute(null);

            // assert
            Assert.AreEqual(expected, actual);
        }

        [TestMethod]
        public void Execute_Passees_Parameter_To_OnExecuted()
        {
            // arrange
            var actual = default(object);
            var expected = new object();

            var target = new Command(p => actual = p);

            // act
            target.Execute(expected);

            // assert
            Assert.AreEqual(expected, actual);
        }
    }
}
