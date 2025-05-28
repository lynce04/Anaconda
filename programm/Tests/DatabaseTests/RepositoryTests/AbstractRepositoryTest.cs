using Conda_AI.Database;
using Conda_AI.Database.Repositories;
using Conda_AI.Model;
using SQLite;

namespace Tests.DatabaseTests.RepositoryTests
{
    public class AbstractRepositoryTest
    {
        private static readonly DatabaseConnection _dbConnection = TestsUtils.GetDatabaseConnection();
        private static readonly ExampleRepository _repo = new ExampleRepository(_dbConnection);

        [Fact]
        public async Task AssertTableIsCreated()
        {
            TestsUtils.CleanUpDatabase();

            List<ExampleModel> res = null;
            await _repo.InitAsync()
                .ContinueWith(async task =>
                {
                    res = await _dbConnection.Database.QueryAsync<ExampleModel>("SELECT * FROM ExampleTable");
                    Assert.NotNull(res);
                });
        }

        [Fact]
        public async Task AssertAllRowsAreFetched()
        {
            TestsUtils.CleanUpDatabase(); // Ensure the database is clean before the test
            await _dbConnection.Database.ExecuteAsync("INSERT INTO ExampleModel (name) VALUES (`TestName`)")
                .ContinueWith(async task =>
                {
                    var res = await _repo.GetAllAsync();
                    Assert.Single(res);
                });
        }
    }

    [Table("ExampleTable")]
    public class ExampleModel : IIdentifiableModel
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }
        [NotNull, MaxLength(100)]
        public string Name { get; set; } = string.Empty;
        public int GetIdentifier() => Id;
    }

    public class ExampleRepository : AbstractRepository<ExampleModel>
    {
        public ExampleRepository(DatabaseConnection databaseConnection) : base(databaseConnection)
        { }
    }
}
