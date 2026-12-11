using ChatRoom.Data;
using ChatRoom.Tests.Common;

namespace ChatRoom.Tests
{
    public abstract class UnitTestsBase
    {
        protected TestDb testDb = null!;
        protected ApplicationDbContext dbContext = null!;

        [SetUp]
        public void SetUpBase()
        {
            // Every test gets its own seeded in-memory database.
            this.testDb = new TestDb();
            this.dbContext = this.testDb.CreateDbContext();
        }

        [TearDown]
        public void TearDownBase()
        {
            this.dbContext.Dispose();
        }

        /// <summary>
        /// Opens a fresh context, so assertions read what was saved rather than tracked entities.
        /// </summary>
        protected ApplicationDbContext CreateVerificationContext()
            => this.testDb.CreateDbContext();
    }
}
