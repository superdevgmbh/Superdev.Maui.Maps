namespace Superdev.Maui.Maps
{
    /// <summary>
    /// How a <see cref="Controls.Map" /> keeps its own controls (map provider logo, legal notice, zoom and location buttons)
    /// clear of the bottom system bar (Android navigation bar, iOS home indicator) when the map extends under it.
    /// </summary>
    public enum PaddingAdjustmentBehavior
    {
        /// <summary>
        /// The map keeps drawing under the bottom system bar, but the part under the bar becomes map padding:
        /// the map's own controls, and on Android also <see cref="Controls.Map.MoveToRegion(Microsoft.Maui.Maps.MapSpan, bool)" />,
        /// stay above the bar. Maps which do not reach the bar get no padding.
        /// </summary>
        Automatic,

        /// <summary>
        /// No padding: the map's own controls are placed at the edges of the map, even if they lie under the bottom system bar.
        /// </summary>
        Never,
    }
}
