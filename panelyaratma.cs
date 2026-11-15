
using System;
using System.Drawing;
using System.Media;
using System.IO;
using System.Windows.Forms;

namespace WinFormsApp14
{
    public partial class Form1 : Form
    {
        Random random = new Random();

        int xal = 0;

        SoundPlayer ses;

        public Form1()
        {
            InitializeComponent();

            lblXal.Text = "0";

            // Partlama sesini yuklemek
            string sesYolu = Path.Combine(
                Application.StartupPath,
                "explosion.wav"
            );

            ses = new SoundPlayer(sesYolu);
            ses.Load();

            // Bombanin ilk yeri
            BombaninYeriniDeyis();
        }

        // Panel yaratmaq
        private void btnPanelYarat_Click(object sender, EventArgs e)
        {
            Panel yeniPanel = new Panel();

            yeniPanel.Width = 42;
            yeniPanel.Height = 42;

            // Tesadufi rengler
            Color[] rengler =
            {
                Color.Green,
                Color.Red,
                Color.Blue,
                Color.YellowGreen,
                Color.LightGreen,
                Color.DarkBlue,
                Color.Brown,
                Color.SkyBlue,
                Color.MediumSeaGreen,
                Color.Lime
            };

            yeniPanel.BackColor =
                rengler[random.Next(rengler.Length)];

            // Tesadufi yer
            int x = random.Next(5, panelOyun.Width - 50);
            int y = random.Next(5, panelOyun.Height - 50);

            yeniPanel.Location = new Point(x, y);

            // Bombaya toxunma yoxlanisi
            Rectangle panelSahesi = yeniPanel.Bounds;
            Rectangle bombaSahesi = lblBomba.Bounds;

            if (panelSahesi.IntersectsWith(bombaSahesi))
            {
                // Partlama sesi
                ses.PlaySync();

                MessageBox.Show(
                    "Bombaya toxundun! Oyun bitdi.",
                    "Game Over",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                YeniOyun();

                return;
            }

            // Paneli oyun sahesine elave etmek
            panelOyun.Controls.Add(yeniPanel);

            // Bombani on planda saxlamaq
            lblBomba.BringToFront();

            // Xali artirmaq
            xal++;

            lblXal.Text = xal.ToString();
        }

        // Bombanin yerini deyismek
        private void btnBombaninYeriniDeyis_Click(
            object sender, EventArgs e)
        {
            BombaninYeriniDeyis();
        }

        // Bombani tesadufi yere qoymaq
        private void BombaninYeriniDeyis()
        {
            int x = random.Next(5, panelOyun.Width - 50);
            int y = random.Next(5, panelOyun.Height - 50);

            lblBomba.Location = new Point(x, y);

            lblBomba.BringToFront();
        }

        // Oyunu yeniden baslatmaq
        private void YeniOyun()
        {
            // Kohne panelleri silmek
            for (int i = panelOyun.Controls.Count - 1; i >= 0; i--)
            {
                Control element = panelOyun.Controls[i];

                if (element != lblBomba)
                {
                    panelOyun.Controls.Remove(element);
                    element.Dispose();
                }
            }

            // Xali sifirlamaq
            xal = 0;

            lblXal.Text = "0";

            // Bombanin yerini deyismek
            BombaninYeriniDeyis();
        }

        // Oyundan cixis
        private void btnCixis_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
