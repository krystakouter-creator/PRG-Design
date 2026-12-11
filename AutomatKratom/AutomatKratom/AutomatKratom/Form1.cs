using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace AutomatKratom
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            NaplnMrizkuProduktu();
        }

        private void NaplnMrizkuProduktu()
        {
            Color zelena = Color.FromArgb(76, 175, 80);
            Color cervena = Color.FromArgb(229, 57, 53);
            Color bila = Color.FromArgb(224, 224, 224);
            Color zluta = Color.FromArgb(253, 216, 53);
            Color zlata = Color.FromArgb(230, 168, 23);
            Color modra = Color.FromArgb(66, 165, 245);
            Color fialova = Color.FromArgb(171, 71, 188);

            // 1. řada - Zelené druhy
            tlpProdukty.Controls.Add(VytvorKartu("ZELENÝ MAENG DA (50g)", "150 Kč", "(Sklad: 12 ks)", zelena, "sacek", false, null), 0, 0);
            tlpProdukty.Controls.Add(VytvorKartu("ZELENÝ ELEPHANT (50g)", "155 Kč", "(Sklad: 8 ks)", zelena, "sacek", false, null), 1, 0);
            tlpProdukty.Controls.Add(VytvorKartu("ZELENÝ ENTIKONG (50g)", "160 Kč", "(Sklad: 5 ks)", zelena, "sacek", false, null), 2, 0);

            // 2. řada - Červené druhy
            tlpProdukty.Controls.Add(VytvorKartu("ČERVENÝ BALI (50g)", "160 Kč", "(Sklad: 14 ks)", cervena, "sacek", false, null), 0, 1);
            tlpProdukty.Controls.Add(VytvorKartu("ČERVENÝ MAENG DA (50g)", "165 Kč", "(Sklad: 9 ks)", cervena, "sacek", false, null), 1, 1);
            tlpProdukty.Controls.Add(VytvorKartu("ČERVENÝ BORNEO (50g)", "155 Kč", "(Sklad: 6 ks)", cervena, "sacek", false, null), 2, 1);

            // 3. řada - Bílé a žluté druhy (Bílý Maeng Da je zvýrazněný jako vybraný)
            tlpProdukty.Controls.Add(VytvorKartu("BÍLÝ BORNEO (50g)", "150 Kč", "(Sklad: 11 ks)", bila, "sacek", false, null), 0, 2);
            tlpProdukty.Controls.Add(VytvorKartu("BÍLÝ MAENG DA (50g)", "160 Kč", "(Sklad: 7 ks)", bila, "sacek", true, null), 1, 2);
            tlpProdukty.Controls.Add(VytvorKartu("ŽLUTÝ SUMATRA (50g)", "170 Kč", "(Sklad: 4 ks)", zluta, "sacek", false, null), 2, 2);

            // 4. řada - Gold, kapsle a shot
            tlpProdukty.Controls.Add(VytvorKartu("GOLD MAENG DA (50g)", "180 Kč", "(Sklad: 8 ks)", zlata, "sacek", false, null), 0, 3);
            tlpProdukty.Controls.Add(VytvorKartu("KRATOM KAPSLE (60ks)", "190 Kč", "(Sklad: 15 ks)", modra, "kapsle", false, null), 1, 3);
            tlpProdukty.Controls.Add(VytvorKartu("EXTRAKT SHOT (15ml)", "130 Kč", "(Sklad: 22 ks)", fialova, "shot", false, null), 2, 3);
        }

        private Panel VytvorKartu(string nazev, string cena, string sklad, Color barvaKategorie, string typObalu, bool jeVybrana, Image vlastniObrazek)
        {
            // Vnější panel tvoří 2px barevný rámeček kolem karty
            Panel vnejsiRamecek = new Panel
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(5),
                Padding = new Padding(2),
                BackColor = barvaKategorie,
                Cursor = Cursors.Hand
            };

            // Vnitřní pozadí karty
            Panel vnitrek = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = jeVybrana ? Color.FromArgb(85, 90, 88) : Color.FromArgb(34, 38, 36)
            };

            // Horní barevný pruh
            Panel horniPruh = new Panel
            {
                Dock = DockStyle.Top,
                Height = 14,
                BackColor = barvaKategorie
            };

            // Levý PictureBox s obrázkem produktu
            PictureBox pbProdukt = new PictureBox
            {
                Dock = DockStyle.Left,
                Width = 72,
                SizeMode = PictureBoxSizeMode.Zoom,
                Padding = new Padding(6, 8, 2, 8),
                Image = vlastniObrazek != null ? vlastniObrazek : VytvorNahledProduktu(barvaKategorie, typObalu)
            };

            // Pravý textový blok (Název + Cena + Sklad)
            TableLayoutPanel texty = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2,
                Padding = new Padding(0, 6, 4, 6)
            };
            texty.RowStyles.Add(new RowStyle(SizeType.Percent, 68F));
            texty.RowStyles.Add(new RowStyle(SizeType.Percent, 32F));

            Label lblNazevACena = new Label
            {
                Dock = DockStyle.Fill,
                ForeColor = Color.White,
                TextAlign = ContentAlignment.BottomCenter,
                Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
                Text = nazev + "\n" + cena
            };

            Label lblSklad = new Label
            {
                Dock = DockStyle.Fill,
                ForeColor = Color.Gainsboro,
                TextAlign = ContentAlignment.TopCenter,
                Font = new Font("Segoe UI", 8.5F, FontStyle.Regular),
                Text = sklad
            };

            texty.Controls.Add(lblNazevACena, 0, 0);
            texty.Controls.Add(lblSklad, 0, 1);

            vnitrek.Controls.Add(texty);
            vnitrek.Controls.Add(pbProdukt);
            vnitrek.Controls.Add(horniPruh);
            vnejsiRamecek.Controls.Add(vnitrek);

            return vnejsiRamecek;
        }

        // Vykreslí zástupný obrázek obalu (doypack sáček / dóza kapslí / lahvička) pro wireframe
        private Bitmap VytvorNahledProduktu(Color barva, string typObalu)
        {
            Bitmap bmp = new Bitmap(80, 110);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Color.Transparent);

                if (typObalu == "kapsle")
                {
                    // Dóza s kapslemi + bílé víčko
                    using (SolidBrush telo = new SolidBrush(Color.FromArgb(190, 210, 210, 210)))
                    using (SolidBrush vicko = new SolidBrush(Color.White))
                    using (SolidBrush pilulka = new SolidBrush(Color.FromArgb(200, 185, 175, 130)))
                    {
                        g.FillRectangle(vicko, 20, 10, 40, 14);
                        g.FillRectangle(telo, 16, 24, 48, 76);
                        g.FillEllipse(pilulka, 24, 35, 12, 22);
                        g.FillEllipse(pilulka, 42, 48, 12, 22);
                        g.FillEllipse(pilulka, 26, 66, 12, 22);
                    }
                }
                else if (typObalu == "shot")
                {
                    // Malá lahvička + kapátko
                    using (SolidBrush lahvicka = new SolidBrush(Color.FromArgb(90, 60, 45)))
                    using (SolidBrush vicko = new SolidBrush(Color.FromArgb(30, 30, 30)))
                    using (SolidBrush etiketa = new SolidBrush(Color.FromArgb(230, 230, 230)))
                    {
                        g.FillRectangle(vicko, 32, 8, 16, 18);
                        g.FillRectangle(vicko, 27, 24, 26, 10);
                        g.FillRectangle(lahvicka, 24, 34, 32, 66);
                        g.FillRectangle(etiketa, 24, 52, 32, 28);
                    }
                }
                else
                {
                    // Doypack sáček v barvě kategorie + prášek uvnitř
                    using (SolidBrush sacek = new SolidBrush(barva))
                    using (SolidBrush prasek = new SolidBrush(Color.FromArgb(140, 115, 110, 65)))
                    using (Pen obrys = new Pen(Color.FromArgb(120, 255, 255, 255), 1.5f))
                    {
                        g.FillRectangle(sacek, 12, 12, 56, 88);
                        g.FillRectangle(prasek, 15, 42, 50, 55);
                        g.DrawLine(obrys, 14, 24, 66, 24); // zip uzávěr
                    }
                }
            }
            return bmp;
        }
    }
}