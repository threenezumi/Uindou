namespace Uindou.Services
{
    /// <summary>
    /// Interface for the theme selector service.
    /// </summary>
    public interface IThemeSelectorService
    {
        /// <summary>
        /// Sets the application theme.
        /// </summary>
        void SetTheme(Models.AppTheme theme);
        /// <summary>
        /// Applies the application theme.
        /// </summary>
        void ApplyTheme();
    }
}
