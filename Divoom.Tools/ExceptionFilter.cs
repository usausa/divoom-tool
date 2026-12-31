namespace Divoom.Tools;

using System.Text.Json;

using Divoom.Client;

using Smart.CommandLine.Hosting;

public sealed class ExceptionFilter : ICommandFilter
{
    public async ValueTask ExecuteAsync(CommandContext context, CommandDelegate next)
    {
        try
        {
            await next(context);
        }
        catch (Exception e) when (e is DivoomException or DivoomClientException or HttpRequestException or TaskCanceledException or IOException or UnauthorizedAccessException or JsonException or FormatException)
        {
            await Console.Error.WriteLineAsync(e.Message);
            context.ExitCode = 1;
        }
    }
}
