using CollaborativeCodeEditor.Domain.Users;
using CollaborativeCodeEditor.Infrastructure.Persistence.Repositories;
using FluentAssertions;

namespace CollaborativeCodeEditor.Infrastructure.Tests.Persistence;

public sealed class UserRepositoryTests
    : IClassFixture<TestDatabase>
{
    private readonly TestDatabase _database;

    public UserRepositoryTests(TestDatabase database)
    {
        _database = database;
    }

    private static string UniqueEmail()
   => $"user.{Guid.NewGuid():N}@example.com";

    [Fact]
    public async Task AddAsync_ShouldPersistUser()
    {
        await using var dbContext = _database.CreateDbContext();
        var repository =
            new UserRepository(dbContext);

        var userId = new UserId(Guid.NewGuid());
        var email = UniqueEmail();

        var user = User.Create(
            userId,
            DisplayName.Create("Test User"),
            Email.Create(email));

        await repository.AddAsync(user);

        await dbContext.SaveChangesAsync();

        var result = await repository.GetByIdAsync(userId);

        result.Should().NotBeNull();

        result!.Id.Should().Be(userId);
        result.Email.Value.Should().Be(email);
        result.DisplayName.Value.Should().Be("Test User");
    }
}