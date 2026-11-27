using DSharpPlus.Commands;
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
    public class SeniorModeration
    {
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
    }
}
