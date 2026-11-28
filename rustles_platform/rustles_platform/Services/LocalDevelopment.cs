using MaxRev.Gdal.Core;
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using OSGeo.GDAL;
using rustles.Infrastructure;
using rustles.Infrastructure.Model;

namespace rustles_platform.Services;

// Explicitly opted into by dev.sh. Never uses a configured production connection string.
public static class LocalDevelopment
{
    public static string Configure(WebApplicationBuilder builder)
    {
        if (!builder.Environment.IsDevelopment())
            throw new InvalidOperationException("Local development setup requires the Development environment.");
        var directory = Path.Combine(builder.Environment.ContentRootPath, ".dev");
        Directory.CreateDirectory(directory);
        builder.Configuration["ConnectionStrings:DefaultConnection"] = new SqliteConnectionStringBuilder
        {
            DataSource = Path.Combine(directory, "rustles.db")
        }.ToString();
        return directory;
    }

    public static async Task InitializeAsync(WebApplication app, string directory, string mode)
    {
        if (!app.Environment.IsDevelopment() || mode is not ("reset" or "preserve"))
            throw new InvalidOperationException("Expected a Development initialization mode of reset or preserve.");

        // Prepare external assets before touching the database. Publish the raster atomically.
        PrepareRaster(directory);
        await using var scope = app.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<UsersDataContext>();
        if (mode == "reset")
            await db.Database.EnsureDeletedAsync();
        await db.Database.MigrateAsync();
        if (mode == "preserve")
            return;

        var roles = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        Check(await roles.CreateAsync(new IdentityRole("TrustedTester")));
        var users = scope.ServiceProvider.GetRequiredService<UserManager<User>>();
        string[] names = ["Mira", "Sam", "Alex", "Jo", "Liv", "Eli", "Max", "Noor"];
        string[] bodies = ["Anyone else down by the lake tonight?", "We’re by the little jetty", "Bringing coffee.",
            "That café on the corner is still open", "Anyone recognise this song?", "Just got off the train",
            "Anyone up for a walk?", "The sky is ridiculous tonight"];
        var messages = new List<MunicipalityChatMessage>();
        for (var i = 0; i < names.Length; i++)
        {
            var email = $"{names[i].ToLowerInvariant()}@rustles.local";
            var user = new User { UserName = email, Email = email, EmailConfirmed = true, PermanentUsername = names[i] };
            Check(await users.CreateAsync(user, "RustlesDev123!"));
            Check(await users.AddToRoleAsync(user, "TrustedTester"));
            messages.Add(new MunicipalityChatMessage
            {
                MunicipalityName = "Jönköping", UserId = user.Id, DisplayName = names[i], Body = bodies[i],
                SentAt = DateTimeOffset.UtcNow.AddMinutes(-10 + i),
                ReplyToMessageId = i is 1 or 2 ? messages[0].Id : null
            });
        }
        db.MunicipalityChatMessages.AddRange(messages);
        for (var i = 1; i < messages.Count; i++)
            db.MunicipalityMessageReactions.Add(new MunicipalityMessageReaction
            {
                MunicipalityChatMessageId = messages[0].Id, UserId = messages[i].UserId, Emoji = "❤️"
            });
        await db.SaveChangesAsync();
        app.Logger.LogInformation("Local database reset and seeded with eight sample accounts and messages.");
    }

    private static void Check(IdentityResult result)
    {
        if (!result.Succeeded)
            throw new InvalidOperationException(string.Join("; ", result.Errors.Select(error => error.Description)));
    }

    public static string RasterPath(string directory)
    {
        var original = Path.Combine(AppContext.BaseDirectory, "Assets", "Municipality_5m_3006.tif");
        return File.Exists(original) ? original : Path.Combine(directory, "municipalities-100m.tif");
    }

    private static void PrepareRaster(string directory)
    {
        var path = RasterPath(directory);
        if (File.Exists(path)) return;
        Console.WriteLine("Preparing a 100m development municipality raster (cached for later launches)...");
        GdalBase.ConfigureAll();
        Gdal.UseExceptions();
        var sourcePath = Path.Combine(AppContext.BaseDirectory, "Assets", "kommun-lan-rike_aktuell.gpkg");
        using var source = Gdal.OpenEx(sourcePath, 4, null, null, null);
        using var options = new GDALRasterizeOptions([
            "-l", "kommun", "-a", "kommunkod", "-tr", "100", "100", "-a_nodata", "0",
            "-ot", "UInt16", "-of", "GTiff", "-co", "TILED=YES", "-co", "COMPRESS=DEFLATE"
        ]);
        var temporary = path + ".tmp";
        try
        {
            using (var raster = Gdal.wrapper_GDALRasterizeDestName(temporary, source, options, null, null))
            {
                if (raster is null) throw new InvalidOperationException("Could not create development raster.");
            }
            File.Move(temporary, path, true);
        }
        finally
        {
            if (File.Exists(temporary)) File.Delete(temporary);
        }
    }
}
