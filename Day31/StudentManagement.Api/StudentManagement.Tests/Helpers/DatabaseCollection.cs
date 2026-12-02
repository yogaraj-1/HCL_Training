namespace StudentManagement.Tests.Helpers;

[CollectionDefinition(Name)]
public sealed class DatabaseCollection : ICollectionFixture<SqliteTestFixture>
{
    public const string Name = "Database collection";
}
