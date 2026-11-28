using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using rustles.Infrastructure;
using rustles.Infrastructure.Model;
using rustles_platform.Services;

namespace rustles_platform.tests.Services;

public sealed class LocalDevelopmentTests
{
    [Fact]
    public void Local_setup_refuses_production()
    {
        var builder = WebApplication.CreateBuilder(new WebApplicationOptions { EnvironmentName = "Production" });
        Assert.Throws<InvalidOperationException>(() => LocalDevelopment.Configure(builder));
    }

    [Fact]
    public async Task Reset_seeds_and_preserve_keeps_changes_in_an_isolated_database()
    {
        var root = Directory.CreateTempSubdirectory("rustles-dev-test-").FullName;
        try
        {
            var builder = WebApplication.CreateBuilder(new WebApplicationOptions
            {
                EnvironmentName = "Development", ContentRootPath = root
            });
            builder.Configuration["ConnectionStrings:DefaultConnection"] = "Data Source=must-not-touch.db";
            var directory = LocalDevelopment.Configure(builder);
            var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")!;
            Assert.Equal(Path.Combine(root, ".dev", "rustles.db"), new SqliteConnectionStringBuilder(connectionString).DataSource);
            // Raster preparation is covered by the launcher smoke test; these tests exercise migrations/data lifecycle.
            await File.WriteAllTextAsync(Path.Combine(directory, "municipalities-100m.tif"), "cached fixture");
            builder.Services.AddDbContext<UsersDataContext>(options => options.UseSqlite(connectionString));
            builder.Services.AddIdentityCore<User>(options => options.Stores.SchemaVersion = IdentitySchemaVersions.Version3)
                .AddRoles<IdentityRole>().AddEntityFrameworkStores<UsersDataContext>();
            await using var app = builder.Build();

            await LocalDevelopment.InitializeAsync(app, directory, "preserve");
            await using (var scope = app.Services.CreateAsyncScope())
                Assert.Empty(await scope.ServiceProvider.GetRequiredService<UsersDataContext>().Users.ToListAsync());

            await LocalDevelopment.InitializeAsync(app, directory, "reset");
            string originalUserId;
            await using (var scope = app.Services.CreateAsyncScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<UsersDataContext>();
                Assert.Equal(8, await db.Users.CountAsync());
                Assert.Equal(8, await db.MunicipalityChatMessages.CountAsync());
                Assert.Equal(2, await db.MunicipalityChatMessages.CountAsync(message => message.ReplyToMessageId != null));
                Assert.Equal(7, await db.MunicipalityMessageReactions.CountAsync());
                var users = scope.ServiceProvider.GetRequiredService<UserManager<User>>();
                var mira = (await users.FindByEmailAsync("mira@rustles.local"))!;
                originalUserId = mira.Id;
                Assert.True(await users.CheckPasswordAsync(mira, "RustlesDev123!"));
                Assert.True(mira.EmailConfirmed);
                Assert.True(await users.IsInRoleAsync(mira, "TrustedTester"));
                mira.PermanentUsername = "Keep this edit";
                await db.SaveChangesAsync();
            }

            await LocalDevelopment.InitializeAsync(app, directory, "preserve");
            await using (var scope = app.Services.CreateAsyncScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<UsersDataContext>();
                Assert.Equal("Keep this edit", (await db.Users.FindAsync(originalUserId))!.PermanentUsername);
            }
            await Assert.ThrowsAsync<InvalidOperationException>(() => LocalDevelopment.InitializeAsync(app, directory, "invalid"));
            await LocalDevelopment.InitializeAsync(app, directory, "reset");
            await using (var scope = app.Services.CreateAsyncScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<UsersDataContext>();
                Assert.Null(await db.Users.FindAsync(originalUserId));
                Assert.Equal(8, await db.Users.CountAsync());
                Assert.Equal(8, await db.MunicipalityChatMessages.CountAsync());
            }
        }
        finally
        {
            SqliteConnection.ClearAllPools();
            Directory.Delete(root, recursive: true);
        }
    }
}
