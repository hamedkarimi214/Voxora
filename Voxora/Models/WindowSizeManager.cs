using System.Windows;

namespace Voxora.Models
{
    /// <summary>
    /// Manages window dimensions and adjusts size properties based on screen parameters.
    /// </summary>
    public class WindowSizeManager
    {
        /// <summary>
        /// Gets or sets the width of the window. The default value is 600.
        /// </summary>
        public double WindowWidth { get; set; } = 600;

        /// <summary>
        /// Gets or sets the height of the window. The default value is 600.
        /// </summary>
        public double WindowHeight { get; set; } = 600;

        /// <summary>
        /// Calculates and sets the window dimensions to 70% of the primary screen's width and height.
        /// </summary>
        public void SetWindowSize()
        {
            // Use 70% of the screen width
            WindowWidth = SystemParameters.PrimaryScreenWidth * 0.7;

            // Use 70% of the screen height
            WindowHeight = SystemParameters.PrimaryScreenHeight * 0.7;
        }
    }
}