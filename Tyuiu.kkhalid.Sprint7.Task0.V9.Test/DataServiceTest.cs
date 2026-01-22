using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using Tyuiu.kkhalid.Sprint7.Task0.V9.Lib;

namespace Tyuiu.kkhalid.Sprint7.Task0.V9.Test
{
    [TestClass]
    public class DataServiceTest_KH
    {
        private MemoryVideoCatalogService_KH catalogService_KH;

        [TestInitialize]
        public void Initialize_KH()
        {
            catalogService_KH = new MemoryVideoCatalogService_KH();
        }

        [TestMethod]
        public void GetMaxCost_KH_ValidData_ReturnsCorrectMax()
        {
            // ACT
            decimal maxCost = catalogService_KH.GetMaxCost_KH();

            // ASSERT
            Assert.AreEqual(2000.00m, maxCost);
        }

        [TestMethod]
        public void GetMinCost_KH_ValidData_ReturnsCorrectMin()
        {
            // ACT
            decimal minCost = catalogService_KH.GetMinCost_KH();

            // ASSERT
            Assert.AreEqual(1500.50m, minCost);
        }

        [TestMethod]
        public void GetTotalCost_KH_ValidData_ReturnsCorrectSum()
        {
            // ACT
            decimal totalCost = catalogService_KH.GetTotalCost_KH();

            // ASSERT
            Assert.AreEqual(3500.50m, totalCost);
        }

        [TestMethod]
        public void GetAverageCost_KH_ValidData_ReturnsCorrectAverage()
        {
            // ACT
            decimal averageCost = catalogService_KH.GetAverageCost_KH();

            // ASSERT
            Assert.AreEqual(1750.25m, averageCost);
        }

        [TestMethod]
        public void GetClipsCount_KH_ValidData_ReturnsCorrectCount()
        {
            // ACT
            int count = catalogService_KH.GetClipsCount_KH();

            // ASSERT
            Assert.AreEqual(2, count);
        }

        [TestMethod]
        public void AddClip_KH_ValidClip_AddsToCatalog()
        {
            // ARRANGE
            int initialCount = catalogService_KH.GetClipsCount_KH();
            var newClip = new VideoClip_KH
            {
                Code_KH = "VC003",
                RecordDate_KH = DateTime.Now.Date,
                Duration_KH = TimeSpan.FromHours(2),
                Theme_KH = "Боевик",
                Cost_KH = 1800.75m,
                ActorLastName_KH = "Сидоров",
                ActorFirstName_KH = "Сидор",
                ActorMiddleName_KH = "Сидорович",
                ActorRole_KH = "Главная роль"
            };

            // ACT
            catalogService_KH.AddClip_KH(newClip);
            var clips = catalogService_KH.GetAllClips_KH();

            // ASSERT
            Assert.AreEqual(initialCount + 1, clips.Count);
        }

        [TestMethod]
        public void GetClipByCode_KH_ValidCode_ReturnsClip()
        {
            // ACT
            var clip = catalogService_KH.GetClipByCode_KH("VC001");

            // ASSERT
            Assert.IsNotNull(clip);
            Assert.AreEqual("VC001", clip.Code_KH);
        }

        [TestMethod]
        public void SearchByTheme_KH_ValidTheme_ReturnsClips()
        {
            // ACT
            var clips = catalogService_KH.SearchByTheme_KH("Комедия");

            // ASSERT
            Assert.AreEqual(1, clips.Count);
            Assert.AreEqual("Комедия", clips[0].Theme_KH);
        }

        [TestMethod]
        public void SearchByActor_KH_ValidName_ReturnsClips()
        {
            // ACT
            var clips = catalogService_KH.SearchByActor_KH("Иванов");

            // ASSERT
            Assert.AreEqual(1, clips.Count);
            Assert.AreEqual("Иванов", clips[0].ActorLastName_KH);
        }

        [TestMethod]
        public void SortByCost_KH_Ascending_ReturnsSorted()
        {
            // ACT
            var clips = catalogService_KH.SortByCost_KH(true);

            // ASSERT
            Assert.AreEqual(1500.50m, clips[0].Cost_KH);
            Assert.AreEqual(2000.00m, clips[1].Cost_KH);
        }

        [TestMethod]
        public void SortByCost_KH_Descending_ReturnsSorted()
        {
            // ACT
            var clips = catalogService_KH.SortByCost_KH(false);

            // ASSERT
            Assert.AreEqual(2000.00m, clips[0].Cost_KH);
            Assert.AreEqual(1500.50m, clips[1].Cost_KH);
        }

        [TestMethod]
        public void VideoClip_KH_FromCsv_KH_ParsesCorrectly()
        {
            // ARRANGE
            string csvLine = "VC001,2024-01-15,01:30:00,Комедия,1500.50,Иванов,Иван,Иванович,Главная роль";

            // ACT
            var clip = VideoClip_KH.FromCsv_KH(csvLine);

            // ASSERT
            Assert.AreEqual("VC001", clip.Code_KH);
            Assert.AreEqual(new DateTime(2024, 1, 15), clip.RecordDate_KH);
            Assert.AreEqual(TimeSpan.FromHours(1).Add(TimeSpan.FromMinutes(30)), clip.Duration_KH);
            Assert.AreEqual("Комедия", clip.Theme_KH);
            Assert.AreEqual(1500.50m, clip.Cost_KH);
            Assert.AreEqual("Иванов", clip.ActorLastName_KH);
            Assert.AreEqual("Иван", clip.ActorFirstName_KH);
            Assert.AreEqual("Иванович", clip.ActorMiddleName_KH);
            Assert.AreEqual("Главная роль", clip.ActorRole_KH);
        }

        [TestMethod]
        public void VideoClip_KH_ToString_ReturnsCorrectFormat()
        {
            // ARRANGE
            var clip = new VideoClip_KH
            {
                Code_KH = "VC001",
                RecordDate_KH = new DateTime(2024, 1, 15),
                Duration_KH = TimeSpan.FromHours(1).Add(TimeSpan.FromMinutes(30)),
                Theme_KH = "Комедия",
                Cost_KH = 1500.50m,
                ActorLastName_KH = "Иванов",
                ActorFirstName_KH = "Иван",
                ActorMiddleName_KH = "Иванович",
                ActorRole_KH = "Главная роль"
            };

            // ACT
            string result = clip.ToString();

            // ASSERT
            Assert.AreEqual("VC001,2024-01-15,01:30:00,Комедия,1500.50,Иванов,Иван,Иванович,Главная роль", result);
        }
    }
}