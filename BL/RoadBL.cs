using System;

namespace SampleGame.BL
{
    
    public class RoadBL : GameObjectBL
    {
       public RoadBL(int x, int y, int width, int height, int speed): base(x, y, width, height, speed, "resourses\\Road.png")
        {

        }
        public override void Update()
        {
            Y += Speed;

            if (Y >= Height)
            {
                Y = 0; 
            }
        }
    }
}