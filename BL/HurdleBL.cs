using System;

namespace SampleGame.BL
{
    public class HurdleBL : GameObjectBL
    {
        public int ImageType { get; private set; }
        public HurdleBL(int x, int y, int width, int height, int speed, int imageType): base(x, y, width, height, speed, GetImagePath(imageType))
        {
            this.ImageType = imageType;
        }
        private static string GetImagePath(int type)
        {
            if (type == 0) return "resourses\\Fire.png";
            if (type == 1) return "resourses\\Barrier2.png";
            return "resourses\\wood.png"; 
        }
        public bool OffScreen(int formHeight)
        {
            return Y > formHeight;
        }
        public override void Update()
        {
            Y += Speed;
        }
    }
}