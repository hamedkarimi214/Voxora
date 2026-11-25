using System.Windows;

namespace Voxora.Services
{
    /// <summary>
    /// Defines a contract for services that manage the lifecycle and display states of windows.
    /// </summary>
    public interface IWindowService
    {
        /// <summary>
        /// Closes the window.
        /// </summary>
        void WindowClose();

        /// <summary>
        /// Toggles the window between maximized and normal states.
        /// </summary>
        void WindowState();

        /// <summary>
        /// Minimizes the window to the taskbar.
        /// </summary>
        void WindowMinimize();

        /// <summary>
        /// Opens and displays a new window.
        /// </summary>
        /// <param name="window">The <see cref="Window"/> instance to open.</param>
        void OpenWindow(Window window);
    }
}