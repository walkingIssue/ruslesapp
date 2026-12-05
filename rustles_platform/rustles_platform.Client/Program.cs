using rustles_platform.Client.Shared.Http;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Microsoft.AspNetCore.SignalR.Client;

using rustles_platform.Client.Features.Chat.Services.Abstractions;
using rustles_platform.Client.Features.Chat.Services.Api;
using rustles_platform.Client.Features.Chat.Services.ChatSession;
using rustles_platform.Client.Features.Chat.Services.Geolocation;

var builder = WebAssemblyHostBuilder.CreateDefault(args);

builder.Services.AddScoped<AuthenticatedApi>();
builder.Services.AddAuthorizationCore();
builder.Services.AddCascadingAuthenticationState();
builder.Services.AddAuthenticationStateDeserialization();
builder.Services.AddScoped<HttpClient>(p => new HttpClient() { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress, UriKind.Absolute) });
builder.Services.AddScoped<HubConnectionBuilder>(p => new HubConnectionBuilder());
builder.Services.AddScoped<IGeolocation, Geolocation>();
builder.Services.AddScoped<IRustlesGeoApi, RustlesGeoApi>();
builder.Services.AddTransient<IChatSession, MunipSession>();
builder.Services.AddTransient<IChatOrchestrator, ChatOrchestrator>();


await builder.Build().RunAsync();
