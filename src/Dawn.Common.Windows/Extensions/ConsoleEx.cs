namespace Dawn.Common.Windows.Extensions;

public static class ConsoleEx
{
    private static bool _isConsoleAttached;
    private static bool _subscribed;
    
    extension(Console)
    {
        public static bool IsConsoleAttached => _isConsoleAttached;
        public static bool Attach(bool allowRefresh = true)
        {
            if (!allowRefresh || _subscribed) 
                return _isConsoleAttached = AttachConsole(ATTACH_PARENT_PROCESS);
            _subscribed = true;
            
            // When the console is refreshed, we reattach
            // Refresh is a manual call so doing this is about the same as Refresh(); Attach();
            Common.Extensions.ConsoleEx.ConsoleRefreshed.Subscribe(_ => Console.Attach());
            return _isConsoleAttached = AttachConsole(ATTACH_PARENT_PROCESS);
        }
    }
}
