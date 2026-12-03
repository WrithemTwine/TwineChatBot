using StreamerBotLib.Models.Enums;

namespace StreamerBotLib.Models.BotManagement
{
    public record BotPlatformActions(Action StartAutoBot, Action<Bots> StartBot, Action<Bots> StopBot)
    {
        public Action<Bots> StartBot { get; } = StartBot;
        public Action StartAutoBot { get; } = StartAutoBot;
        public Action<Bots> StopBot { get; } = StopBot;
    }
}
