using System.Media;
using System.Windows.Forms;

namespace _15min_timer
{
    public partial class Form1 : Form
    {
        private DateTime targetTime;
        private DateTime pauseTime;
        private DateTime startTime;
        private readonly double totalSeconds = 15 * 60;

        public Form1()
        {
            InitializeComponent();
            this.BackColor = Color.FromArgb(0, 255, 0);

            startTime = DateTime.Now;
            targetTime = startTime.AddMinutes(15);

            timer1.Start();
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

            DisplayLabel.Text = $"{remaining.Minutes:D2}:{remaining.Seconds:D2}";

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

                timer1.Start();
            }
        }
    }
}