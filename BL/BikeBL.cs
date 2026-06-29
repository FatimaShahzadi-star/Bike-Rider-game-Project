using System;

namespace SampleGame.BL
{
    public class BikeBL : GameObjectBL
    {
 
        private int leftBoundary = 280;
        private int rightBoundary = 850;
        private int score;
        private int lives;

  
        public BikeBL(int x, int y, int width, int height) : base(x, y, width, height, 20, "resourses\\Bike.png")
        {
            this.score = 0;
            this.lives = 3;
        }

        public int LeftBoundary
        {
            get { return leftBoundary; }
            set { leftBoundary = value; }
        }

        public int RightBoundary
        {
            get { return rightBoundary; }
            set { rightBoundary = value; }
        }

        public int Score
        {
            get { return score; }
            set { score = value; }
        }

        public int Lives
        {
            get { return lives; }
            set { lives = value; }
        }

        // 4. Methods / Functions
        public void IncreaseSpeed()
        {
            // Base class ki Speed property ko use kar rahe hain
            Speed++;
        }

        public void moveLeft()
        {
            // Base class ke capital 'X' aur 'Speed' ko use karein
            if (X > leftBoundary)
            {
                X -= Speed;
            }
        }

        public void moveRight()
        {
    
            if (X < rightBoundary)
            {
                X += Speed;
            }
        }

        public void increaseScore()
        {
            score += 10;
        }

        public void decreaseLives()
        {
            lives -= 1;
        }

        // 5. Abstraction: Base class ka abstract method implementation
        public override void Update()
        {
          
        }
    }
}