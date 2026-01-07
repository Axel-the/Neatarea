namespace LiteFences.Models
{
    public class FenceConfig
    {
        public string Title { get; set; } = "New Fence";
        public string DirectoryPath { get; set; } = "";
        public double Left { get; set; } = 100;
        public double Top { get; set; } = 100;
        public double Width { get; set; } = 300;
        public double Height { get; set; } = 400;
        public bool IsRolledUp { get; set; } = false;
        public double ExpandedHeight { get; set; } = 400;
        
        // Personalization
        public ExpandDirection Direction { get; set; } = ExpandDirection.Down;
        public string TitleColor { get; set; } = "#FFFFFF";
        public double BackgroundOpacity { get; set; } = 0.2; // Default ~20%
        public bool ShowTitle { get; set; } = true;
    }

    public enum ExpandDirection
    {
        Down,
        Up
    }
}
