using System;

namespace SampleGame.BL
{
 
    public class CoinBL : GameObjectBL
    {
      
       public CoinBL(int x, int y, int width, int height, int speed)
            : base(x, y, width, height, speed, "resourses\\coin_gold.png")
        {
   
        }

        public override void Update()
        {

            Y += Speed;
        }
    }
}