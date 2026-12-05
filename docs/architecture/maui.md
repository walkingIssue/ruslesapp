# MAUI and shared Razor infrastructure

The native scaffold is retained under `rustles.application`. Its separate `rustles.application.sln` contains the MAUI host and Shared Razor class library. It is not part of the Linux web solution or development launcher.

- `rustles.application/MainPage.xaml` hosts `Shared.Routes` in BlazorWebView. Its code-behind initializes that page.
- `MauiProgram.cs` registers the WebView, debug tools, fonts and the native IFormFactor implementation.
- `App.xaml` and its code-behind own native application/window startup.
- `Platforms/` contains Android, iOS, MacCatalyst, Windows and optional Tizen entrypoints/manifests.
- `Resources/` contains app icons, splash, font and raw asset infrastructure.
- `wwwroot/index.html` loads the WebView bridge, shared CSS and bundled isolated styles; `app.css` handles native safe areas.
- `rustles.application.Shared/Routes.razor` routes shared components; `Layout/MainLayout` supplies the shell; `Pages/Home` is a minimal scaffold status page.
- `Shared/Services/IFormFactor.cs` is the native/browser device abstraction; the native implementation is `Services/FormFactor.cs`.
- The Shared project is a Razor class library, keeping Razor components reusable across hosts. It does **not yet contain the active platform chat**. Authentication, native HTTP/session handling, location adapters and sharing the platform feature are future integration work.

Counter, Weather, the obsolete DebugChat prototype, template navigation and Bootstrap copies have been removed. The old Shared-library web host is removed; the production-intended web application is `rustles_platform`.

Build the Shared project independently with `dotnet build rustles.application/rustles.application.Shared/rustles.application.Shared.csproj`. Native targets retain their existing .NET 9 configuration and require the appropriate MAUI workload and platform toolchain; a web build does not verify native packaging. Any new background development service must be covered by the root `stop.sh`.
