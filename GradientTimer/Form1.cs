using System.Media;

namespace GradientTimer
{
    public partial class Form1 : Form
    {
        private DateTime targetTime;
        private DateTime pauseTime;
        private DateTime startTime;
        private double totalSeconds;

        public Form1()
        {
            InitializeComponent();
            this.BackColor = Color.FromArgb(0, 255, 0);

            totalSeconds = LoadDuration();
            DisplayLabel.Text = TimeSpan.FromSeconds(totalSeconds).ToString(@"mm\:ss");

            startTime = DateTime.Now;
            targetTime = startTime.AddSeconds(totalSeconds);

            timer1.Start();
        }

        private static double LoadDuration()
        {
            int min = 10;
            int sec = 0;

            string path = Path.Combine(AppContext.BaseDirectory, "timer.txt");

            if (File.Exists(path))
            {
                foreach (string line in File.ReadAllLines(path))
                {
                    string[] parts = line.Split('=', 2);
                    if (parts.Length != 2) continue;

                    string key = parts[0].Trim().ToLower();
                    if (!int.TryParse(parts[1].Trim(), out int value)) continue;

                    if (key == "min") min = value;
                    else if (key == "sec") sec = value;
                }
            }

            int total = min * 60 + sec;
            return total > 0 ? total : 600;
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            TimeSpan remaining = targetTime - DateTime.Now;

            if (remaining.TotalSeconds <= 0)
            {
                DisplayLabel.Text = "DONE!";

                SoundPlayer player = new SoundPlayer("alarm.wav");
                player.Play();

                timer1.Stop();
                return;
            }

            DisplayLabel.Text = $"{(int)remaining.TotalMinutes:D2}:{remaining.Seconds:D2}";

            double elapsed = (DateTime.Now - startTime).TotalSeconds;
            double progress = elapsed / totalSeconds;

            progress = Math.Min(Math.Max(progress, 0), 1);

            int red = (int)(255 * progress);
            int green = (int)(255 * (1 - progress));

            this.BackColor = Color.FromArgb(red, green, 0);
        }

        private void DisplayLabel_Click(object sender, EventArgs e)
        {
            if (timer1.Enabled)
            {
                timer1.Stop();
                pauseTime = DateTime.Now;
                this.BackColor = Color.Blue;
            }
            else
            {
                TimeSpan pauseSpan = DateTime.Now - pauseTime;
                targetTime += pauseSpan;
                startTime += pauseSpan;

                timer1.Start();
            }
        }
    }
}