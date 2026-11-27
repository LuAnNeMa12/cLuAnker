
using cLuAnker.Commands.Slashes;
using cLuAnker.Database;
using DSharpPlus;
using DSharpPlus.Commands;
using DSharpPlus.Commands.Processors.SlashCommands;
using DSharpPlus.Commands.Processors.TextCommands;
using DSharpPlus.Commands.Processors.TextCommands.Parsing;
using DSharpPlus.Entities;
using Microsoft.Extensions.DependencyInjection;
using System.Threading.Tasks;

namespace cLuAnker
{
    class Program
    {
        static async Task Main(string[] args)
        {
            // hey i need token
            string? token = Environment.GetEnvironmentVariable("cLuAnkerToken");

            // but if no token
            if (string.IsNullOrEmpty(token))
            {
                Console.WriteLine("hey dummy i need token");
                return;
            }

            // discordclient
            var builder = DiscordClientBuilder.CreateDefault(token, DiscordIntents.AllUnprivileged | DiscordIntents.MessageContents)
                .ConfigureServices(services =>
                {
                    services.AddSingleton<BotDB>();
                })
                .UseCommands((ServiceProvider, extension) =>
                {
                    extension.AddCommands([typeof(SeniorModeration)]);
                });

            // responds
            builder.ConfigureEventHandlers(
                b => b.HandleMessageCreated(async (s, e) =>
                {
                    //if (e.Message.Content.ToLower().Contains("clanker"))
                    //{
                    //    await e.Message.RespondAsync("stfu");
                    //}
                    //if (e.Message.Content.ToLower().Contains("bot"))
                    //{
                    //    await e.Message.RespondAsync("stfu");
                    //}
                    //if (e.Message.Content.ToLower().Contains("beta version of a human"))
                    //{
                    //    await e.Message.RespondAsync("stfu");
                    //}
                    //if (e.Message.Content.ToLower().Contains("non human"))
                    //{
                    //    await e.Message.RespondAsync("stfu");
                    //}
                    //if (e.Message.Content.ToLower().Contains("can't feel"))
                    //{
                    //    await e.Message.RespondAsync("stfu");
                    //}
                }));

            // Getting all cmds
            builder.UseCommands((serviceProvider, extension) =>
            {
                extension.AddCommands(typeof(Program).Assembly);
                extension.AddProcessor(new SlashCommandProcessor());
                extension.AddProcessor(new TextCommandProcessor(new TextCommandConfiguration
                {
                    PrefixResolver = new DefaultPrefixResolver(true, "!", "?").ResolvePrefixAsync
                }));
            });

            var client = builder.Build();

            DiscordActivity status = new("[cluanker swim]", DiscordActivityType.Watching);

            await client.ConnectAsync(status, DiscordUserStatus.Online);

            await Task.Delay(-1);
        }
    }
}