using SampleGame.BL;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Threading.Tasks;

namespace SampleGame.DL
{
    public class GameObjectDL
    {
        private List<GameObjectBL> gameObjects = new List<GameObjectBL>();

        public List<GameObjectBL> GetGameObjects()
        {
            return gameObjects;
        }

        public void AddObject(GameObjectBL obj)
        {
            gameObjects.Add(obj);
        }
        public bool check(int formHeight)
        {
            List<GameObjectBL> removedHurdles = new List<GameObjectBL>();

            foreach (GameObjectBL bl in gameObjects)
            {
                if (bl is HurdleBL hurdle && hurdle.OffScreen(formHeight))
                {
                    removedHurdles.Add(hurdle);
                }
                else if (bl is CoinBL coin && coin.Y > formHeight)
                {
                    removedHurdles.Add(coin);
                }
            }

            foreach (GameObjectBL obj in removedHurdles)
            {
                gameObjects.Remove(obj);
            }
            return false;
        }
        public void Collision(BikeBL bike)
        {
            
            Rectangle bikeHitbox = new Rectangle(
                bike.X + 30,
                bike.Y + 30,
                bike.Width - 60,
                bike.Height - 60
            );

            List<GameObjectBL> removedObjects = new List<GameObjectBL>();
            System.Media.SoundPlayer engineSound = new System.Media.SoundPlayer("resourses\\engine.wav");

            foreach (GameObjectBL obj in gameObjects)
            {
                if (obj is BikeBL || obj is RoadBL)
                {
                    continue;
                }
                if (bikeHitbox.IntersectsWith(obj.Bounds))
                {
                    // ✨ CASE A: Agar takraane wali cheez COIN hai (Polymorphism)
                    if (obj is CoinBL)
                    {
                        System.Media.SoundPlayer coinSnd = new System.Media.SoundPlayer("resourses\\Coin.wav");
                        coinSnd.Play();

                        Task.Delay(500).ContinueWith(t => { engineSound.PlayLooping(); });

                        bike.increaseScore();
                        removedObjects.Add(obj); // Coin ko screen se hatane ke liye list mein dala
                    }
                    // ✨ CASE B: Agar takraane wali cheez HURDLE / OBSTACLE hai
                    else if (obj is HurdleBL)
                    {
                        System.Media.SoundPlayer crashSnd = new System.Media.SoundPlayer("resourses\\Crash.wav");
                        crashSnd.Play();

                        Task.Delay(500).ContinueWith(t => { engineSound.PlayLooping(); });

                        bike.decreaseLives();
                        removedObjects.Add(obj); 
                    }
                }
            }
            foreach (GameObjectBL obj in removedObjects)
            {
                gameObjects.Remove(obj);
            }
        }
    }
}