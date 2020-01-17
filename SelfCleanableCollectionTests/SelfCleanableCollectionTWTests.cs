using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Utilities.Test
{
    [TestClass]
    public class SelfCleanableCollectionTWTests
    {
        /// <summary>
        /// Is the collection where functions ToStrong, ToWeak, and Match are consistent 
        /// with the logic of the tested class.
        /// </summary>
        private SelfCleanableCollection<StrongTypeHelper, WeekTypeHelper> standardTarget;
        [TestInitialize]
        public void TestInit()
        {
            this.standardTarget = new SelfCleanableCollection<StrongTypeHelper, WeekTypeHelper>(w => new StrongTypeHelper(w.Id),
                                                                                                s => new WeekTypeHelper(s.Id),
                                                                                                (s, w) => s.Id == w.Id);
        }
        [TestMethod]
        public void Add_SingleElement_AddsElement_ToCollection()
        {
            // arrange
            var target = this.standardTarget;
            var expectedFirst = new StrongTypeHelper("1");
            var expectedLast = new StrongTypeHelper("2");
            var expectedCount = 2;

            // act
            target.Add(expectedFirst);
            target.Add(expectedLast);

            // assert
            var actualCount = target.Count();
            Assert.AreEqual(expectedCount, actualCount);

            var actualFirst = target.First();
            Assert.AreEqual(expectedFirst.Id, actualFirst.Id);

            var actualLast = target.Last();
            Assert.AreEqual(expectedLast.Id, actualLast.Id);
        }

        [TestMethod]
        public void Add_SetOfElements_AddsElements_ToCollection()
        {
            // arrange
            var target = this.standardTarget;
            var expectedFirst = new StrongTypeHelper("1");
            var expectedLast = new StrongTypeHelper("2");
            var source = new List<StrongTypeHelper> { expectedFirst, expectedLast };
            var expectedCount = source.Count;

            // act
            target.Add(source.AsEnumerable());

            // assert
            var actualCount = target.Count();
            Assert.AreEqual(expectedCount, actualCount);

            var actualFirst = target.First();
            Assert.AreEqual(expectedFirst.Id, actualFirst.Id);

            var actualLast = target.Last();
            Assert.AreEqual(expectedLast.Id, actualLast.Id);
        }

        [TestMethod]
        public void Add_SavesElements_CreatedBy_ToWeak()
        {
            // arrange
            var prefix = "fake";
            var target = new SelfCleanableCollection<StrongTypeHelper, WeekTypeHelper>(w => new StrongTypeHelper(w.Id),
                                                                                       s => new WeekTypeHelper(prefix + s.Id),
                                                                                       (s, w) => false);
            var expectedFirst = new StrongTypeHelper("1");
            var expectedLast = new StrongTypeHelper("2");
            var source = new List<StrongTypeHelper> { expectedFirst, expectedLast };
            var expectedCount = source.Count;

            // act
            target.Add(source.AsEnumerable());

            // assert
            var actualCount = target.Count();
            Assert.AreEqual(expectedCount, actualCount);

            var actualFirst = target.First();
            Assert.AreEqual(prefix + expectedFirst.Id, actualFirst.Id);

            var actualLast = target.Last();
            Assert.AreEqual(prefix + expectedLast.Id, actualLast.Id);
        }

        [TestMethod]
        public void RemoveAll_RemovesAllOccurancesOfElement_FromCollection_Where_Match_ReturnsTrue()
        {
            // arrange
            var toRemove = "ToRemove";
            var toKeep = "ToKeep";

            var target = new SelfCleanableCollection<StrongTypeHelper, WeekTypeHelper>(w => new StrongTypeHelper(w.Id),
                                                                                       s => new WeekTypeHelper(s.Id),
                                                                                       (s, w) => w.Id.Contains(toRemove));

            target.Add(new StrongTypeHelper("1" + toRemove));
            target.Add(new StrongTypeHelper("2" + toRemove));
            target.Add(new StrongTypeHelper("3" + toKeep));
            target.Add(new StrongTypeHelper("4" + toRemove));
            target.Add(new StrongTypeHelper("5" + toKeep));

            // act
            target.RemoveAll(new StrongTypeHelper("whatever"));

            // assert
            Assert.IsTrue(target.All(el=>el.Id.Contains(toKeep)));
        }

        [TestMethod]
        public void RemoveFirst_RemovesFirstOccuranceOfElement_FromCollection_Where_Match_RetrurnsTrue()
        {
            // arrange
            var toRemove = "ToRemove";
            var toKeep = "ToKeep";

            var expected1  = "1" + toKeep;
            var unexpected = "2" + toRemove;
            var expected2  = "3" + toKeep;
            var expected3  = "4" + toRemove;
            var expected4  = "5" + toKeep;

            var target = new SelfCleanableCollection<StrongTypeHelper, WeekTypeHelper>(w => new StrongTypeHelper(w.Id),
                                                                                       s => new WeekTypeHelper(s.Id),
                                                                                       (s, w) => w.Id.Contains(toRemove));

            target.Add(new StrongTypeHelper(expected1));
            target.Add(new StrongTypeHelper(unexpected));
            target.Add(new StrongTypeHelper(expected2));
            target.Add(new StrongTypeHelper(expected3));
            target.Add(new StrongTypeHelper(expected4));

            // act
            target.RemoveFirst(new StrongTypeHelper("whatever"));

            // assert
            Assert.AreEqual(4, target.Count());
            Assert.AreEqual(1, target.Count(el => el.Id == expected1));
            Assert.AreEqual(1, target.Count(el => el.Id == expected2));
            Assert.AreEqual(1, target.Count(el => el.Id == expected3));
            Assert.AreEqual(1, target.Count(el => el.Id == expected4));
        }

        [TestMethod]
        public void RemoveLast_RemovesLastOccuranceOfElement_FromCollection_Where_Match_RetrurnsTrue()
        {
            // arrange
            var toRemove = "ToRemove";
            var toKeep = "ToKeep";

            var expected1  = "1" + toRemove;
            var expected2  = "2" + toRemove;
            var expected3  = "3" + toKeep;
            var unexpected = "4" + toRemove;
            var expected4  = "5" + toKeep;

            var target = new SelfCleanableCollection<StrongTypeHelper, WeekTypeHelper>(w => new StrongTypeHelper(w.Id),
                                                                                       s => new WeekTypeHelper(s.Id),
                                                                                       (s, w) => w.Id.Contains(toRemove));

            target.Add(new StrongTypeHelper(expected1));
            target.Add(new StrongTypeHelper(expected2));
            target.Add(new StrongTypeHelper(expected3));
            target.Add(new StrongTypeHelper(unexpected));
            target.Add(new StrongTypeHelper(expected4));

            // act
            target.RemoveLast(new StrongTypeHelper("whatever"));

            // assert
            Assert.AreEqual(4, target.Count());
            Assert.AreEqual(1, target.Count(el => el.Id == expected1));
            Assert.AreEqual(1, target.Count(el => el.Id == expected2));
            Assert.AreEqual(1, target.Count(el => el.Id == expected3));
            Assert.AreEqual(1, target.Count(el => el.Id == expected4));
        }

        [TestMethod]
        public void Clear_Empties_Collection()
        {
            // arrange

            var target = new SelfCleanableCollection<StrongTypeHelper, WeekTypeHelper>(w => new StrongTypeHelper(w.Id),
                                                                                       s => new WeekTypeHelper(s.Id),
                                                                                       (s, w) => false);

            target.Add(new StrongTypeHelper("1"));
            target.Add(new StrongTypeHelper("2"));
            target.Add(new StrongTypeHelper("3"));
            target.Add(new StrongTypeHelper("4"));
            target.Add(new StrongTypeHelper("5"));

            // act
            target.Clear();

            // assert
            Assert.AreEqual(0, target.Count());
        }

        [TestMethod]
        public void Enumeration_ReturnsElements_CreatedBy_ToStrong()
        {
            // arrange
            var suffix = "fake";

            var unexpected1 = "1";
            var unexpected2 = "2";
            var unexpected3 = "3";
            var unexpected4 = "4";
            var unexpected5 = "5";

            var target = new SelfCleanableCollection<StrongTypeHelper, WeekTypeHelper>(w => new StrongTypeHelper(w.Id + suffix),
                                                                                       s => new WeekTypeHelper(s.Id),
                                                                                       (s, w) => false);

            target.Add(new StrongTypeHelper(unexpected1));
            target.Add(new StrongTypeHelper(unexpected2));
            target.Add(new StrongTypeHelper(unexpected3));
            target.Add(new StrongTypeHelper(unexpected4));
            target.Add(new StrongTypeHelper(unexpected5));

            // act
            target.RemoveLast(new StrongTypeHelper("whatever"));

            // assert
            Assert.AreEqual(5, target.Count());

            Assert.AreEqual(0, target.Count(el => el.Id == unexpected1));
            Assert.AreEqual(0, target.Count(el => el.Id == unexpected2));
            Assert.AreEqual(0, target.Count(el => el.Id == unexpected3));
            Assert.AreEqual(0, target.Count(el => el.Id == unexpected4));
            Assert.AreEqual(0, target.Count(el => el.Id == unexpected5));

            Assert.AreEqual(1, target.Count(el => el.Id == unexpected1 + suffix));
            Assert.AreEqual(1, target.Count(el => el.Id == unexpected2 + suffix));
            Assert.AreEqual(1, target.Count(el => el.Id == unexpected3 + suffix));
            Assert.AreEqual(1, target.Count(el => el.Id == unexpected4 + suffix));
            Assert.AreEqual(1, target.Count(el => el.Id == unexpected5 + suffix));
        }

        [TestMethod]
        public void Enumeration_EnumeratesSavedElements_InOriginalOrder()
        {
            // arrange
            var target = this.standardTarget;

            var expected = new[]{ "x1", "c2", "e3", "f4", "r5" };

            target.Add(expected.Select(el=> new StrongTypeHelper(el)));

            // act 
            var actual = target.Select(el => el.Id).ToArray();

            // assert
            CollectionAssert.AreEqual(expected, actual);
        }

        [TestMethod]
        public void Enumeration_Skeeps_Elements_Where_ToStrong_ReturnsNull()
        {
            // arrange
            var toSkeep = "e3";
            var toCreate = new[] { "x1", "c2", toSkeep, "f4", "r5" };
            var expected = toCreate.Where(el=>el != toSkeep).ToArray();

            var target = new SelfCleanableCollection<StrongTypeHelper, WeekTypeHelper>(w => w.Id != toSkeep ? new StrongTypeHelper(w.Id) : null,
                                                                                       s => new WeekTypeHelper(s.Id),
                                                                                       (s, w) => false);

            target.Add(toCreate.Select(el => new StrongTypeHelper(el)));

            // act 
            var actual = target.Select(el => el.Id).ToArray();

            // assert
            CollectionAssert.AreEqual(expected, actual);
        }

        [TestMethod]
        public void Enumeration_Skeeps_And_Removes_Elements_Where_ToStrong_ReturnsNull()
        {
            // arrange
            var toSkeep = "e3";
            var toCreate = new[] { "x1", "c2", toSkeep, "f4", "r5" };
            var expected = toCreate.Where(el => el != toSkeep).ToArray();
            var actualEncounter = 1;
            var unexpectedEncounter = 2;

            var target = new SelfCleanableCollection<StrongTypeHelper, WeekTypeHelper>(w =>
            {
                if (w.Id == toSkeep)
                {
                    Assert.AreNotEqual(unexpectedEncounter, actualEncounter, "The element to be skept in the first run, " +
                                                                             "should have been removed and thus not be encountered in the second one.");
                    actualEncounter = unexpectedEncounter;
                    return null;
                }
                else
                {
                    return new StrongTypeHelper(w.Id);
                }
            },
            s => new WeekTypeHelper(s.Id),
            (s, w) => false);

            target.Add(toCreate.Select(el => new StrongTypeHelper(el)));

            // act 
            var actual = target.Select(el => el.Id).ToArray();
            actual = target.Select(el => el.Id).ToArray();

            // assert
            CollectionAssert.AreEqual(expected, actual);
        }

        /// <summary>
        /// In the logic of <see cref="SelfCleanableCollection{T, W}"/> this type stands for <c>T</c> and plays a role
        /// of the consimer's type. What the consumers is intending to save in the collection."/>
        /// </summary>
        class StrongTypeHelper
        {
            public StrongTypeHelper(string id)
            {
                this.Id = id;
            }
            public string Id { get; }
        }
        /// <summary>
        /// In the logic of <see cref="SelfCleanableCollection{T, W}"/> this type stands for <c>W</c> and plays a role
        /// of the reference-counter-free couterpart "/>. Elements of this type are saved in the reality.
        /// </summary>
        class WeekTypeHelper
        {
            public WeekTypeHelper(string id)
            {
                this.Id = id;
            }
            public string Id { get; }
        }
    }
}
