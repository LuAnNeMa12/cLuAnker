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
    public class Other
    {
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
    }
}
