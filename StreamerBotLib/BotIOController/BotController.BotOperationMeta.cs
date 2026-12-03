using StreamerBotLib.BotClients.Twitch;
using StreamerBotLib.Models.BotManagement;
using StreamerBotLib.Models.Enums;

namespace StreamerBotLib.BotIOController
{
    /// <summary>
    /// Defines the Bot status for the GUI, and build the API objects
    /// </summary>
    public partial class BotController
    {
        private List<BotOperationBase> BotOperationStatus = [];

        private Dictionary<Platform, BotPlatformActions> BotPlatformActionDictionary;

        public bool GetBotOperationStatus(Platform platform, BotOperationTypes botOperationType)
        {
            var botOperation = BotOperationStatus.FirstOrDefault(x => x.Platform == platform);
            if (botOperation == null)
            {
                return false;
            }
            return botOperation[botOperationType];
        }

        public void PerformBotOperation(BotOperationTypes botOperationTypes, Platform p = Platform.Default, Bots bots = Bots.Default)
        {
            List<BotOperationBase> performTask = (p == Platform.Default) ?  BotOperationStatus : [BotOperationStatus.FirstOrDefault(b => b.Platform == p)];

            foreach(var bot in performTask)
            {
                _ = bot.PerformOperation(botOperationTypes, bots: bots);
            }
        }

        private List<BotPlatformActions> PickActions(Platform p)
        {
            List<BotPlatformActions> pick = [];
            if (p == Platform.Default)
            {
                pick.AddRange(BotPlatformActionDictionary.Values);
            }
            else
            {
                pick.Add(BotPlatformActionDictionary[p]);
            }

            return pick;
        }

        public void StartBot(Platform p = Platform.Default, BotIdKey key = null)
        {
            foreach(var item in PickActions(p))
            {
                item.StartBot.Invoke(key.Bots);
            }
        }

        public void StartAutoBots(Platform p = Platform.Default)
        {
            foreach (var item in PickActions(p))
            {
                item.StartAutoBot.Invoke();
            }
        }

        public void StopBot(Platform p = Platform.Default, BotIdKey key = null)
        {
            foreach (var item in PickActions(p))
            {
                item.StopBot.Invoke(key.Bots);
            }
        }

    }
}
