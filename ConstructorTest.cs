using Sheeper.Script.Busses;
using Sheeper.Script.Classes;
using Sheeper.Script.Classes.Sets;
using Sheeper.Script.Constructor;
using Sheeper.Script.Constructor.Interfaces;
using SheeperTest.Constructor.Classes;

namespace SheeperTest
{
    [TestClass]
    public sealed class ConstructorTest
    {
        private struct TestingSheepData
        {
            public static int sId = 2;
            public static int mId = 5;
            public static int orgLiveDuration = 10;
            public static int liveDuration = 7;
            public static SheepEnum woolType = SheepEnum.Fluffy;
            public static Color woolColor = new Color(0.3f, 0.5f, 0.1f);
            public static Color shadowColor = new Color(0.0f, 0.0f, 0.5f);
        }

        private BuildDirector testedDirector = new BuildDirector();

        private Sheep sheepForTesting;
        private Sheep existingSheepForTesting;

        [TestInitialize]
        public void Setup()
        {

            sheepForTesting = testedDirector.BuildNewSheep(
                testedDirector.CommonBuilder,
                TestingSheepData.mId,
                TestingSheepData.orgLiveDuration,
                TestingSheepData.woolType,
                TestingSheepData.woolColor,
                TestingSheepData.shadowColor
            );

            existingSheepForTesting = testedDirector.BuildExistingSheep(
                testedDirector.CommonBuilder,
                TestingSheepData.sId,
                TestingSheepData.mId,
                TestingSheepData.orgLiveDuration,
                TestingSheepData.liveDuration,
                TestingSheepData.woolType,
                TestingSheepData.woolColor,
                TestingSheepData.shadowColor
            );
        }

        #region New Sheep Tests

        [TestMethod]
        public void CreatingNewSheepUsingConstructor()
        {
            Assert.IsNotNull(sheepForTesting, "New sheep object is null");
            if (sheepForTesting is not Sheep) { throw new Exception("Returned object is not a sheep"); }
        }

        [TestMethod]
        public void NewSheep_PossesCorrectId()
        {
            // There was a problem with id assigning so it should be assigned further, in other modules, from db
            Assert.AreEqual<int>(0, sheepForTesting.Id, "New sheep posseses incorrect id");
        }

        [TestMethod]
        public void NewSheep_PossesCorrectMarketId()
        {
            Assert.AreEqual<int>(TestingSheepData.mId, sheepForTesting.MarketId, "New sheep posesses incorrect market id");
        }

        [TestMethod]
        public void NewSheep_PossesCorrectOriginalLiveDuration()
        {
            int expectedDuration = (int)(TestingSheepData.orgLiveDuration * SharedVariables.LiveTimeIncreace);
            Assert.AreEqual<int>(expectedDuration, sheepForTesting.OrgLiveDuration, "New sheep original live duration is incorrect after multiplier application");
        }

        [TestMethod]
        public void NewSheep_PossesCorrectLiveDuration()
        {
            Assert.AreEqual<int>(TestingSheepData.orgLiveDuration, sheepForTesting.LiveDuration, "New sheep live duration should default to original layout duration");
        }

        [TestMethod]
        public void NewSheep_PossesCorrectWoolType()
        {
            Assert.AreEqual<SheepEnum>(TestingSheepData.woolType, sheepForTesting.WoolType, "New sheep wool type does not match test data");
        }

        [TestMethod]
        public void NewSheep_PossesCorrectColor()
        {
            Assert.AreEqual<float>(TestingSheepData.woolColor.R, sheepForTesting.WoolColor.R, "New sheep wool red channel mismatch");
            Assert.AreEqual<float>(TestingSheepData.woolColor.G, sheepForTesting.WoolColor.G, "New sheep wool green channel mismatch");
            Assert.AreEqual<float>(TestingSheepData.woolColor.B, sheepForTesting.WoolColor.B, "New sheep wool blue channel mismatch");
            Assert.AreEqual<float>(TestingSheepData.woolColor.A, sheepForTesting.WoolColor.A, "New sheep wool alpha channel mismatch");
        }

        [TestMethod]
        public void NewSheep_PossesCorrectShadowColor()
        {
            Assert.AreEqual<float>(TestingSheepData.shadowColor.R, sheepForTesting.ShadowColor.R, "New sheep shadow red channel mismatch");
            Assert.AreEqual<float>(TestingSheepData.shadowColor.G, sheepForTesting.ShadowColor.G, "New sheep shadow green channel mismatch");
            Assert.AreEqual<float>(TestingSheepData.shadowColor.B, sheepForTesting.ShadowColor.B, "New sheep shadow blue channel mismatch");
            Assert.AreEqual<float>(TestingSheepData.shadowColor.A, sheepForTesting.ShadowColor.A, "New sheep shadow alpha channel mismatch");
        }

        [TestMethod]
        public void NewSheep_PossesName()
        {
            Assert.IsNotNull(sheepForTesting.Name, "New sheep Name property is null");
        }

        [TestMethod]
        public void NewSheep_PossesDNA()
        {
            Assert.IsNotNull(sheepForTesting.GetGenetics(), "New sheep genetics object is null");
        }

        #endregion

        #region Existing Sheep Tests

        [TestMethod]
        public void CreatingExistingSheepUsingConstructor()
        {
            Assert.IsNotNull(existingSheepForTesting, "Existing sheep object is null");
            if (existingSheepForTesting is not Sheep) { throw new Exception("Returned object is not an existing sheep"); }
        }

        [TestMethod]
        public void ExistingSheep_PossesCorrectId()
        {
            // There was a problem with id assigning so it should be assigned further, in other modules, from db
            Assert.AreEqual<int>(TestingSheepData.sId, existingSheepForTesting.Id, "Existing sheep posseses incorrect id");
        }

        [TestMethod]
        public void ExistingSheep_PossesCorrectMarketId()
        {
            Assert.AreEqual<int>(TestingSheepData.mId, existingSheepForTesting.MarketId, "Existing sheep posesses incorrect market id");
        }

        [TestMethod]
        public void ExistingSheep_PossesCorrectOriginalLiveDuration()
        {
            int expectedDuration = (int)(TestingSheepData.orgLiveDuration * SharedVariables.LiveTimeIncreace);
            Assert.AreEqual<int>(expectedDuration, existingSheepForTesting.OrgLiveDuration, "Existing sheep original live duration is incorrect after multiplier application");
        }

        [TestMethod]
        public void ExistingSheep_PossesCorrectLiveDuration()
        {
            Assert.AreEqual<int>(TestingSheepData.liveDuration, existingSheepForTesting.LiveDuration, "Existing sheep live duration does not match data state");
        }

        [TestMethod]
        public void ExistingSheep_PossesCorrectWoolType()
        {
            Assert.AreEqual<SheepEnum>(TestingSheepData.woolType, existingSheepForTesting.WoolType, "Existing sheep wool type does not match test data");
        }

        [TestMethod]
        public void ExistingSheep_PossesCorrectColor()
        {
            Assert.AreEqual<float>(TestingSheepData.woolColor.R, existingSheepForTesting.WoolColor.R, "Existing sheep wool red channel mismatch");
            Assert.AreEqual<float>(TestingSheepData.woolColor.G, existingSheepForTesting.WoolColor.G, "Existing sheep wool green channel mismatch");
            Assert.AreEqual<float>(TestingSheepData.woolColor.B, existingSheepForTesting.WoolColor.B, "Existing sheep wool blue channel mismatch");
            Assert.AreEqual<float>(TestingSheepData.woolColor.A, existingSheepForTesting.WoolColor.A, "Existing sheep wool alpha channel mismatch");
        }

        [TestMethod]
        public void ExistingSheep_PossesCorrectShadowColor()
        {
            Assert.AreEqual<float>(TestingSheepData.shadowColor.R, existingSheepForTesting.ShadowColor.R, "Existing sheep shadow red channel mismatch");
            Assert.AreEqual<float>(TestingSheepData.shadowColor.G, existingSheepForTesting.ShadowColor.G, "Existing sheep shadow green channel mismatch");
            Assert.AreEqual<float>(TestingSheepData.shadowColor.B, existingSheepForTesting.ShadowColor.B, "Existing sheep shadow blue channel mismatch");
            Assert.AreEqual<float>(TestingSheepData.shadowColor.A, existingSheepForTesting.ShadowColor.A, "Existing sheep shadow alpha channel mismatch");
        }

        [TestMethod]
        public void ExistingSheep_PossesName()
        {
            Assert.IsNotNull(existingSheepForTesting.Name, "Existing sheep Name property is null");
        }

        [TestMethod]
        public void ExistingSheep_PossesDNA()
        {
            Assert.IsNotNull(existingSheepForTesting.GetGenetics(), "Existing sheep genetics object is null");
        }

        #endregion
    }
}