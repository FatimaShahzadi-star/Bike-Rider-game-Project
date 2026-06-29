using SampleGame.BL;
using SampleGame.DL;
using System;
using System.Drawing;
using System.Media;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SampleGame.UI
{
    public partial class RunningGameForm : Form
    {
        private Image RoadImage;
        private Image ScoreImage;
        private Image SpeedImage;
        private Image LivesImage;
        private Image HeartFullImage;
        private Image HeartEmptyImage;

        private SoundPlayer EngineSound;
        private Timer timer = new Timer();
        private int tickCount = 0;

        // Objects Management
        private BikeBL bikeBL;
        private RoadBL roadBL;
        private GameObjectDL ObjectsDL = new GameObjectDL();
        private static Random random = new Random();

        Font myFont = new Font("Arial", 16, FontStyle.Bold);
        private int totalSeconds = 300;
        private int timerTickCounter = 0;

        // 🌟 CHANGING 1: Level track karne ke liye variables add kiye
        private int currentLevel = 1;
        private int winningScore = 100; // Level 1 ka target 100 hai, Level 2 ka 250 hoga

        public RunningGameForm()
        {
            InitializeComponent();
            this.DoubleBuffered = true;
            this.KeyPreview = true;
            this.WindowState = FormWindowState.Maximized;
            this.StartPosition = FormStartPosition.CenterScreen;

            // UI Elements Images
            RoadImage = Image.FromFile("resourses\\Road.png");
            ScoreImage = Image.FromFile("resourses\\score_panel.png");
            SpeedImage = Image.FromFile("resourses\\speed_panel.png");
            LivesImage = Image.FromFile("resourses\\lives_panel.png");
            HeartFullImage = Image.FromFile("resourses\\heart_full.png");
            HeartEmptyImage = Image.FromFile("resourses\\heart_empty.png");

            // Sounds
            EngineSound = new SoundPlayer("resourses\\engine.wav");
            EngineSound.PlayLooping();
        }

        // 🌟 CHANGING 2: Load logic ko aik function mein convert kiya taake Level 2 par dobara call ho sakay
        private void RunningGameForm_Load(object sender, EventArgs e)
        {
            InitializeGameWorld();

            timer.Interval = 16;
            timer.Tick += (s, ev) =>
            {
                tickCount++;
                timerTickCounter++;

                // Clock/Timer Count Down
                if (timerTickCounter >= 62)
                {
                    if (totalSeconds > 0) totalSeconds--;
                    timerTickCounter = 0;
                }

                // Game ki difficulty barhana
                if (tickCount % 200 == 0 && timer.Interval > 8)
                    timer.Interval--;

                // POLYMORPHISM IN ACTION
                foreach (GameObjectBL obj in ObjectsDL.GetGameObjects())
                {
                    obj.Update();
                }

                // Collision aur Clean-up operations
                ObjectsDL.Collision(bikeBL);
                ObjectsDL.check(this.ClientSize.Height);

                // Game Spawning Generation Rules
                GenerateGameElements();

                // Check Game Conditions
                CheckGameStatus();

                this.Invalidate();
            };
            timer.Start();
        }

        // 🌟 CHANGING 3: Naya function jo Level ke mutabiq screen elements load karega
        private void InitializeGameWorld()
        {
            // Level 2 mein starting speed 5 ke bajay 8 hogi
            int initialSpeed = (currentLevel == 2) ? 8 : 5;

            roadBL = new RoadBL(0, 0, this.ClientSize.Width, this.ClientSize.Height, initialSpeed);
            ObjectsDL.AddObject(roadBL);

            bikeBL = new BikeBL(575, this.ClientSize.Height - 180, 150, 150);
            ObjectsDL.AddObject(bikeBL);

            // Level 2 ke starting hurdles thode mushkil aur different coordinates par honge
            if (currentLevel == 2)
            {
                ObjectsDL.AddObject(new HurdleBL(350, -100, 50, 50, initialSpeed, 0));
                ObjectsDL.AddObject(new HurdleBL(500, -350, 50, 50, initialSpeed, 1));
                ObjectsDL.AddObject(new HurdleBL(700, -600, 150, 60, initialSpeed, 2));
            }
            else // Level 1 initial hurdles
            {
                ObjectsDL.AddObject(new HurdleBL(400, -100, 50, 50, initialSpeed, 0));
                ObjectsDL.AddObject(new HurdleBL(500, -300, 50, 50, initialSpeed, 1));
                ObjectsDL.AddObject(new HurdleBL(550, -900, 150, 60, initialSpeed, 2));
            }
        }

        // 🌟 CHANGING 4: Random hurdles generation ko level ke mutabiq dynamic kiya
        private void GenerateGameElements()
        {
            // Level 2 mein objects 8 ki speed se aayenge aur jaldi spawn honge (random.Next(0, 10))
            int currentSpeed = (currentLevel == 2) ? 8 : 5;
            int spawnRate = (currentLevel == 2) ? 10 : 15;

            // Random Hurdles Generator
            if (random.Next(0, spawnRate) == 0)
            {
                int hurdleX = random.Next(320, 850);
                int type = random.Next(0, 3);
                int w = 50, h = 50;
                if (type == 2) { w = 150; h = 60; }

                ObjectsDL.AddObject(new HurdleBL(hurdleX, -60, w, h, currentSpeed, type));
            }

            // Random Coins Generator
            if (random.Next(0, 100) == 0)
            {
                ObjectsDL.AddObject(new CoinBL(random.Next(320, 850), -30, 30, 30, currentSpeed));
            }
        }

        private void RunningGameForm_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;

            // 1. Background Road draw karein
            if (roadBL != null)
            {
                g.DrawImage(RoadImage, 0, roadBL.Y, this.ClientSize.Width, this.ClientSize.Height);
                g.DrawImage(RoadImage, 0, roadBL.Y - this.ClientSize.Height, this.ClientSize.Width, this.ClientSize.Height);
            }

            // 2. Clear loop without any Type checking
            foreach (GameObjectBL obj in ObjectsDL.GetGameObjects())
            {
                obj.Draw(g);
            }

            // 3. UI/HUD Draw Logic
            DrawHUD(g);
        }

        private void DrawHUD(Graphics g)
        {
            // Panels
            g.DrawImage(ScoreImage, 10, 10, 150, 50);
            g.DrawImage(SpeedImage, 10, 70, 150, 50);
            g.DrawImage(LivesImage, 1110, 10, 150, 50);
            g.DrawImage(SpeedImage, 10, 130, 150, 50);

            // Hearts Management
            if (bikeBL != null)
            {
                g.DrawImage(bikeBL.Lives >= 3 ? HeartFullImage : HeartEmptyImage, 1130, 20, 30, 30);
                g.DrawImage(bikeBL.Lives >= 2 ? HeartFullImage : HeartEmptyImage, 1160, 20, 30, 30);
                g.DrawImage(bikeBL.Lives >= 1 ? HeartFullImage : HeartEmptyImage, 1190, 20, 30, 30);

                // Score Text
                g.DrawString(bikeBL.Score.ToString(), myFont, Brushes.Gold, 60, 22);
            }

            // Speed Text calculation
            int speedLevel = 16 - timer.Interval + 1;
            int kmh = speedLevel * 20;
            g.DrawString(kmh + " km/h", myFont, Brushes.LimeGreen, 50, 90);

            // Time Text format
            int minutes = totalSeconds / 60;
            int seconds = totalSeconds % 60;
            string timeString = string.Format("{0:00}:{1:00}", minutes, seconds);
            g.DrawString("Time: " + timeString, myFont, Brushes.Red, 30, 142);

            // 🌟 CHANGING 5: Screen par Current Level ka number display karna
            g.DrawString("LEVEL: " + currentLevel, myFont, Brushes.White, this.ClientSize.Width / 2 - 50, 20);
        }

        // 🌟 CHANGING 6: CheckGameStatus ko up-level transition ke liye refactor kiya
        private void CheckGameStatus()
        {
            if (bikeBL == null) return;

            // Loose Condition: Lives finished ya time up ho gya target score se pehle
            if (bikeBL.Lives <= 0 || (totalSeconds <= 0 && bikeBL.Score < winningScore))
            {
                EndGame("GAME OVER! Better Luck Next Time.");
                return;
            }

            // Win / Next Level Condition
            if (bikeBL.Score >= winningScore)
            {
                if (currentLevel == 1)
                {
                    // Level 1 clear ho gya! Ab Level 2 par shift karein
                    timer.Stop();
                    MessageBox.Show("Level 1 Completed! Get Ready for Level 2... 🔥");

                    currentLevel = 2;
                    winningScore = 250; // Naya Target Score 250 set kar diya
                    totalSeconds = 200;  // Level 2 mein time kam (200 seconds) kar diya taake mushkil ho

                    // Purani game list saaf karein taake naye coordinated objects aayein
                    ObjectsDL.GetGameObjects().Clear();

                    // World ko Level 2 configurations ke sath dobara setup karein
                    InitializeGameWorld();

                    timer.Start();
                }
                else if (currentLevel == 2)
                {
                    // Final Game Victory
                    EndGame("Congratulations!! You Have Beaten Level 2 and Won the Game! 🏆");
                }
            }
        }

        private void EndGame(string message)
        {
            timer.Stop();
            EngineSound.Stop();
            MessageBox.Show(message);

            this.Hide();
            GameOverForm gameOverScreen = new GameOverForm();
            gameOverScreen.ShowDialog();
            this.Close();
        }

        private void RunningGameForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Left)
            {
                bikeBL.moveLeft();
            }
            else if (e.KeyCode == Keys.Right)
            {
                bikeBL.moveRight();
            }
        }
    }
}