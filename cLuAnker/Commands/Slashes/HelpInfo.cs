using DSharpPlus.Commands;
using DSharpPlus.Commands.Processors.SlashCommands;
using DSharpPlus.Commands.Processors.SlashCommands.Metadata;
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
    public class HelpInfo
    {
        [Command("Help")]
        [Description("View a list of commands")]
        [AllowedProcessors(typeof(SlashCommandProcessor))]
        [InteractionInstallType(DiscordApplicationIntegrationType.UserInstall, DiscordApplicationIntegrationType.GuildInstall)]
        [InteractionAllowedContexts(DiscordInteractionContextType.Guild, DiscordInteractionContextType.BotDM, DiscordInteractionContextType.PrivateChannel)]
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
                .AddField("|larp", "Send a message as the bot, but locally and disclaimed. Usage: /larp (message)")
                .AddField("/warn", "Warn a user. Usage: /warn (user) (reason) (DmUser?)")
                .AddField("/clearWarnings", "Clear all of a user's warnings. Usage: /clearWarnings (user)")
                .AddField("/warnings", "View a user's warnings. Usage: /warnings (user)")
                .AddField("/silence", "Times out the specific member with a duration. Usage: /silence (member) (durationInSeconds?) (reason?)")
                .AddField("/unsilence", "Untimeouts a timed out member. Usage: /unsilence (member)")
                .AddField("/blam", "Kicks a member from the server. Usage: /blam (member) (reason?) (DmMember?)")
                .AddField("/slime", "Bans a member from the server. Usage: /slime (member) (deleteDurationInHour?) (reason?) (DmMember?)")
                .AddField("/pardon", "Unbans a banned member from the server. Usage: /pardon (memberId) (reason?)")
                .AddField("/roll", "Rolls a number from X to X! Usage: /roll (start) (end)")
                .AddField("|/mcs", "Ask the Magic Conch Shell a question! Usage: /mcs (question)")
                .AddField("|!/coin", "Heads or Tails..and maybe a third option? Usage: /coin")
                .AddField("|/gif", "Turns a image Usage: /gif (image)")
                .WithFooter("\'?\' = optional, \'!\' = prefix, \'/\' = command, \'|\' = user-sided support");

            var builder = new DiscordInteractionResponseBuilder()
                .AddEmbed(embed);

            await ctx.RespondAsync(builder);
        }
    }
}
