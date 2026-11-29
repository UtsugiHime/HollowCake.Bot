# HollowCake.Bot

HollowCake.Bot provides .NET libraries for building Discord bots.

- **HollowCake.Bot.Core** contains framework-independent utilities for bot exceptions, enum metadata, and RGB colors.
- **HollowCake.Bot.NetCord** is a lightweight NetCord wrapper for handling commands, component interactions, and modal submissions.

## Features

- Log diagnostic exceptions and show users a separate error message.
- Send, defer, edit, and follow up on interaction responses.
- Read required and optional modal fields by custom ID, including typed enum selections and file uploads.
- Build menus, radio groups, and checkbox groups from enum members and their display metadata.

## Requirements and installation

Both packages target .NET 10. The solution uses C# 14, and the wrapper targets NetCord `1.0.0-beta.30`.

Install the desired package from NuGet. `HollowCake.Bot.NetCord` automatically includes `HollowCake.Bot.Core` as a dependency.

```sh
dotnet add package HollowCake.Bot.Core --version 0.1.0-preview.1
dotnet add package HollowCake.Bot.NetCord --version 0.1.0-preview.1
```

## Usage

In a .NET Generic Host with your Discord bot token configured, register the gateway and interaction services. Both HollowCake registration methods wire up the response service and error handler.

```csharp
using HollowCake.Bot.NetCord.Extensions;
using Microsoft.Extensions.Hosting;
using NetCord;
using NetCord.Hosting.Gateway;
using NetCord.Hosting.Services;
using NetCord.Services.ComponentInteractions;

var builder = Host.CreateApplicationBuilder(args);
builder.Services.AddDiscordGateway();
builder.Services.AddHollowCakeApplicationCommands();
builder.Services.AddHollowCakeComponentInteractions<ModalInteraction, ModalInteractionContext>();

using var host = builder.Build();
host.AddModules(typeof(ProfileModule).Assembly);
await host.RunAsync();
```

For a modal with custom ID `preview-name`, put the `display-name` text input inside a label. `GetText` rejects a missing or blank field. For application-specific validation, the handler logs the exception message and displays the text supplied to `WithUserMessage`.

```csharp
using HollowCake.Bot.Core.Exceptions;
using HollowCake.Bot.NetCord.Extensions;
using HollowCake.Bot.NetCord.Responses;
using NetCord.Services.ComponentInteractions;

public class ProfileModule(ResponseService responses) : ComponentInteractionModule<ModalInteractionContext>
{
    [ComponentInteraction("preview-name")]
    public async Task PreviewNameAsync()
    {
        var modal = Context.Interaction;
        var name = modal.GetText("display-name").Trim();
        if (name.Length > 32)
            throw new BotInvalidInputException("Submitted display name exceeds 32 characters.")
                .WithUserMessage("Use at most 32 characters for your display name.");

        await responses.RespondAsync(modal, $"Display name preview: {name}", ephemeral: true);
    }
}
```

For a command that generates a report, defer before starting the work and edit the original reply when the text is ready.

```csharp
await responses.DeferAsync(Context.Interaction, ephemeral: true);
var report = await GenerateReportAsync();
await responses.ModifyResponseAsync(Context.Interaction, report);
```

Licensed under the [MIT License](LICENSE).
