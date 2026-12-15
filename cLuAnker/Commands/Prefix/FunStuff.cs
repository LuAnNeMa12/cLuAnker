using DSharpPlus.Commands;
using DSharpPlus.Commands.Processors.SlashCommands;
using DSharpPlus.Commands.Processors.SlashCommands.Metadata;
using DSharpPlus.Commands.Processors.TextCommands;
using DSharpPlus.Commands.Trees.Metadata;
using DSharpPlus.Entities;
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
        [Command("coin")]
        [Description("Throw a coin into the air")]
        [AllowedProcessors(typeof(TextCommandProcessor))]
        public async Task Coin(TextCommandContext ctx)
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
