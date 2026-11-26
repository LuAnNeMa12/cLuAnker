using DSharpPlus.Commands;
using DSharpPlus.Commands.ContextChecks;
using DSharpPlus.Commands.Processors.SlashCommands;
using DSharpPlus.Commands.Processors.SlashCommands.ArgumentModifiers;
using DSharpPlus.Commands.Processors.TextCommands;
using DSharpPlus.Commands.Trees.Metadata;
using DSharpPlus.Entities;
using DSharpPlus.Interactivity;
using Microsoft.Extensions.Caching.Memory;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Linq.Expressions;
using System.Security;
using System.Text;
using System.Threading.Channels;
using System.Threading.Tasks;

namespace cLuAnker.Commands
{
    public class SlashCommands
    {
        [Command("Help")]
        [Description("View a list of commands")]
        [AllowedProcessors(typeof(SlashCommandProcessor))]
        public async Task Help(SlashCommandContext ctx)
        {
            var embed = new DiscordEmbedBuilder()
                .WithTitle("cLuAnker Command List")
                .WithDescription("Here, you can find all commands.")
                .WithColor(DiscordColor.Orange)
                .AddField("!/help", "Shows this!")
                .AddField("!/ping", "Check latency or \'get ping information\'.")
                .AddField("!pong", "why")
                .AddField("!parry", "+PARRY")
                .AddField("!opendoor", "8-3")
                .AddField("/theirRank", "Prints the member's permission in numbers. Usage: /theirRank (member)")
                .AddField("/chat", "Send a message as the bot. Usage: /chat (message) (messageId?) (replyPing?)")
                .AddField("/silence", "Times out the specific member with a duration. Usage: /silence (member) (durationInSeconds?) (reason?)")
                .AddField("/unsilence", "Untimeouts a timed out member. Usage: /unsilence (member)")
                .AddField("/blam", "Kicks a member from the server. Usage: /blam (member) (reason?) (DmMember?)")
                .AddField("/slime", "Bans a member from the server. Usage: /slime (member) (deleteDurationInHour?) (reason?) (DmMember?)")
                .AddField("/pardon", "Unbans a banned member from the server. Usage: /pardon (memberId) (reason?)")
                .AddField("/roll", "Rolls a number from X to X! Usage: /roll (start) (end)")
                .WithFooter("\'?\' = optional, \'!\' = prefix, \'/\' = command");

            var builder = new DiscordInteractionResponseBuilder()
                .AddEmbed(embed)
                .AsEphemeral(true);

            await ctx.RespondAsync(builder);
        }
        [Command("Ping")]
        [Description("Get ping information")]
        [AllowedProcessors(typeof(SlashCommandProcessor))]
        public async Task Ping(SlashCommandContext ctx)
        {
            var StartTime = DateTime.UtcNow;

            var latency = (int)(DateTime.UtcNow - StartTime).TotalMilliseconds;
            await ctx.RespondAsync($"<:checkmark:1569848187622006994> pong! ({latency} ms)");
        }
        [Command("TheirRank")]
        [Description("Prints the user permission in \'numbers\'.")]
        [AllowedProcessors(typeof(SlashCommandProcessor))]
        public async Task TheirRank(SlashCommandContext ctx, DiscordMember member)
        {
            try
            {
                member ??= ctx.Member;
                var channelPerms = ctx.Channel.PermissionsFor(member);
                string memberPerms = member.Permissions.ToString();
                string channelPerm = channelPerms.ToString();

                var embed = new DiscordEmbedBuilder()
                    .WithTitle($"{member.DisplayName}'s perms are:")
                    .WithColor(DiscordColor.Azure)
                    .AddField("for the whole server?", $"```\n{memberPerms}\n```")
                    .AddField($"in #{ctx.Channel.Name} tho?", $"```\n{channelPerm}\n```")
                    .WithFooter("Maybe use that link to figure out what these numbers mean")
                    .WithUrl("https://cordbase.gg/tools/permissions-calculator");

                await ctx.RespondAsync(embed: embed);
            }
            catch (Exception ex)
            {
                await ctx.RespondAsync($"<:error:1569848188419055767> Something went wrong! {ex.Message}", ephemeral: true);
            }
        }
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
        [Command("Silence")]
        [Description("Timeout Member with a Specific Time")]
        [AllowedProcessors(typeof(SlashCommandProcessor))]
        public async Task Silence(SlashCommandContext ctx, DiscordMember member, int durationInSeconds = 30, string reason = null)
        {
            DiscordMember thisBot = await ctx.Guild.GetMemberAsync(ctx.Client.CurrentUser.Id);

            if (!ctx.Member.Permissions.HasPermission(DiscordPermission.ModerateMembers))
            {
                await ctx.RespondAsync("<:error:1569848188419055767> You aren't sigma enough! (You lack permissions to run this command.)", ephemeral: true);
                return;
            }
            else if (member.IsOwner)
            {
                await ctx.RespondAsync("<:error:1569848188419055767> you can't silence the server owner dummy", ephemeral: true);
                return;
            }
            else if (member.Id == ctx.Client.CurrentUser.Id)
            {
                await ctx.RespondAsync("<:error:1569848188419055767><:error:1569848188419055767><:error:1569848188419055767> do you think i'm stupid", ephemeral: true);
                return;
            }
            else if (member.Hierarchy >= thisBot.Hierarchy)
            {
                await ctx.RespondAsync("<:error:1569848188419055767> The target has more aura than the bot! (is member role higher than bot or equal to the bot in hierarchy?)", ephemeral: true);
                return;
            }
            else if (member.Hierarchy >= ctx.Member.Hierarchy)
            {
                await ctx.RespondAsync("<:error:1569848188419055767> The target has more aura than you! (Moderation priority is lower than target.)", ephemeral: true);
                return;
            }
            else try
                {
                    DateTimeOffset timeOffset = DateTimeOffset.UtcNow.AddSeconds(durationInSeconds);
                    await member.TimeoutAsync(timeOffset, reason);
                    await ctx.RespondAsync($"<:checkmark:1569848187622006994> {member.DisplayName} has been silenced for {durationInSeconds}s", ephemeral: true);
                }
                catch (Exception ex)
                {
                    await ctx.RespondAsync($"<:error:1569848188419055767> Something screwed up when trying to silence {member.DisplayName}: {ex.Message}", ephemeral: true);
                }


        }
        [Command("Unsilence")]
        [Description("Untimeout muted member")]
        [AllowedProcessors(typeof(SlashCommandProcessor))]
        public async Task Unsilence(SlashCommandContext ctx, DiscordMember member)
        {
            if (!ctx.Member.Permissions.HasPermission(DiscordPermission.ModerateMembers))
            {
                await ctx.RespondAsync("<:error:1569848188419055767> You aren't sigma enough! (You lack permissions to run this command.)", ephemeral: true);
                return;
            }
            else if (member.IsTimedOut == false)
            {
                await ctx.RespondAsync($"<:Information:1569848189358571550> {member.DisplayName} isn't timed out idiot", ephemeral: true);
            }
            else try
                {
                    await member.TimeoutAsync(null);
                    await ctx.RespondAsync($"<:checkmark:1569848187622006994> {member.DisplayName} was unsilenced.", ephemeral: true);
                }
                catch (Exception ex)
                {
                    await ctx.RespondAsync($"<:error:1569848188419055767> Something screwed up when trying to unsilence {member.DisplayName}: {ex.Message}", ephemeral: true);
                }
        }
        [Command("Blam")]
        [Description("Kick a member")]
        [AllowedProcessors(typeof(SlashCommandProcessor))]
        public async Task Blam(SlashCommandContext ctx, DiscordMember member, string reason = null, bool DmMember = false)
        {
            if (!ctx.Member.Permissions.HasPermission(DiscordPermission.KickMembers))
            {
                await ctx.RespondAsync("<:error:1569848188419055767> You aren't sigma enough! (You lack permissions to run this command.)", ephemeral: true);
                return;
            }
            else try
                {
                    if (DmMember == true)
                    {
                        await member.SendMessageAsync($"<:warning:1569848208153387098> You were BLAMMED from {ctx.Guild.Name}\nReason:{reason}");
                    }
                    await member.RemoveAsync(reason);
                    await ctx.RespondAsync($"<:checkmark:1569848187622006994> {member.DisplayName}({member.Username}) was blammed for {reason}", ephemeral: true);
                }
                catch (Exception ex)
                {
                    await ctx.RespondAsync($"<:error:1569848188419055767> Something screwed up when trying to blam {member.DisplayName}({member.Username}): {ex.Message}", ephemeral: true);
                }
        }
        [Command("Slime")]
        [Description("Ban a member from the server")]
        [AllowedProcessors(typeof(SlashCommandProcessor))]
        public async Task Slime(SlashCommandContext ctx, DiscordMember member, int deleteDurationInHour = 2, string reason = null, bool DmMember = false)
        {
            if (!ctx.Member.Permissions.HasPermission(DiscordPermission.BanMembers))
            {
                await ctx.RespondAsync("<:error:1569848188419055767> You aren't sigma enough! (You lack permissions to run this command.)", ephemeral: true);
                return;
            }
            else try
                {
                    TimeSpan hourDuration = TimeSpan.FromHours(deleteDurationInHour);
                    if (DmMember == true)
                    {
                        await member.SendMessageAsync($"<:warning:1569848208153387098> You were slimed out from {ctx.Guild.Name}\nReason:{reason}\nYou cannot come back from {ctx.Guild.Name} until a moderator unslimes you out.");
                    }
                    await member.BanAsync(hourDuration, reason);
                    await ctx.RespondAsync($"<:checkmark:1569848187622006994> {member.DisplayName}({member.Username}) was lowkey slimed out for {reason}, Their messages have been deleted for the past {deleteDurationInHour}hour(s).", ephemeral: true);
                }
                catch (Exception ex)
                {
                    await ctx.RespondAsync($"<:error:1569848188419055767> Something screwed up when trying to slime out {member.DisplayName}({member.Username}): {ex.Message}", ephemeral: true);

                }
        }
        [Command("Pardon")]
        [Description("Unbans a banned member")]
        [AllowedProcessors(typeof(SlashCommandProcessor))]
        public async Task Pardon(SlashCommandContext ctx, ulong memberId, string reason = null)
        {
            if (!ctx.Member.Permissions.HasPermission(DiscordPermission.BanMembers))
            {
                await ctx.RespondAsync("<:error:1569848188419055767> You aren't sigma enough! (You lack permissions to run this command.)", ephemeral: true);
                return;
            }
            else try
                {
                    await ctx.Guild.UnbanMemberAsync(memberId, reason);
                    await ctx.RespondAsync($"<:checkmark:1569848187622006994> The User ID {memberId} was pardoned successfully", ephemeral: true);
                }
                catch (Exception ex)
                {
                    await ctx.RespondAsync($"<:error:1569848188419055767> Something went wrong trying to pardon {memberId}: {ex.Message}", ephemeral: true);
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
