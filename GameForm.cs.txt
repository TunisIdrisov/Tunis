using System;
using System.Drawing;
using System.Windows.Forms;

namespace StarTapGame
{
    public partial class GameForm : Form
    {
        int xal = 0;
        int vaxt = 30;
        Random random = new Random();

        public GameForm()
        {
            InitializeComponent();
            timer2.Tick += timer2_Tick;
        }

        private void GameForm_Load(object sender, EventArgs e)
        {
            pictureBox1.Visible = false;
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            xal = 0;
            vaxt = 30;

            label2.Text = xal.ToString();
            label4.Text = vaxt.ToString();

            button1.Enabled = false;
            pictureBox1.Visible = true;

            UlduzHereket();

            timer1.Start();
            timer2.Start();
        }


        private void UlduzHereket()
        {
            int x = random.Next(0, ClientSize.Width - pictureBox1.Width);

            int y = random.Next(panel1.Bottom, ClientSize.Height - pictureBox1.Height);

            pictureBox1.Location = new Point(x, y);
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            xal++;
            label2.Text = xal.ToString();

            UlduzHereket();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            vaxt--;
            label4.Text = vaxt.ToString();

            if (vaxt == 0)
            {
                timer1.Stop();
                timer2.Stop();

                pictureBox1.Visible = false;
                button1.Enabled = true;

                MessageBox.Show("Oyun bitdi! Xal: " + xal);
            }
        }

        private void timer2_Tick(object sender, EventArgs e)
        {
            UlduzHereket();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            button1_Click_1(sender, e);
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {
        }

        private void label2_Click(object sender, EventArgs e)
        {
        }

        private void label4_Click(object sender, EventArgs e)
        {
        }

        private void linkLabel1_LinkClicked(object sender,
            LinkLabelLinkClickedEventArgs e)
        {
        }
    }
}