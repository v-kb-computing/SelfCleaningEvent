using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Collections.Generic;
using System;
using System.Linq;

namespace Utilities.Test
{
    /// <summary>
    /// These tests are different from those of <see cref="SelfCleanableCollectionTWTests"/> because 
    /// <see cref="SelfCleanableCollection{T}"/> is <see cref="SelfCleanableCollection{T, W}"/> 
    /// with specific functions ToWeak, ToStrong, Match and W = <see cref="WeakReference"/>.
    /// </summary>
    [TestClass]
    public class SelfCleanableCollectionTTests
    {
        [TestMethod]
        public void Add_SingleElement_AddsElement_ToCollection()
        {
            // arrange
            var target = new SelfCleanableCollection<StrongTypeHelper>();
            var expectedFirst = new StrongTypeHelper();
            var expectedLast = new StrongTypeHelper();
            var expectedCount = 2;

            // act
            target.Add(expectedFirst);
            target.Add(expectedLast);

            // assert
            var actualCount = target.Count();
            Assert.AreEqual(expectedCount, actualCount);

            var actualFirst = target.First();
            Assert.AreSame(expectedFirst, actualFirst);

            var actualLAst = target.Last();
            Assert.AreSame(expectedLast, actualLAst);
        }
        [TestMethod]
        public void Add_SetOfElements_AddsElements_ToCollection()
        {
            // arrange
            var target = new SelfCleanableCollection<StrongTypeHelper>();
            var expectedFirst = new StrongTypeHelper();
            var expectedLast = new StrongTypeHelper();
            var source = new List<StrongTypeHelper> { expectedFirst, expectedLast };
            var expectedCount = source.Count;

            // act
            target.Add(source.AsEnumerable());

            // assert
            var actualCount = target.Count();
            Assert.AreEqual(expectedCount, actualCount);

            var actualFirst = target.First();
            Assert.AreSame(expectedFirst, actualFirst);

            var actualLAst = target.Last();
            Assert.AreSame(expectedLast, actualLAst);
        }
        [TestMethod]
        public void RemoveAll_RemovesAllOccurancesOfElement_FromCollection()
        {
            // arrange
            var target = new SelfCleanableCollection<StrongTypeHelper>();
            var element13 = new StrongTypeHelper();
            var element2 = new StrongTypeHelper();
            var expectedCount = 1;

            target.Add(element13);
            target.Add(element2);
            target.Add(element13);

            // act
            target.RemoveAll(element13);

            // assert
            var actualCount = target.Count();
            Assert.AreEqual(expectedCount, actualCount);

            var actualFirst = target.Single();
            Assert.AreSame(element2, actualFirst);
        }
        [TestMethod]
        public void RemoveLast_RemovesLastOccuranceOfElement_FromCollection()
        {
            // arrange
            var target = new SelfCleanableCollection<StrongTypeHelper>();
            var element13 = new StrongTypeHelper();
            var element2 = new StrongTypeHelper();
            var expectedCount = 2;

            target.Add(element13);
            target.Add(element2);
            target.Add(element13);

            // act
            target.RemoveLast(element13);

            // assert
            var actualCount = target.Count();
            Assert.AreEqual(expectedCount, actualCount);

            var actualFirst = target.First();
            Assert.AreSame(element13, actualFirst);
            var actualLast = target.Last();
            Assert.AreSame(element2, actualLast);
        }
        [TestMethod]
        public void RemoveFirst_RemovesFirstOccuranceOfElement_FromCollection()
        {
            // arrange
            var target = new SelfCleanableCollection<StrongTypeHelper>();
            var element13 = new StrongTypeHelper();
            var element2 = new StrongTypeHelper();
            var expectedCount = 2;

            target.Add(element13);
            target.Add(element2);
            target.Add(element13);

            // act
            target.RemoveFirst(element13);

            // assert
            var actualCount = target.Count();
            Assert.AreEqual(expectedCount, actualCount);

            var actualFirst = target.First();
            Assert.AreSame(actualFirst, element2);
            var actualLast = target.Last();
            Assert.AreSame(actualLast, element13);
        }
        [TestMethod]
        public void Clear_Empties_Collection()
        {
            // arrange
            var target = new SelfCleanableCollection<StrongTypeHelper>();
            var element1 = new StrongTypeHelper();
            var element2 = new StrongTypeHelper();
            var expectedCount = 0;

            target.Add(element1);
            target.Add(element2);

            // act
            target.Clear();

            // assert
            var actualCount = target.Count();
            Assert.AreEqual(expectedCount, actualCount);
        }
        [TestMethod]
        public void OnGabbargeCollecting_RemovesUnreferenced_Elements_FromCollection()
        {
            // arrange
            var target = new SelfCleanableCollection<StrongTypeHelper>();
            var unexpectedFirst = new StrongTypeHelper();
            var expectedFirst = new StrongTypeHelper();

            var source = new List<StrongTypeHelper> { unexpectedFirst, expectedFirst };
            target.Add(source.AsEnumerable());

            source.Remove(unexpectedFirst);
            unexpectedFirst = null;

            var expectedCount = source.Count;

            // act
            GC.Collect();

            // assert
            var actualFirst = target.First();
            Assert.AreSame(expectedFirst, actualFirst);

            var actualCount = target.Count();
            Assert.AreEqual(expectedCount, actualCount);

        }

        [TestMethod]
        public void Enumeration_EnumeratesSavedElements_InOriginalOrder()
        {
            // arrange
            var target = new SelfCleanableCollection<StrongTypeHelper>();
            var source = new List<StrongTypeHelper> { new StrongTypeHelper(), new StrongTypeHelper(), new StrongTypeHelper()};
            target.Add(source);
            var count = 0;

            // act & assert
            foreach(var el in target)
            {
                Assert.AreSame(source[count], el);
                count++;
            }
            count = 0;
            foreach (var el in target)
            {
                Assert.AreSame(source[count], el);
                count++;
            }
        }

        /// <summary>
        /// In the logic of <see cref="SelfCleanableCollection{T, W}"/> this type stands for <c>T</c> and plays a role
        /// of the consimer's type. What the consumers is intending to save in the collection."/>
        /// </summary>
        class StrongTypeHelper
        {
            Byte[] _value;

            public StrongTypeHelper()
            {
                this._value = new Byte[1000000];
            }
        }
    }
}
