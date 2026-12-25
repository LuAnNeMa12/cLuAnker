using DSharpPlus.Commands;
using DSharpPlus.Commands.ContextChecks;
using DSharpPlus.Commands.Processors.SlashCommands;
using DSharpPlus.Commands.Processors.SlashCommands.Metadata;
using DSharpPlus.Commands.Trees.Metadata;
using DSharpPlus.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace cLuAnker.Commands.Slashes
{
    public class FunStuff
    {
        [Command("Chat")]
        [Description("Larp as the bot")]
        [AllowedProcessors(typeof(SlashCommandProcessor))]
        [InteractionInstallType(DiscordApplicationIntegrationType.GuildInstall)]
        [InteractionAllowedContexts(DiscordInteractionContextType.Guild)]
        public async Task Chat(SlashCommandContext ctx, string message, DiscordChannel channel, ulong messageId = 0, bool replyPing = false)
        {
            if (!ctx.Member.Permissions.HasPermission(DiscordPermission.ManageChannels))
            {
                await ctx.RespondAsync("<:error:1569848188419055767> You aren't sigma enough! (You lack permissions to run this command.)", ephemeral: true);
                return;
            }
            else if (!ctx.Member.Permissions.HasPermission(DiscordPermission.ManageGuild))
            {
                await ctx.RespondAsync("<:error:1569848188419055767> You aren't sigma enough! (You lack permissions to run this command.)", ephemeral: true);
                return;
            }
            else if (messageId == 0)
            {
                try
                {
                    await channel.SendMessageAsync(message);
                    Console.WriteLine($"{ctx.User.GlobalName} has chatted in {channel.Name} saying: \"{message}\"");
                    await ctx.RespondAsync("done :)", ephemeral: true);
                }
                catch (Exception ex)
                {
                    await ctx.RespondAsync($"<:error:1569848188419055767> Something screwed up while trying to larp: {ex.Message}", ephemeral: true);
                }
            }
            else
            {
                try
                {
                    DiscordMessage targetMessage = await channel.GetMessageAsync(messageId);

                    var replyBuilder = new DiscordMessageBuilder()
                        .WithContent(message)
                        .WithReply(targetMessage.Id, replyPing);

                    await channel.SendMessageAsync(replyBuilder);
                    Console.WriteLine($"{ctx.User.GlobalName} has replyed to a message({messageId}) in {channel.Name} saying: \"{message}\"");
                    await ctx.RespondAsync("done :)", ephemeral: true);
                }
                catch (Exception ex)
                {
                    await ctx.RespondAsync($"<:error:1569848188419055767> Failed to reply to message \"{messageId}\": {ex.Message}", ephemeral: true);
                }
            }
        }
        [Command("Larp")]
        [Description("Chat but user-sided woag")]
        [AllowedProcessors(typeof(SlashCommandProcessor))]
        [InteractionInstallType(DiscordApplicationIntegrationType.UserInstall)]
        [InteractionAllowedContexts(DiscordInteractionContextType.Guild, DiscordInteractionContextType.BotDM, DiscordInteractionContextType.PrivateChannel)]
        public async Task Larp(SlashCommandContext ctx, string message)
        {
            try
            {
                await ctx.RespondAsync($"{message}\n-# ||This was done via Larping||");
            }
            catch ( Exception ex )
            {
                await ctx.RespondAsync("<:error:1569848188419055767> Larping locally failed!: {ex.Message}", ephemeral: true);
            }
        }
        [Command("Roll")]
        [Description("Rolls a number from X to X!")]
        [AllowedProcessors(typeof(SlashCommandProcessor))]
        [InteractionInstallType(DiscordApplicationIntegrationType.UserInstall, DiscordApplicationIntegrationType.GuildInstall)]
        [InteractionAllowedContexts(DiscordInteractionContextType.Guild, DiscordInteractionContextType.BotDM, DiscordInteractionContextType.PrivateChannel)]
        public async Task Roll(SlashCommandContext ctx, int start, int end)
        {
            await ctx.RespondAsync("<:Information:1569848189358571550> Let's go gambling!");
            await Task.Delay(3500);
            try
            {
                Random rand = new Random();

                int result = rand.Next(start, end);

                var reply = new DiscordMessageBuilder()
                    .WithContent($"<:Information:1569848189358571550> The endless dice has spoken: {result}");

                await ctx.EditResponseAsync(reply);
            }
            catch (Exception ex)
            {
                await ctx.DeleteResponseAsync();
                await ctx.RespondAsync($"<:error:1569848188419055767> The endless dice exploded! Something went wrong! {ex.Message}", ephemeral: true);
            }
        }
        [Command("Mcs")]
        [Description("Ask the magic conch shell!")]
        [AllowedProcessors(typeof(SlashCommandProcessor))]
        [InteractionInstallType(DiscordApplicationIntegrationType.UserInstall, DiscordApplicationIntegrationType.GuildInstall)]
        [InteractionAllowedContexts(DiscordInteractionContextType.Guild, DiscordInteractionContextType.BotDM, DiscordInteractionContextType.PrivateChannel)]
        public async Task Mcs(SlashCommandContext ctx, string question)
        {
            await ctx.RespondAsync("<:Information:1569848189358571550> You ask the magic conch shell...");
            await Task.Delay(3500);
            try
            {
                string[] possibleResponses =
                [
                    "Maybe, someday.",
                    "Nothing.",
                    "No.",
                    "I don't think so.",
                    "Yes.",
                    "Try asking again.",
                    "In your dreams.",
                    "I doubt it.",
                    "I couldn't quite get that.",
                    "Nope.",
                    "Not at all.",
                    "Don't count on it.",
                    "Better not tell you now."
                ];

                string result = possibleResponses[Random.Shared.Next(possibleResponses.Length)];

                await ctx.EditResponseAsync($"> *Question: {question}*\nThe Magic Conch Shell says: \"{result}\"");
            }
            catch (Exception ex)
            {
                await ctx.FollowupAsync($"The Magic Conch failed to respond! {ex.Message}", true);
            }
        }
        [Command("Coin")]
        [Description("Throw a coin into the air")]
        [AllowedProcessors(typeof(SlashCommandProcessor))]
        [InteractionInstallType(DiscordApplicationIntegrationType.UserInstall, DiscordApplicationIntegrationType.GuildInstall)]
        [InteractionAllowedContexts(DiscordInteractionContextType.Guild, DiscordInteractionContextType.BotDM, DiscordInteractionContextType.PrivateChannel)]
        public async Task Coin(SlashCommandContext ctx)
        {
            await ctx.RespondAsync("<:Information:1569848189358571550> You throw a coin into the air...");
            await Task.Delay(3500);
            bool SPECIAL = Random.Shared.NextDouble() < 0.05;

            try
            {
                if (SPECIAL == true)
                {
                    await ctx.EditResponseAsync("<:Information:1569848189358571550> As the coin starts to fall, somebody shoots the coin and it RICOSHOTs. Machine.");
                }
                else if (Random.Shared.Next(2) == 0)
                {
                    await ctx.EditResponseAsync("<:Information:1569848189358571550> The coin lands in your non-existent hand. It was heads.");
                }
                else
                {
                    await ctx.EditResponseAsync("<:Information:1569848189358571550> The coin lands in your non-existent hand. It was tails.");
                }
            }
            catch (Exception ex)
            {
                await ctx.EditResponseAsync($"<:error:1569848188419055767> The coin turns black. ({ex.Message})");
            }
        }
    }
}
