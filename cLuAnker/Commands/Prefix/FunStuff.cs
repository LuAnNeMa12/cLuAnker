using DSharpPlus.Commands;
using DSharpPlus.Commands.Processors.TextCommands;
using DSharpPlus.Commands.Trees.Metadata;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace cLuAnker.Commands.Prefix
{
    public class FunStuff
    {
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
