using System.CommandLine.Help;

using Divoom.Tools;

using Smart.CommandLine.Hosting;

var builder = CommandHost.CreateBuilder(args);
builder.ConfigureCommands(commands =>
{
    commands.ConfigureRootCommand(root =>
    {
        root.WithDescription("Divoom client");
        root.Configure(static command =>
        {
            var help = command.Options.OfType<HelpOption>().First();
            help.Aliases.Remove("-h");
            help.Aliases.Remove("/h");
        });
    });

    commands.AddGlobalFilter<ExceptionFilter>();
    commands.AddCommands();
});

await using var host = builder.Build();
return await host.RunAsync();
