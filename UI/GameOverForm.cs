using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Media;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SampleGame.UI
{
    public partial class GameOverForm : Form
    {
        private Image GameOver;
        private Image RestartBtn;
        private Image ExitButton;

        private SoundPlayer BackGroundMusic;
        public GameOverForm()
        {
            InitializeComponent();
            this.DoubleBuffered = true;
            try
            {
                GameOver = Image.FromFile("resourses\\GameOver.png");
                RestartBtn = Image.FromFile("resourses\\RestartButton.png");
                ExitButton = Image.FromFile("resourses\\ExitButton.png");
                BackGroundMusic = new SoundPlayer("resourses\\BackgroundSound.wav");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Background image is not found: " + ex.Message);
            }
        }
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            if (GameOver != null)
            {

                g.DrawImage(GameOver, 0, 0, this.ClientSize.Width, this.ClientSize.Height);

            }
            if (RestartBtn!= null)
            {
                int buttonWidth = 190;
                int buttonHeight = 100;
                int buttonX = (this.ClientSize.Width - buttonWidth) / 5;
                int buttonY = (this.ClientSize.Height - buttonHeight) / 2 + 100;
                g.DrawImage(RestartBtn, buttonX, buttonY, buttonWidth, buttonHeight);
            }
            if (ExitButton != null)
            {
                int buttonWidth = 190;
                int buttonHeight = 100;
                int buttonX = (this.ClientSize.Width - buttonWidth) / 2;
                int buttonY = (this.ClientSize.Height - buttonHeight) / 2 + 100;
                g.DrawImage(ExitButton, buttonX, buttonY, buttonWidth, buttonHeight);
            }
            BackGroundMusic.Play();
        }
        protected override void OnMouseClick(MouseEventArgs e)
        {
            base.OnMouseClick(e);
            int buttonWidth = 190;
            int buttonHeight = 100;
            int buttonX = (this.ClientSize.Width - buttonWidth) / 5;
            int buttonY = (this.ClientSize.Height - buttonHeight) / 2 + 100;
            if (e.X >= buttonX && e.X <= buttonX + buttonWidth && e.Y >= buttonY && e.Y <= buttonY + buttonHeight)
            {
                RunningGameForm gameScreen = new RunningGameForm();
                gameScreen.Show();
                this.Hide();
                return;

            }
            int btnWidth = 190;
            int btnHeight = 100;
            int btnX = (this.ClientSize.Width - btnWidth) / 2;
            int btnY = (this.ClientSize.Height - btnHeight) / 2 + 100;
            if (e.X >= btnX && e.X <= btnX + btnWidth && e.Y >= btnY && e.Y <= btnY + btnHeight)
            {
                Application.Exit();
            }
        }
    }
}
