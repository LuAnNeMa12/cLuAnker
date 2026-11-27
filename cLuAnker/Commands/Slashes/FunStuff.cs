using DSharpPlus.Commands;
using DSharpPlus.Commands.ContextChecks;
using DSharpPlus.Commands.Processors.SlashCommands;
using DSharpPlus.Commands.Trees.Metadata;
using DSharpPlus.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace cLuAnker.Commands.Slashes
{
    public class FunStuff
    {
        [Command("Chat")]
        [Description("Larp as the bot")]
        [RequirePermissions(DiscordPermission.ManageChannels, DiscordPermission.ManageGuild)]
        [AllowedProcessors(typeof(SlashCommandProcessor))]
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
        [Command("Roll")]
        [Description("Rolls a number from X to X!")]
        [AllowedProcessors(typeof(SlashCommandProcessor))]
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
    }
}
