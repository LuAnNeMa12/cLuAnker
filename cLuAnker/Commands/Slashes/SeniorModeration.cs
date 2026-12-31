using cLuAnker.Database;
using DSharpPlus.Commands;
using DSharpPlus.Commands.Processors.SlashCommands;
using DSharpPlus.Commands.Trees.Metadata;
using DSharpPlus.Entities;
using DSharpPlus.Exceptions;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace cLuAnker.Commands.Slashes
{
    public class SeniorModeration
    {
        private readonly BotDB _db;

        public SeniorModeration(BotDB db)
        {
            _db = db;
        }
        [Command("Warn")]
        [Description("Warn a user")]
        [AllowedProcessors(typeof(SlashCommandProcessor))]
        public async Task Warn(SlashCommandContext ctx, DiscordUser user, string reason, bool DmUser = false)
        {
            if (ctx.Guild == null)
            {
                await ctx.RespondAsync("<:error:1569848188419055767> Server was null!", ephemeral: true);
                return;
            }
            else if (!ctx.Member.Permissions.HasPermission(DiscordPermission.ModerateMembers))
            {
                await ctx.RespondAsync("<:error:1569848188419055767> You aren't sigma enough! (You lack permissions to run this command.)", ephemeral: true);
                return;
            }
            else if (user.Id == ctx.Client.CurrentUser.Id)
            {
                await ctx.RespondAsync("<:error:1569848188419055767><:error:1569848188419055767><:error:1569848188419055767> do you think i'm stupid", ephemeral: true);
                return;
            }
            var reasons = await _db.GetWarningsAsync(ctx.Guild.Id, user.Id);
            try
            {
                await _db.AddWarningAsync(ctx.Guild.Id, user.Id, reason);
                if (DmUser == true)
                {
                    await user.SendMessageAsync($"<:warning:1569848208153387098> You have been warned from {ctx.Guild.Name} for the following reason: \"{reason}\". You have {reasons.Count + 1} warning(s).");
                }
                await ctx.RespondAsync($"<:checkmark:1569848187622006994> {user.GlobalName}({user.Username}) was warned for the following reason: \"{reason}\". They have {reasons.Count + 1} warning(s).");
            }
            catch (Exception ex)
            {
                await ctx.RespondAsync($"<:error:1569848188419055767> Something screwed up when trying to warn {user.Username}! {ex.Message}", ephemeral: true);
            }
        }
        [Command("ClearWarnings")]
        [Description("Clears all of a user's warnings")]
        [AllowedProcessors(typeof(SlashCommandProcessor))]
        public async Task ClearWarnings(SlashCommandContext ctx, DiscordUser user)
        {
            if (ctx.Guild == null)
            {
                await ctx.RespondAsync("<:error:1569848188419055767> Server was null!", ephemeral: true);
                return;
            }
            else if (!ctx.Member.Permissions.HasPermission(DiscordPermission.ModerateMembers))
            {
                await ctx.RespondAsync("<:error:1569848188419055767> You aren't sigma enough! (You lack permissions to run this command.)", ephemeral: true);
                return;
            }
            else try
            {
                int deletedCount = await _db.ClearWarningsAsync(ctx.Guild.Id, user.Id);

                if (deletedCount == 0)
                {
                    await ctx.RespondAsync($"<:Information:1569848189358571550> {user.Username} had no warnings to clear.");
                    return;
                }

                await ctx.RespondAsync($"<:checkmark:1569848187622006994> Cleared {deletedCount} warning(s) for {user.Username}!", ephemeral: true);
            }
            catch (Exception ex)
            {
                await ctx.RespondAsync($"Something screwed up when trying to clear warnings! {ex.Message}", ephemeral: true);
            }
        }
        [Command("Warnings")]
        [Description("View a user's warnings")]
        [AllowedProcessors(typeof(SlashCommandProcessor))]
        public async Task Warnings(SlashCommandContext ctx, DiscordUser user)
        {
            if (ctx.Guild == null)
            {
                await ctx.RespondAsync("<:error:1569848188419055767> Server was null!", ephemeral: true);
                return;
            }
            else if (!ctx.Member.Permissions.HasPermission(DiscordPermission.ModerateMembers))
            {
                await ctx.RespondAsync("<:error:1569848188419055767> You aren't sigma enough! (You lack permissions to run this command.)", ephemeral: true);
                return;
            }
            var reasons = await _db.GetWarningsAsync(ctx.Guild.Id, user.Id);
            if (reasons.Count == 0)
            {
                await ctx.RespondAsync("<:Information:1569848189358571550> User has no warnings!");
                return;
            }
            try
            {
                var formatted = string.Join("\n", reasons.Select((r, i) => $"**{i + 1}. **{r}"));
                await ctx.RespondAsync($"Warnings for {user.Username}({reasons.Count}):\n{formatted}");
            }
            catch (Exception ex)
            {
                await ctx.RespondAsync($"Something screwed up when trying to view warnings! {ex.Message}", ephemeral: true);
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
                await ctx.RespondAsync($"<:checkmark:1569848187622006994> {member.DisplayName} has been silenced for {durationInSeconds}s");
            }
            catch (UnauthorizedException)
            {
                await ctx.RespondAsync("<:error:1569848188419055767> I don't work under the peasant treatment, give me the king's crown bud. (Bot doesn't have sufficient permission)", ephemeral: true);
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
                await ctx.RespondAsync($"<:checkmark:1569848187622006994> {member.DisplayName} was unsilenced.");
            }
            catch (UnauthorizedException)
            {
                await ctx.RespondAsync("<:error:1569848188419055767> I don't work under the peasant treatment, give me the king's crown bud. (Bot doesn't have sufficient permission)", ephemeral: true);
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
            DiscordMember thisBot = await ctx.Guild.GetMemberAsync(ctx.Client.CurrentUser.Id);
            if (!ctx.Member.Permissions.HasPermission(DiscordPermission.KickMembers))
            {
                await ctx.RespondAsync("<:error:1569848188419055767> You aren't sigma enough! (You lack permissions to run this command.)", ephemeral: true);
                return;
            }
            else if (member.IsOwner)
            {
                await ctx.RespondAsync("<:error:1569848188419055767> you can't blam the server owner dummy", ephemeral: true);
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
                if (DmMember == true)
                {
                    await member.SendMessageAsync($"<:warning:1569848208153387098> You were BLAMMED from {ctx.Guild.Name}\nReason:{reason}");
                }
                await member.RemoveAsync(reason);
                await ctx.RespondAsync($"<:checkmark:1569848187622006994> {member.DisplayName}({member.Username}) was blammed for the following reason: \"{reason}\"");
            }
            catch (UnauthorizedException)
            {
                await ctx.RespondAsync("<:error:1569848188419055767> I don't work under the peasant treatment, give me the king's crown bud. (Bot doesn't have sufficient permission)", ephemeral: true);
            }
            catch (Exception ex)
            {
                await ctx.RespondAsync($"<:error:1569848188419055767> Something screwed up when trying to blam {member.DisplayName}({member.Username}): {ex.Message}", ephemeral: true);
            }
        }
        [Command("Slime")]
        [Description("Ban a member from the server")]
        [AllowedProcessors(typeof(SlashCommandProcessor))]
        public async Task Slime(SlashCommandContext ctx, DiscordUser user, int deleteDurationInHour = 2, string reason = null, bool DmMember = false)
        {
            if (ctx.Guild == null)
            {
                await ctx.RespondAsync("<:error:1569848188419055767> You're not in the aura-farming gym! (You need to be in a server to use this command", ephemeral: true);
                return;
            }
            if (!ctx.Member.Permissions.HasPermission(DiscordPermission.BanMembers))
            {
                await ctx.RespondAsync("<:error:1569848188419055767> You aren't sigma enough! (You lack permissions to run this command.)", ephemeral: true);
                return;
            }
            DiscordMember thisBot = await ctx.Guild.GetMemberAsync(ctx.Client.CurrentUser.Id);
            DiscordMember member = await ctx.Guild.GetMemberAsync(user.Id);
            TimeSpan hourDuration = TimeSpan.FromHours(deleteDurationInHour);
            try
            {
                if (member.IsOwner)
                {
                    await ctx.RespondAsync("<:error:1569848188419055767> you can't slime out the server owner dummy", ephemeral: true);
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
                if (DmMember == true && member != null)
                {
                    await member.SendMessageAsync($"<:warning:1569848208153387098> You were slimed out from {ctx.Guild.Name}\nReason:{reason}\nYou cannot come back from {ctx.Guild.Name} until a moderator pardons you.");
                }
                await member.BanAsync(hourDuration, reason);
                await ctx.RespondAsync($"<:checkmark:1569848187622006994> {member.DisplayName}({member.Username}) was lowkey slimed out for the following reason: \"{reason}\", Their messages have been deleted for the past {deleteDurationInHour}hour(s).");
            }
            catch (NotFoundException)
            {
                await ctx.Guild.BanMemberAsync(user.Id, hourDuration, reason);
                if (DmMember == true)
                {
                    await ctx.RespondAsync($"<:checkmark:1569848187622006994> {user.GlobalName}({user.Username}) was lowkey slimed out for the following reason: \"{reason}\", Their messages have been deleted for the past {deleteDurationInHour}hour(s).\n-# This user wasn't in {ctx.Guild.Name} so they couldn't be DM'd.");
                }
                else
                {
                    await ctx.RespondAsync($"<:checkmark:1569848187622006994> {user.GlobalName}({user.Username}) was lowkey slimed out for the following reason: \"{reason}\", Their messages have been deleted for the past {deleteDurationInHour}hour(s).");
                }
            }
            catch (UnauthorizedException)
            {
                await ctx.RespondAsync("<:error:1569848188419055767> I don't work under the peasant treatment, give me the king's crown bud. (Bot doesn't have sufficient permission)", ephemeral: true);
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
                await ctx.RespondAsync($"<:checkmark:1569848187622006994> The User ID {memberId} was pardoned successfully");
            }
            catch (UnauthorizedException)
            {
                await ctx.RespondAsync("<:error:1569848188419055767> I don't work under the peasant treatment, give me the king's crown bud. (Bot doesn't have sufficient permission)", ephemeral: true);
            }
            catch (Exception ex)
            {
                await ctx.RespondAsync($"<:error:1569848188419055767> Something went wrong trying to pardon {memberId}: {ex.Message}", ephemeral: true);
            }
        }
    }
}
