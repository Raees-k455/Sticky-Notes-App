using System;

namespace StickyNotesApp.Models
{
    public class Note
    {
        public int ID { get; set; }
        public string Title { get; set; }
        public string Content { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime ModifiedDate { get; set; }
        public string Color { get; set; }
        public int PositionX { get; set; }
        public int PositionY { get; set; }
        public int Width { get; set; }
        public int Height { get; set; }
        public bool IsPinned { get; set; }
        public string Category { get; set; }

        public Note()
        {
            CreatedDate = DateTime.Now;
            ModifiedDate = DateTime.Now;
            Color = "LightYellow";
            Width = 300;
            Height = 300;
            IsPinned = true;
            Category = "General";
        }
    }
}