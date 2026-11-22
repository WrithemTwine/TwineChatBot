namespace StreamerBotLib.Models.Events
{
    public class InternalBrowserOpenEventArgs (string URL) : EventArgs
    {
        public string URL { get; } = URL;
    }
}
