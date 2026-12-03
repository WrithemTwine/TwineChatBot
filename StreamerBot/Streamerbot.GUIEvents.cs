using StreamerBotLib.BotIOController;
using StreamerBotLib.GUI.toDelete;
using StreamerBotLib.Models.BotManagement;
using StreamerBotLib.Models.Enums;
using StreamerBotLib.Models.Users;
using StreamerBotLib.Static;

using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Input;

namespace StreamerBot
{
    public partial class StreamerBotWindow
    {
        private void TB_BotActivityLog_TextChanged(object sender, TextChangedEventArgs e)
        {
            (sender as TextBox).ScrollToEnd();
        }
        private void TextBox_TwitchBotLog_TextChanged(object sender, TextChangedEventArgs e)
        {
            (sender as TextBox).ScrollToEnd();
        }

        private void CheckBox_ManageData_Click(object sender, RoutedEventArgs e)
        {
            // to enable Followers, the Manage Users and Manage Categories (Stream Data) must be enabled first

            if (CheckBox_ManageUsers.IsChecked == true && CheckBox_ManageStreamStat.IsChecked == true)
            {
                CheckBox_ManageFollowers.IsEnabled = true;
            }
            else if (CheckBox_ManageStreamStat.IsChecked == false)
            {
                CheckBox_ManageFollowers.IsEnabled = false;
                CheckBox_ManageFollowers.IsChecked = false; // requires the Manage Users to be enabled
            }

            if (CheckBox_ManageFollowers.IsChecked == true)
            {
                CheckBox_ManageUsers.IsEnabled = false;
                CheckBox_ManageStreamStat.IsEnabled = false;
            }
            else
            {
                CheckBox_ManageUsers.IsEnabled = true;
                CheckBox_ManageStreamStat.IsEnabled = true;
            }

            //if (CheckBox_ManageFollowers.IsChecked == true)
            //{
            //    CheckBox_ManageUsers.IsEnabled = false;
            //    if (Settings.Default.TwitchStreamEventSubAutoStart && Radio_Twitch_StreamerEventSubStart.IsChecked == true)
            //    {
            //        Dispatcher.BeginInvoke(new BotOperation(() =>
            //        {
            //            (Radio_Twitch_StreamerEventSubStart.DataContext as IOModule).StartBot();
            //        }), null);
            //    }
            //}
            //else
            //{
            //    CheckBox_ManageUsers.IsEnabled = true;
            //    if (Radio_Twitch_StreamerEventSubStart.IsChecked == true)
            //    {
            //        Dispatcher.BeginInvoke(new BotOperation(() =>
            //        {
            //            (Radio_Twitch_StreamerEventSubStart.DataContext as IOModule).StopBot();
            //        }), null);
            //    }
            //}

            Controller.ManageDatabase();
        }

        private async void PreviewMouseLeftButton_SelectAll(object sender, MouseButtonEventArgs e)
        {
            await Application.Current.Dispatcher.InvokeAsync((sender as TextBox).SelectAll);
        }

        private void CheckBox_TwitchAdsNotify_Checked(object sender, RoutedEventArgs e)
        {
            Controller.StartTwitchAdNotifications();
        }

        private void CheckBox_Checked_PanelVisibility(object sender, RoutedEventArgs e)
        {
            ToggleButton TBSource = null;
            StackPanel SPSource = null;
            GroupBox GBSource = null;
            if (sender.GetType() == typeof(CheckBox) || sender.GetType() == typeof(RadioButton))
            {
                TBSource = (ToggleButton)sender;
            }
            else if (sender.GetType() == typeof(StackPanel))
            {
                SPSource = (StackPanel)sender;
            }
            else if (sender.GetType() == typeof(GroupBox))
            {
                GBSource = (GroupBox)sender;
            }

            static void SetVisibility(ToggleButton box, UIElement panel)
            {
                if (panel != null)
                {
                    panel.Visibility = (box.IsChecked == true) switch
                    {
                        true => Visibility.Visible,
                        false => Visibility.Collapsed
                    };
                }
            }

            // be sure this list is in XAML object order
            if (TBSource?.Name == CheckBox_RepeatCommands_Enable?.Name || SPSource?.Name == StackPanel_RepeatCommands_RepeatOptions?.Name)
            {
                SetVisibility(CheckBox_RepeatCommands_Enable, StackPanel_RepeatCommands_RepeatOptions);
                if (GroupBox_Options_RepeatCommands != null)
                {
                    GroupBox_Options_RepeatCommands.Width = CheckBox_RepeatCommands_Enable.IsChecked == true ? 460 : 230;
                }
                Controller.ActivateRepeatTimers();
            }
            else if (TBSource?.Name == RadioButton_RepeatTimer_NoAdjustment.Name || TBSource?.Name == RadioButton_RepeatTimer_SlowDownOption.Name || TBSource?.Name == RadioButton_RepeatTimer_ThresholdOption.Name || GBSource?.Name == GroupBox_RepeatTimer_ThresholdOptions.Name)
            {
                if (RadioButton_RepeatTimer_NoAdjustment != null && RadioButton_RepeatTimer_SlowDownOption != null && GroupBox_RepeatTimer_ThresholdOptions != null)
                {
                    SetVisibility(RadioButton_RepeatTimer_SlowDownOption.IsChecked == true ? RadioButton_RepeatTimer_SlowDownOption : RadioButton_RepeatTimer_ThresholdOption, GroupBox_RepeatTimer_ThresholdOptions);
                }
            }
        }

        private void CheckBox_RepeatWhenLive_UnChecked(object sender, RoutedEventArgs e)
        {
            // setup the repeat timer; setting is unchecked so the repeat timer should be started for the user
            Controller.ActivateRepeatTimers();
        }

        private void TextBox_Follower_LostFocus(object sender, RoutedEventArgs e)
        {
            TextBox src = (TextBox)sender;

            if (int.TryParse(src.Text, out int result))
            {
                if (result is < 1 or > 100)
                {
                    src.Text = (result < 1 ? 1 : result > 100 ? 100 : result).ToString();
                }
            }
        }

        private void TextBlock_MouseEnter_Visible(object sender, MouseEventArgs e)
        {
            TextBlock_AppDataDir.Visibility = Visibility.Visible;
        }

        private void TextBlock_MouseEnter_Hidden(object sender, MouseEventArgs e)
        {
            TextBlock_AppDataDir.Visibility = Visibility.Hidden;
        }

        private void Button_ResetStreamCount_Click(object sender, RoutedEventArgs e)
        {
            Controller.ResetCategoryStreamCount();
        }


        #region Bot_Ops

        private async void TextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            LogWriter.DebugLog("TextBox_TextChanged", DebugLogTypes.GUIBotComs, "Twitch Auth TextBox changed.");
            if (Twitch_AuthCode_Button_AuthorizeBot != null && BotBridge != null)
            {
                await BotBridge.RefreshAuthStateAsync(Platform.Twitch);
            }
        }
        private async void TextBox_TextChanged(object sender, TextCompositionEventArgs e)
        {
            LogWriter.DebugLog("TextBox_TextChanged", DebugLogTypes.GUIBotComs, "Twitch Auth TextBox changed.");
            if (Twitch_AuthCode_Button_AuthorizeBot != null && BotBridge != null)
            {
                await BotBridge.RefreshAuthStateAsync(Platform.Twitch);
            }
        }
        private async void TextBox_TextChanged(object sender, RoutedEventArgs e)
        {
            LogWriter.DebugLog("TextBox_TextChanged", DebugLogTypes.GUIBotComs, "Twitch Auth TextBox changed.");
            if (Twitch_AuthCode_Button_AuthorizeBot != null && BotBridge != null)
            {
                await BotBridge.RefreshAuthStateAsync(Platform.Twitch);
            }
        }
        /// <summary>
        /// Every time a text box changes, relative to access credentials, call the TwitchCheckFocusAsync method, which checks the data entry for whether buttons can be enabled so the user can click them
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private async void TextBox_SourceUpdated(object sender, DataTransferEventArgs e)
        {
            LogWriter.DebugLog("TextBox_SourceUpdated", DebugLogTypes.GUIEvents, "Text box source updated, check Twitch button enable status.");

            if (BotBridge != null)
            {
                await BotBridge.RefreshAuthStateAsync(Platform.Twitch);
            }
        }

        private void JoinCollectionCheckBox_Checked(object sender, RoutedEventArgs e)
        {
            UserJoin curr = (sender as CheckBox).DataContext as UserJoin;

            //guiDataManagerViews.JoinCollection.Remove(curr);

            ((ObservableCollection<UserJoin>)LV_JoinList.ItemsSource).Remove(curr);
        }

        private void BotChat_SendButton_Click(object sender, RoutedEventArgs e)
        {
            GUITwitchBots.Send(TextBox_BotChat.Text);
            TextBox_BotChat.Text = "";
        }

        private const int TwitchTokenRefreshDays = 53;

        private async void RefreshButton_Click(object sender, RoutedEventArgs e)
        {
            Label_Twitch_RefreshDate.Content = DateTime.Now.ToLocalTime().AddDays(TwitchTokenRefreshDays);
            LogWriter.DebugLog("RefreshButton_Click", DebugLogTypes.GUIEvents, "User clicked the refresh button, update the label and hide the expired message.");
            await BotBridge.RefreshAuthStateAsync(Platform.Twitch);
        }

        private async void RefreshButtonNoScopes_Click(object sender, RoutedEventArgs e)
        {
            Label_Twitch_RefreshDate_NoScopes.Content = DateTime.Now.ToLocalTime().AddDays(TwitchTokenRefreshDays);
            LogWriter.DebugLog("RefreshButtonNoScopes_Click", DebugLogTypes.GUIEvents, "User clicked the refresh button, update the label and hide the expired message.");
            await BotBridge.RefreshAuthStateAsync(Platform.Twitch);
        }

        private async void RefreshStreamButton_Click(object sender, RoutedEventArgs e)
        {
            Label_Twitch_StreamerRefreshDate.Content = DateTime.Now.ToLocalTime().AddDays(TwitchTokenRefreshDays);
            LogWriter.DebugLog("RefreshStreamButton_Click", DebugLogTypes.GUIEvents, "User clicked the refresh button, update the label and hide the expired message.");
            await BotBridge.RefreshAuthStateAsync(Platform.Twitch);
        }


        private void Settings_LostFocus_Twitch(object sender, RoutedEventArgs e)
        {
            LogWriter.DebugLog("Settings_LostFocus_Twitch", DebugLogTypes.GUIEvents, "Settings lost focus, check Twitch button enable status.");
            BotBridge?.RefreshAuthStateAsync(Platform.Twitch);
        }

        private void Button_SystemEvents_Click(object sender, RoutedEventArgs e)
        {
            Controller.SetSystemEventsEnabled(((Button)sender).Name.Contains("Enabled"));
        }

        private void Button_BuiltInCommands_Click(object sender, RoutedEventArgs e)
        {
            Controller.SetBuiltInCommandsEnabled(((Button)sender).Name.Contains("Enabled"));
        }

        private void Button_UserDefinedCommands_Click(object sender, RoutedEventArgs e)
        {
            Controller.SetUserDefinedCommandsEnabled(((Button)sender).Name.Contains("Enabled"));
        }

        private void Button_DiscordWebhooks_Click(object sender, RoutedEventArgs e)
        {
            Controller.SetDiscordWebhooksEnabled(((Button)sender).Name.Contains("Enabled"));
        }

        private void ShoutUsers_Click(object sender, RoutedEventArgs e)
        {
            Controller.HandleChatCommandReceived(
                new(commandText: $"{DefaultCommand.soactive}",
                     commandArguments: [""],
                     userType: ViewerTypes.Broadcaster,
                     isBroadcaster: true,
                     displayName: OptionFlags.TwitchChannelName,
                     channel: OptionFlags.TwitchChannelName,
                     message: $"{DefaultCommand.soactive}"));
        }
        private void Button_RefreshCategory_Click(object sender, RoutedEventArgs e)
        {
            LogWriter.DebugLog("Button_RefreshCategory_Click", DebugLogTypes.GUIEvents, "User pushed the category button.");

            BeginUpdateCategory();
        }

        private void ToggleButton_ChooseTwitchAuth_Click(object sender, RoutedEventArgs e)
        {
            LogWriter.DebugLog("ToggleButton_ChooseTwitchAuth_Click", DebugLogTypes.GUIBotComs, $"Twitch Auth Code flow chosen {OptionFlags.TwitchTokenUseAuth}.");

            if (OptionFlags.TwitchTokenUseAuth)
            {
                StackPanel_TwitchTokenFlow.Visibility = Visibility.Collapsed;
                StackPanel_TwitchAuthCodeFlow.Visibility = Visibility.Visible;
            }
            else
            {
                StackPanel_TwitchTokenFlow.Visibility = Visibility.Visible;
                StackPanel_TwitchAuthCodeFlow.Visibility = Visibility.Collapsed;
            }

        }

        private async void Button_TwitchAuthToken_ReAuthorize(object sender, RoutedEventArgs e)
        {
            LogWriter.DebugLog("Button_TwitchAuthToken_ReAuthorize", DebugLogTypes.GUIBotComs, "Twitch Auth Re-Authorization requested.");
            GUIStopBots_Click(this, new());
            if (((Button)sender) == Button_TwitchAuthCode_All_ForceReAuthorization)
            {
                BotController.ForceTwitchAuthReauthorization();
            }
            else if ((Button)sender == Twitch_AuthCode_Button_AuthorizeBot_Reauthorize)
            {
                BotController.ForceTwitchAuthReauthorization(Bots.TwitchEventSubBot);
            }
            else if ((Button)sender == Twitch_AuthCode_Button_AuthorizeStreamer_Reauthorize)
            {
                BotController.ForceTwitchAuthReauthorization(Bots.TwitchStreamerEventSubScopes);
            }
            else if ((Button)sender == Twitch_AuthCode_NoScopes_Button_AuthorizeStreamer_NoScopes_Reauthorize || ((Button)sender) == Twitch_AuthCode_Button_NoScopesBot_Reauthorize)
            {
                BotController.ForceTwitchAuthReauthorization(Bots.TwitchStreamerEventSubNoScopes);
            }

            await BotBridge.RefreshAuthStateAsync(Platform.Twitch);
        }

        private async void TextBox_TwitchChannelBotNames_TargetUpdated(object sender, DataTransferEventArgs e)
        {
            if (((TextBox)sender) == TextBox_TwitchBotUserName)
            {
                OptionFlags.TwitchPriorBotName = TextBox_TwitchBotUserName.Text;
            }
            else
            {
                OptionFlags.TwitchPriorChannelName = TextBox_TwitchChannelUserName.Text;
            }

            LogWriter.DebugLog("TextBox_TwitchChannelBotNames_TargetUpdated", DebugLogTypes.GUIEvents, "Text box source updated, check Twitch button enable status.");
            await BotBridge.RefreshAuthStateAsync(Platform.Twitch);
        }


        private void RadioButton_StartBot_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (sender is RadioButton { IsEnabled: true, Tag: BotIdKey key } rb)
            {
                rb.IsEnabled = false;
                BotBridge.StartBot(key);
            }
        }

        private void RadioButton_StopBot_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (sender is RadioButton { IsEnabled: true, Tag: BotIdKey key } rb)
            {
                BotBridge.StopBot(key);
            }
        }

        /// <summary>
        /// Will force start all bots currently not started, regardless of "start if Live" setting is selected
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void GUIStartBots_Click(object sender, RoutedEventArgs e)
        {
            BotBridge.StartAll();
        }

        /// <summary>
        /// Will stop all bots currently not stopped, regardless of "stop when offline" setting.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void GUIStopBots_Click(object sender, RoutedEventArgs e)
        {
            BotBridge.StopAll();
        }


        #endregion
    }
}
