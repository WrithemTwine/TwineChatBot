using System.Windows.Controls;

namespace StreamerBot
{
    public partial class StreamerBotWindow
    {

        #region delegates
        internal delegate void RefreshBotOp(Button targetclick, Action<string> InvokeMethod);
        internal delegate void BotOperation();
        #endregion

    }
}
