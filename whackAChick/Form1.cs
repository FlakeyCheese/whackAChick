using System.Media;
using System.Numerics;
using static System.Windows.Forms.DataFormats;

namespace whackAChick
{
    public partial class Form1 : Form
    {
        public static List<Chick> chickList = new List<Chick>();
        // The player making the current sound.
        private SoundPlayer Player = null;
        int escaped = 0;
        int score = 0;
        bool soundOn = true;
        public Form1()
        {
            InitializeComponent();
            PlayWav(Properties.Resources.Squeal, false);
        }


        private void NewChick_Tick(object sender, EventArgs e)
        {
            Chick chick = new Chick(this);
            chickList.Add(chick);
            lblEscaped.Text = $"Escaped: {escaped}";
            lblScore.Text = $"Score: {score}";
        }

        private void Animate_Tick(object sender, EventArgs e)
        {
            // iterate in reverse so we can remove items safely while updating
            for (int i = chickList.Count - 1; i >= 0; i--)
            {
                var c = chickList[i];
                c.Move();

                // consider the sprite width so we only remove once fully off-screen
                int right = c.X + (c.chicken?.Width ?? 0);// if the chicken image is null, we treat its width as 0 to avoid errors
                if (c.X > this.ClientSize.Width || right < 0)
                {
                    chickList.RemoveAt(i);
                    escaped++;
                }
            }

            Invalidate();

        }

        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            foreach (Chick c in chickList)
            {
                c.PaintChick(e.Graphics);
            }
        }

        private void Form1_Click(object sender, EventArgs e)
        {
            Point clickPoint = this.PointToClient(Cursor.Position);
            for (int i = chickList.Count - 1; i >= 0; i--)
            {
                var c = chickList[i];
                if (c.IsHit(clickPoint))
                {
                    chickList.RemoveAt(i);
                    score++;
                    if (soundOn)
                    {
                        PlayWav(Properties.Resources.Squeal, false);//play sound
                    }
                    break; // only allow hitting one chick per click
                }
            }
        }
        // Dispose of the current player and
        // play the indicated WAV file.
        private void PlayWav(Stream stream, bool play_looping)
        {
            // Stop the player if it is running.
            if (Player != null)
            {
                Player.Stop();
                Player.Dispose();
                Player = null;
            }

            // If we have no stream, we're done.
            if (stream == null) return;

            // Make the new player for the WAV stream.
            Player = new SoundPlayer(stream);

            // Play.
            if (play_looping)
                Player.PlayLooping();
            else
                Player.Play();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if(soundOn)
            {
                PlayWav(null, false); // stop any currently playing sound
                button1.Text = "Sound On";
                soundOn = false;
            }
            else
            {
                PlayWav(Properties.Resources.Squeal, false); // play a sound to indicate sound is on
                button1.Text = "Sound Off";
                soundOn = true;
            }
        }
    }
}
