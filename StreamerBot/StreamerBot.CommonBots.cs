using StreamerBotLib.BotIOController;
using StreamerBotLib.Models.BotManagement;
using StreamerBotLib.Models.Enums;
using StreamerBotLib.Static;

using System.Windows;
using System.Windows.Controls;

namespace StreamerBot
{
    public partial class StreamerBotWindow
    {
        private readonly List<BotRegistry> botControlElements = [];


        private void InitializeBotBridge()
        {
            BotBridge = new(Controller, botControlElements);
            BotBridge.InitializeAsync();
        }


        private void RegisterElement(FrameworkElement frameworkElement, BotIdKey botIdKey)
        {
            botControlElements.UniqueAdd(new BotRegistry(frameworkElement, botIdKey));
        }

        private void FrameworkElementLoaded(object sender, RoutedEventArgs e)
        {
            if (sender is FrameworkElement frameworkElement)
            {
                if (frameworkElement.Tag is BotIdKey botIdKey && botIdKey != null)
                {
                    RegisterElement(frameworkElement, botIdKey);
                    frameworkElement.Loaded -= FrameworkElementLoaded;
                }
            }
        }


        #region Bot Authorizations

        #region Twitch Authorization

        private void Button_TwitchAuthCode_ApproveBotURL(object sender, RoutedEventArgs e)
        {
            Twitch_AuthCode_Button_AuthorizeStreamer.IsEnabled = false;

            Controller.OauthTokenAuthCodeAuthorize(Platform.Twitch, OptionFlags.TwitchAuthBotClientId, false);
            Dispatcher.BeginInvoke(() =>
            {
                StatusBar_TwitchAuth_BotAuthCodeInvalid.Visibility = Visibility.Collapsed;
            });
        }

        private void Button_TwitchAuthCode_NoScopes_ApproveURL(object sender, RoutedEventArgs e)
        {
            Twitch_AuthCode_NoScopes_Button_AuthorizeStreamer.IsEnabled = false;

            Controller.OauthTokenAuthCodeAuthorize(Platform.Twitch, OptionFlags.TwitchAuthBotClientId, true);
            Dispatcher.BeginInvoke(() =>
            {
                StatusBar_TwitchAuth_NoScopesAuthCodeInvalid.Visibility = Visibility.Collapsed;
            });
        }

        private void Button_TwitchAuthCode_ApproveStreamerURL(object sender, RoutedEventArgs e)
        {
            Twitch_AuthCode_Button_AuthorizeBot.IsEnabled = false;

            Controller.OauthTokenAuthCodeAuthorize(Platform.Twitch, OptionFlags.TwitchAuthStreamerClientId, false);
            Dispatcher.BeginInvoke(() =>
            {
                StatusBar_TwitchAuth_StreamerAuthCodeInvalid.Visibility = Visibility.Collapsed;
            });
        }
        #endregion

        #endregion

    }
}
