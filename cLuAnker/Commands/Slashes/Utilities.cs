using DSharpPlus.Commands;
using DSharpPlus.Commands.Processors.SlashCommands;
using DSharpPlus.Commands.Processors.SlashCommands.Metadata;
using DSharpPlus.Commands.Trees.Metadata;
using DSharpPlus.Entities;
using FFMpegCore;
using System;
using System.Net.Http;
using System.Collections.Generic;
using System.ComponentModel;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Formats.Gif;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;

namespace cLuAnker.Commands.Slashes
{
    public class Utilities
    {
        private static readonly HttpClient http = new();

        [Command("gif")]
        [Description("it turn an something to a gif")]
        [AllowedProcessors(typeof(SlashCommandProcessor))]
        [InteractionInstallType(DiscordApplicationIntegrationType.UserInstall, DiscordApplicationIntegrationType.GuildInstall)]
        [InteractionAllowedContexts(DiscordInteractionContextType.Guild, DiscordInteractionContextType.BotDM, DiscordInteractionContextType.PrivateChannel)]
        public async Task Gif(SlashCommandContext ctx, DiscordAttachment attachment)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(attachment.Url))
                {
                    await ctx.RespondAsync("<:error:1569848188419055767> Your attachment is.. CRINGE! (Invalid Download URL)");
                    return;
                }

                byte[] sourceBytes = await http.GetByteArrayAsync(attachment.Url);

                byte[] gifBytes = await Gifify(sourceBytes);

                await using var gifStream = new MemoryStream(gifBytes);
                var builder = new DiscordMessageBuilder()
                    .WithContent("")
                    .AddFile("attachment.gif", gifStream);

                await ctx.RespondAsync(builder);
            }
            catch (Exception ex)
            {
                await ctx.RespondAsync($"Failed to create gif! {ex.Message}");
            }
        }

        private static async Task<byte[]> Gifify(byte[] sourceBytes)
        {
            using Image image = Image.Load(sourceBytes);
            using var ms = new MemoryStream();
            await image.SaveAsGifAsync(ms, new GifEncoder());
            return ms.ToArray();
        }
    }
}
