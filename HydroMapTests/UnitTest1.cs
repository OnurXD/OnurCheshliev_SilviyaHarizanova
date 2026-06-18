using HydroMap.Controllers;
using HydroMap.Data;
using HydroMap.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace HydroMapTests
{
    public class Tests
    {
        private MyContext context;
        private RiverController riverController;
        private DamController damController;
        private LakeController lakeController;

        [TearDown]
        public void Dispose()
        { context.Dispose(); }

        [SetUp]
        public void Setup()
        {
            var options = new DbContextOptionsBuilder<MyContext>()
                .UseInMemoryDatabase(databaseName: "HydroMapDb")
                .Options;

            context = new MyContext(options);
            context.Database.EnsureDeleted();
            context.Database.EnsureCreated();

            var river = new River
            {
                Id = 1,
                Name = "Dunav",
                RiverLength = 100,
                Flow = 20,
                HighWaterSeason = "spring"
            };
            var dam = new Dam
            {
                Id = 1,
                Name = "Pchelina",
                Depth = 150,
                Area = 100,
            };
            var lake = new Lake
            {
                Id = 1,
                Name = "Srebarna",
                Depth = 2,
                Area = 100,
                Origin = "Ne pishe"
            };

            context.Rivers.Add(river);
            context.Dams.Add(dam);
            context.Lakes.Add(lake);
            context.SaveChanges();

            riverController = new RiverController(context);
            damController = new DamController(context);
            lakeController = new LakeController(context);
        }

        [Test]
        public void GetAll_ReturnsRivers()
        {
            var result = riverController.GetAll();
            Assert.AreEqual(1, result.Count);
            Assert.AreEqual("Dunav", result[0].Name);
        }
        [Test]
        public void GetAll_ReturnsDams()
        {
            var result = damController.GetAll();
            Assert.AreEqual(1, result.Count);
            Assert.AreEqual("Pchelina", result[0].Name);
        }
        [Test]
        public void GetAll_ReturnsLakes()
        {
            var result = lakeController.GetAll();
            Assert.AreEqual(1, result.Count);
            Assert.AreEqual("Srebarna", result[0].Name);
        }
        [Test]
        public void Get_ValidId_ReturnsRiver()
        {
            var res = riverController.GetById(1);
            Assert.IsNotNull(res);
            Assert.AreEqual(100, res.RiverLength);
        }
        [Test]
        public void Get_ValidId_ReturnsDam()
        {
            var res = damController.GetById(1);
            Assert.IsNotNull(res);
            Assert.AreEqual(150, res.Depth);
        }
        [Test]
        public void Get_ValidId_ReturnsLake()
        {
            var res = lakeController.GetById(1);
            Assert.IsNotNull(res);
            Assert.AreEqual(2, res.Depth);
        }
        [Test]
        public void Get_InvalidIdForRiver_ReturnsNull()
        {
            var res = riverController.GetById(999);
            Assert.IsNull(res);
        }
        [Test]
        public void Get_InvalidIdForDam_ReturnsNull()
        {
            var res = damController.GetById(999);
            Assert.IsNull(res);
        }
        [Test]
        public void Get_InvalidIdForLake_ReturnsNull()
        {
            var res = lakeController.GetById(999);
            Assert.IsNull(res);
        }
        [Test]
        public void AddRiver_AddsSuccessfully()
        {
            River riverAdded = new River { Id = 2, Name = "Marica", RiverLength = 100, Flow = 20, HighWaterSeason = "spring" };
            riverController.Add(riverAdded);

            var added = context.Rivers.FirstOrDefault(r => r.Name == "Marica");
            Assert.AreEqual(20, added.Flow);
        }
        [Test]
        public void AddDam_AddsSuccessfully()
        {
            Dam damAdded = new Dam { Id = 2, Name = "Koprinka", Depth = 50, Area = 20 };
            damController.Add(damAdded);

            var added = context.Dams.FirstOrDefault(r => r.Name == "Koprinka");
            Assert.AreEqual(50, added.Depth);
        }
        [Test]
        public void AddLake_AddsSuccessfully()
        {
            Lake lakeAdded = new Lake { Id = 2, Name = "Okoto", Depth = 37, Area = 20, Origin = "lednikovo" };
            lakeController.Add(lakeAdded);

            var added = context.Lakes.FirstOrDefault(r => r.Name == "Okoto");
            Assert.AreEqual(20, added.Area);
        }
        [Test]
        public void UpdateRiver_ExistingRiver_UpdatedSuccessfully()
        {
            var originalRiver = new River { Id = 2, Name = "Marica", RiverLength = 100, Flow = 20, HighWaterSeason = "spring" };
            context.Rivers.Add(originalRiver);
            context.SaveChanges();
            var updatedRiver = new River { Id = 2, Name = "Marica", RiverLength = 101, Flow = 22, HighWaterSeason = "spring" };
            riverController.Update(updatedRiver);

            var updated = context.Rivers.FirstOrDefault(r => r.Id == 2);
            Assert.IsNotNull(updated);
            Assert.AreEqual(101, updated.RiverLength);
            Assert.AreEqual(22, updated.Flow);
        }
        [Test]
        public void UpdateDam_ExistingDam_UpdatedSuccessfully()
        {
            var originalDam = new Dam { Id = 2, Name = "Koprinka", Depth = 50, Area = 20 };
            context.Dams.Add(originalDam);
            context.SaveChanges();
            var updatedDam = new Dam { Id=2, Name ="Koprinka",Depth = 51, Area = 19 };
            damController.Update(updatedDam);

            var updated = context.Dams.FirstOrDefault(d => d.Id == 2);
            Assert.IsNotNull(updated);
            Assert.AreEqual(51, updated.Depth);
            Assert.AreEqual(19, updated.Area);
        }
        [Test]
        public void UpdateLake_ExistingLake_UpdatedSuccessfully()
        {
            var originalLake = new Lake { Id = 2, Name = "Okoto", Depth = 37, Area = 20, Origin = "lednikovo" };
            context.Lakes.Add(originalLake);
            context.SaveChanges();
            var updatedLake = new Lake { Id = 2, Name = "Okoto", Depth = 36, Area = 21, Origin = "lednikovo" };
            lakeController.Update(updatedLake);

            var updated = context.Lakes.FirstOrDefault(d => d.Id == 2);
            Assert.IsNotNull(updated);
            Assert.AreEqual(36, updated.Depth);
            Assert.AreEqual(21, updated.Area);
        }
        [Test]
        public void Delete_ExistingRiver_RemoveSuccessfully()
        {
            riverController.Delete(1);
            var deleted = context.Rivers.Find(1);
            Assert.IsNull(deleted);
        }
        [Test]
        public void Delete_ExistingDam_RemoveSuccessfully()
        {
            damController.Delete(1);
            var deleted = context.Dams.Find(1);
            Assert.IsNull(deleted);
        }
        [Test]
        public void Delete_ExistingLake_RemoveSuccessfully()
        {
            lakeController.Delete(1);
            var deleted = context.Lakes.Find(1);
            Assert.IsNull(deleted);
        }
    }
}