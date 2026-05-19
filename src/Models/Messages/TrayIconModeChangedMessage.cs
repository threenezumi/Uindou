using CommunityToolkit.Mvvm.Messaging.Messages;

namespace Uindou.Models.Messages
{
    /// <summary>
    /// Message sent when the tray icon display mode has changed.
    /// </summary>
    public class TrayIconModeChangedMessage(TrayIconVisibility value) : ValueChangedMessage<TrayIconVisibility>(value)
    {
    }
}
