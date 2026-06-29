using System;
using System.Drawing;

namespace SampleGame.BL
{
    public abstract class GameObjectBL
    {
        public int X { get; set; }
        public int Y { get; set; }
        public int Width { get; set; }
        public int Height { get; set; }
        public int Speed { get; set; }
        protected Image ObjectImage { get; set; }
        public GameObjectBL(int x, int y, int width, int height, int speed, string imagePath)
        {
            this.X = x;
            this.Y = y;
            this.Width = width;
            this.Height = height;
            this.Speed = speed;

            if (!string.IsNullOrEmpty(imagePath))
            {
                this.ObjectImage = Image.FromFile(imagePath);
            }
        }

        public Rectangle Bounds
        {
            get { return new Rectangle(X, Y, Width, Height); }
        }
        public abstract void Update();
        public virtual void Draw(Graphics g)
        {
            if (ObjectImage != null)
            {
                g.DrawImage(ObjectImage, X, Y, Width, Height);
            }
        }
    }
}