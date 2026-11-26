using DSharpPlus.Commands;
using DSharpPlus.Commands.Processors.SlashCommands;
using DSharpPlus.Commands.Processors.TextCommands;
using DSharpPlus.Commands.Trees.Metadata;
using DSharpPlus.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace cLuAnker.Commands
{
    public class PrefixCommands
    {
        [Command("help")]
        [AllowedProcessors(typeof(TextCommandProcessor))]
        public async Task Help(TextCommandContext ctx)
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
                .AddEmbed(embed);

            await ctx.RespondAsync(builder);
        }

        [Command("ping")]
        [Description("original right? responds with pong and ping info stuff!")]
        [AllowedProcessors(typeof(TextCommandProcessor))]
        public async Task Ping(TextCommandContext ctx)
        {
            var StartTime = DateTime.UtcNow;

            var latency = (int)(DateTime.UtcNow - StartTime).TotalMilliseconds;
            await ctx.RespondAsync($"<:checkmark:1569848187622006994> pong! ({latency} ms)");
        }

        [Command("pong")]
        [Description("why")]
        [AllowedProcessors(typeof(TextCommandProcessor))]
        public async Task Pong(TextCommandContext ctx)
        {
            await ctx.RespondAsync($"yo {ctx.User.Mention} what did you genuinely think was gonna happen");
        }
        [Command("parry")]
        [Description("DING")]
        [AllowedProcessors(typeof(TextCommandProcessor))]
        public async Task Parry(TextCommandContext ctx)
        {
            await ctx.RespondAsync("+PARRY");
        }
        [Command("opendoor")]
        [Description("shutup")]
        [AllowedProcessors(typeof(TextCommandProcessor))]
        public async Task OpenDoor(TextCommandContext ctx)
        {
            await ctx.RespondAsync("https://klipy.com/gifs/ultrakill-disintegration-loop");
            await Task.Delay(3500);
            await ctx.FollowupAsync("## FRAUD /// THIRD\n# DISINTEGRATION LOOP");
        }
    }
}
