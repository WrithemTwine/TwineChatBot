using StreamerBotLib.BotIOController;
using StreamerBotLib.Models.BotManagement;
using StreamerBotLib.Models.Enums;
using StreamerBotLib.Models.Events;
using StreamerBotLib.Static;

using System.Windows.Controls;

namespace StreamerBotLib.GUI
{
    public class GUIBotBridge
    {
        public BotController Controller { get; }
        public List<BotRegistry> ElementRegistry { get; }

        public GUIBotBridge(BotController controller, List<BotRegistry> registry)
        {
            Controller = controller;
            ElementRegistry = registry;

            Controller.BotStatusChanged += Controller_BotStatusChanged;
            Controller.TokensInitialized += Controller_TokensInitialized;
            Controller.InvalidAuthorizationToken += Controller_InvalidAuthorizationToken;

            AuthUiChanged += BotBridge_AuthUiChanged;
            BotRunningChanged += BotBridge_BotRunningChanged;
            BotFailed += BotBridge_BotFailed;
        }

        private void Controller_TokensInitialized(object sender, BotPlatformEventArgs e)
        {
            if(Controller.GetBotOperationStatus(e.Platform,BotOperationTypes.CheckApiReady))
            {
                Controller.StartBot(e.Platform);
            }
            CheckUI(e.Platform);
        }

        private void Controller_InvalidAuthorizationToken(object sender, InvalidAccessTokenEventArgs e)
        {
            //Dispatcher.BeginInvoke(async () =>
            //{
            //    LogWriter.DebugLog("Controller_InvalidAuthorizationToken", DebugLogTypes.GUIBotComs, $"Twitch Auth invalid token for {e.BotType}, notifying user.");
            //    switch (e.Platform)
            //    {
            //        case Platform.Default:
            //            break;
            //        case Platform.Twitch:
            //            switch (e.BotType)
            //            {
            //                case BotType.BotAccount:
            //                    StatusBar_TwitchAuth_BotAuthCodeInvalid.Visibility = Visibility.Visible;
            //                    break;
            //                case BotType.StreamerAccount:
            //                    StatusBar_TwitchAuth_StreamerAuthCodeInvalid.Visibility = Visibility.Visible;
            //                    break;
            //            }
            //            break;
            //    }

            //    await TwitchCheckFocusAsync();
            //});

            CheckUI();
        }


        private void CheckUI(Platform platform = Platform.Default, Bots bots = Bots.Default)
        {
            // perform the action to set the property from the result of the action
            void PerformCheck(BotOperationTypes botOperationTypes)
            {
                Controller.PerformBotOperation(botOperationTypes, platform);
            }
            // test the action result
            bool VerifyAction(BotOperationTypes botOperationTypes)
            {
                return Controller.GetBotOperationStatus(platform, botOperationTypes);
            }

            PerformCheck(BotOperationTypes.ReadyToAuthorize);
            if (!VerifyAction(BotOperationTypes.ReadyToAuthorize))
            { // the action failed, assess the GUI
                // add UI updates
                return;
            }
            else
            {
                // update the GUI from the affirmative action
            }

            PerformCheck(BotOperationTypes.Authorize);
            if (!VerifyAction(BotOperationTypes.Authorize))
            {// the action failed assess the GUI
                // add UI updates
                return;
            }
            else
            {

            }

            PerformCheck(BotOperationTypes.BuildApi);
            if (!VerifyAction(BotOperationTypes.BuildApi))
            {// the action failed assess the GUI
                // add UI updates
                return;
            }
            else
            {

            }

            PerformCheck(BotOperationTypes.CheckApiReady);
            if (!VerifyAction(BotOperationTypes.CheckApiReady))
            {// the action failed assess the GUI
                // add UI updates
                return;
            }
            else
            {

            }
        }

        private void Controller_BotStatusChanged(object sender, BotStartStopEventArgs e)
        {
            if (e.Error == false)
            {
                BotRunningChanged?.Invoke(e.Platform, e.Bots, e.Started);
            }
            else
            {
                BotFailed?.Invoke(e.Platform, e.Bots, "Bot failed to start. Check the logs for more information.");
            }
            CheckUI();
        }

        public Task InitializeAsync()
        {
            return Task.Run(() =>
            {
                Controller.PerformBotOperation(botOperationTypes: BotOperationTypes.ReadyToAuthorize, bots: Bots.Default);
                CheckUI();
            });
        }

        public Task RefreshAuthStateAsync(PlatformID p)
        {
            return Task.Run(() =>
            {

            });
        }

        public void StartBot(BotIdKey key)
        {
            Controller.StartBot(p: key.Platform, key: key);
            CheckUI();
        }

        public void StopBot(BotIdKey key)
        {
            Controller.StopBot(p: key.Platform, key: key);
            CheckUI();
        }

        public void StartAll(Platform p = Platform.Default)
        {
            Controller.StartBot(p: p);
            CheckUI();
        }

        public void StopAll(Platform p = Platform.Default)
        {
            Controller.StopBot(p: p);
            CheckUI();
        }

        public void StartAuto()
        {
            Controller.StartAutoBots();
            CheckUI();
        }

        public event Action AuthUiChanged;
        public event Action<Platform, Bots, bool> BotRunningChanged;
        public event Action<Platform, Bots, string> BotFailed;

        private void BotBridge_AuthUiChanged()
        {
            throw new NotImplementedException();
        }


        private void BotBridge_BotRunningChanged(Platform arg1, Bots arg2, bool arg3)
        {
            ThreadManager.AddTaskToGUIDispatcher(() =>
            {
                BotRegistry botRegistry = ElementRegistry.FirstOrDefault(c => c.BotIdKey.IsSelected(platform: arg1, bots: arg2, botOperationType: BotOperationTypes.SingleBotActive, botStatusCategory: (arg3 ? BotStatusCategory.Start : BotStatusCategory.Stop)) && c.ElementType == typeof(RadioButton));


                if (botRegistry != default)
                {
                    if (botRegistry.FrameworkElement is RadioButton radioButton)
                    {
                        radioButton.IsChecked = true;
                    }
                }

                CheckUI();
            });
        }

        private void BotBridge_BotFailed(Platform arg1, Bots arg2, string arg3)
        {
            ThreadManager.AddTaskToGUIDispatcher(() =>
            {
                BotRegistry botRegistry = ElementRegistry.FirstOrDefault(c => c.BotIdKey.IsSelected(platform: arg1, bots: arg2, botOperationType: BotOperationTypes.SingleBotActive, botStatusCategory: BotStatusCategory.Error));

                if (botRegistry != default && botRegistry.FrameworkElement is Label label)
                {
                    label.Visibility = BotRegistry.SetVisibility(true, botRegistry.BotIdKey.LabelOperationVisibility);
                }

                BotBridge_BotRunningChanged(arg1, arg2, false); // set the bot stop radiobutton
            });
        }


    }
}
