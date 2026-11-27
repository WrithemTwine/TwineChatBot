using StreamerBotLib.Models.Enums;

namespace StreamerBotLib.Models.BotManagement
{
    /// <summary>
    /// A key describing a frameworkelement's parameters for determining UI access and functionality
    /// </summary>
    public class BotIdKey
    {
        /// <summary>
        /// the API platform
        /// </summary>
        public Platform Platform { get; set; }
        /// <summary>
        /// which bot for the platform
        /// </summary>
        public Bots Bots { get; set; }
        /// <summary>
        /// the type of the token, with or without scopes per bot/streamer (depends on using the same or different bot account to streamer account)
        /// </summary>
        public BotType BotType { get; set; }
        /// <summary>
        /// specifies the scope for the control's enabled/visibilty
        /// </summary>
        public BotOperationTypes BotOperationType { get; set; }

        /// <summary>
        /// specifies if this keyed item requires 
        /// additional 'second account' treatment. <br />
        /// <list type="bullet">
        /// <item><code>null - ignored with labels</code></item>
        /// <item><code>true - element is used if the "BotOperationBase.UseSecondAccount" platform requirement is also true</code></item>
        /// <item><code>false - element is used if the "BotOperationBase.UseSecondAccount" platform requirement is also false</code></item>
        /// </list>
        /// </summary>
        public bool? NeedSecondAccount { get; set; } = null;

        public BotStatusCategory BotStatusCategory { get; set; }
        /// <summary>
        /// The value of the operation to determine visibility.<br />
        /// e.g. BotOperationTypes.Authorized, LabelOperationVisibility = false; <br /> Label.Visibility = Authorized==false ? Visibility.Visible : Visibility.Collapsed;
        /// </summary>
        public bool LabelOperationVisibility { get; set; } = true;
        /// <summary>
        /// A flag to specify using an automatically refreshed token. Primarily for help context in Label visibility (showing help for the user about automatic refreshing tokens or help for other authentication methods).
        /// </summary>
        public bool UseAutoToken { get; set; } = false;
        /// <summary>
        /// Specifies the targeted object will lock when the specified "Bots" is active.
        /// </summary>
        public bool LockSingleBotActive { get; set; } = false;
        /// <summary>
        /// Specifies the targeted object will lock when any platform bot is active.
        /// </summary>
        public bool LockAnyBotActive { get; set; } = false;

        /// <summary>
        /// Provides true if the object meets the criteria.
        /// </summary>
        /// <param name="platform">The object platform.</param>
        /// <param name="bots">The object bot name.</param>
        /// <param name="botType">The object bot type.</param>
        /// <param name="botOperationType">The object type of bot operation.</param>
        /// <param name="needSecondAccount">Whether the object is subject to a second account.</param>
        /// <returns><c>true</c> - if object meets parameters, <c>false</c> - if object doesn't meet parameters.</returns>
        public bool IsSelected(Platform platform, Bots bots, BotType botType, BotOperationTypes botOperationType, bool needSecondAccount = false)
        {
            return Platform == platform && Bots == bots && BotType == botType && BotOperationType == botOperationType && (NeedSecondAccount == null || NeedSecondAccount == needSecondAccount);
        }

        public bool IsSelected(Platform platform, Bots bots, BotOperationTypes botOperationType, bool needSecondAccount = false)
        {
            return Platform == platform && (Bots == bots || bots == Bots.Default) && BotOperationType == botOperationType && (NeedSecondAccount == null || NeedSecondAccount == needSecondAccount);
        }

        public bool IsSelected(Platform platform, Bots bots, BotType botType, bool needSecondAccount = false)
        {
            return Platform == platform && Bots == bots && BotType == botType && (NeedSecondAccount == null || NeedSecondAccount == needSecondAccount);
        }

        public bool IsSelected(Platform platform, Bots bots, BotType botType)
        {
            return Platform == platform && Bots == bots && BotType == botType;
        }

        public bool IsSelected(Platform platform, Bots bots, BotOperationTypes botOperationType, BotStatusCategory botStatusCategory)
        {
            return Platform == platform && Bots == bots && BotOperationType == botOperationType && BotStatusCategory == botStatusCategory;
        }
    }
}
