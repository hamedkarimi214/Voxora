using System.Windows;

namespace Voxora.Services
{
    /// <summary>
    /// Provides window management services including opening, closing, minimizing, and toggling window states.
    /// </summary>
    public class WindowService : IWindowService
    {
        /// <summary>
        /// Stores the window managed by this service.
        /// </summary>
        // Stores the window managed by this service
        private Window _window;

        /// <summary>
        /// Initializes a new instance of the <see cref="WindowService"/> class with the specified target window.
        /// </summary>
        /// <param name="window">The window to be managed by this service.</param>
        // Initializes the service with a target window
        public WindowService(Window window)
        {
            _window = window;
        }

        /// <summary>
        /// Opens a specified window, setting the currently managed window as its owner.
        /// </summary>
        /// <param name="window">The window to display.</param>
        public void OpenWindow(Window window)
        {
            window.Owner = _window;
            window.Show();
        }

        /// <summary>
        /// Closes the currently managed window.
        /// </summary>
        // Closes the window
        public void WindowClose()
        {
            _window.Close();
        }

        /// <summary>
        /// Minimizes the currently managed window.
        /// </summary>
        // Minimizes the window
        public void WindowMinimize()
        {
            _window.WindowState = System.Windows.WindowState.Minimized;
        }

        /// <summary>
        /// Toggles the state of the managed window between maximized and normal.
        /// </summary>
        // Toggles between maximized and normal states
        public void WindowState()
        {
            if (_window.WindowState == System.Windows.WindowState.Maximized)
            {
                _window.WindowState = System.Windows.WindowState.Normal;
            }
            else
            {
                _window.WindowState = System.Windows.WindowState.Maximized;
            }
        }
    }
}