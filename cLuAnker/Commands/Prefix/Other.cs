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
    public class Other
    {
        [Command("ping")]
        [Description("original right? responds with pong and ping info stuff!")]
        [AllowedProcessors(typeof(TextCommandProcessor))]
        public async Task Ping(TextCommandContext ctx)
        {
            var StartTime = DateTime.UtcNow;

            var latency = (int)(DateTime.UtcNow - StartTime).TotalMilliseconds;
            await ctx.RespondAsync($"<:checkmark:1569848187622006994> pong! ({latency} ms)");
        }
    }
}
