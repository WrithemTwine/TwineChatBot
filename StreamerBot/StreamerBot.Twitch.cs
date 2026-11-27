using StreamerBotLib.BotIOController;
using StreamerBotLib.Models.Enums;
using StreamerBotLib.Models.Events;
using StreamerBotLib.Static;
using StreamerBotLib.Systems.Overlay.Enums;

using System.Windows.Controls;

namespace StreamerBot
{
    /// <summary>
    /// Handles functionality for the Twitch Auth Code flow
    /// </summary>
    public partial class StreamerBotWindow
    {
        private void RegisterChannelPoints()
        {
            Controller.RegisterChannelPoints(TwitchBotUserSvc_GetChannelPoints);
        }

        private void BeginUpdateOverlayTypes()
        { // needs to start only when the Twitch-Helix is ready to accept an API call
            ThreadManager.CreateThreadStart("BeginUpdateOverlayTypes", () =>
            {
                GUIOverlayTypeAlerts.AddData(OverlayTypes.Giveaway, [OverlayTypes.Giveaway.ToString()]);
                GUIOverlayTypeAlerts.AddData(OverlayTypes.ChannelEvents, Enum.GetNames<ChannelEventActions>());

                BotController.DataBot.GetCommandList(false, (data) =>
                {
                    GUIOverlayTypeAlerts.AddData(OverlayTypes.Commands, data);
                });
                RefreshUpdateOverlayTypeChannelPoints();
            });
        }

        private void RefreshUpdateOverlayTypeChannelPoints()
        {
            ThreadManager.CreateThreadStart("RefreshUpdateOverlayTypeChannelPoints", () =>
            {
                Controller.GetChannelPoints(OptionFlags.TwitchChannelName);
            });
        }

        private void TwitchBotUserSvc_GetChannelPoints(object sender, OnGetChannelPointsEventArgs e)
        {
            GUIOverlayTypeAlerts.AddData(OverlayTypes.ChannelPoints,
                e.ChannelPointNames);

            ThreadManager.AddTaskToGUIDispatcher(() =>
            {
                UpdateGiveawayList(e.ChannelPointNames);

                OverlayService_Bulk_ComboBoxType.ItemsSource = GUIOverlayTypeAlerts.TypeNames;
            });
        }

        /// <summary>
        /// The GUI provides buttons to click and refresh data to the interface. Still must handle response events from the bot.
        /// </summary>
        /// <param name="targetclick">The button to disable while the operation begins./param>
        /// <param name="invokeMethod">The bot method to invoke for the refresh operation.</param>
        private void UpdateData(Button targetclick, Action<string> invokeMethod)
        {
            if (!OptionFlags.CheckSettingIsDefault(nameof(OptionFlags.TwitchChannelName))) // prevent operation if default value
            {
                targetclick.IsEnabled = false;

                ThreadManager.CreateThreadStart("UpdateData", () =>
                {
                    try
                    {
                        invokeMethod.Invoke(OptionFlags.TwitchChannelName);
                    }
                    catch (Exception ex)
                    {
                        LogWriter.LogException(ex, "UpdateData");
                    }
                });
            }
        }
    }
}
