namespace new_gui
{
    /// <summary>
    /// Used to manage communication and decoding messages to radar sensor.
    /// Proxied by PsocEdgeController.cs
    /// </summary>
    public class RadarManager
    {
        private static readonly Lazy<RadarManager> _instance = new(() => new RadarManager());
        public static RadarManager Instance => _instance.Value;

    }
}