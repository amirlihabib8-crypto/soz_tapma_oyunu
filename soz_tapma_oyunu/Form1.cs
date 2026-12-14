// ozumden besi sertler elave tmisen birde bezi xeta aldigim hsielrde ai istifade olunub
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace soz_tapma_oyunu
{
    public partial class Form1 : Form
    {
        string[] sozler = { "kitab", "komputer", "proqram", "ekran", "internet", "sistem", "fayl", "klaviatura", "ad", "kod" };
        string soz;
        Label[] herfLabels;                  
        bool[] gizli;                       
        List<char> yanlis = new List<char>();   
        List<char> yoxlanan = new List<char>();
        int secilen = -1;                    
        int can;
        Random rnd = new Random();

        public Form1()
        {
            InitializeComponent();
            YeniOyun();
        }

        private void YeniOyun()
        {
            soz = sozler[rnd.Next(sozler.Length)];
            yanlis.Clear();
            yoxlanan.Clear();
            secilen = -1;
            can = 3;

            
            int gizliSay;
            if (soz.Length <= 2)
                gizliSay = 1;
            else if (soz.Length <= 5)
                gizliSay = 2;
            else
                gizliSay = 3;

            gizli = new bool[soz.Length];

            
            int gizlendi = 0;
            while (gizlendi < gizliSay)
            {
                int i = rnd.Next(soz.Length);
                if (!gizli[i])
                {
                    gizli[i] = true;
                    gizlendi++;
                }
            }

            LabelleriQur();
            label2.Text = "Qalan can: " + can;
            textBox1.Focus();
        }

       
        private void LabelleriQur()
        {
            panel1.Controls.Clear();
            herfLabels = new Label[soz.Length];

            for (int i = 0; i < soz.Length; i++)
            {
                Label lb = new Label();
                lb.Font = new Font("Consolas", 24F);
                lb.AutoSize = false;
                lb.Size = new Size(36, 45);
                lb.TextAlign = ContentAlignment.MiddleCenter;
                lb.Tag = i;                  
                lb.Cursor = Cursors.Hand;
                lb.Click += Label_Click;

                if (gizli[i])
                    lb.Text = "_";
                else
                    lb.Text = soz[i].ToString();

                herfLabels[i] = lb;
                panel1.Controls.Add(lb);
            }
        }

      
        private void Label_Click(object sender, EventArgs e)
        {
            Label lb = (Label)sender;
            int i = (int)lb.Tag;

            if (!gizli[i]) return;           

           
            if (secilen != -1)
                herfLabels[secilen].BackColor = Color.Transparent;

            secilen = i;
            lb.BackColor = Color.LightYellow;   
            textBox1.Focus();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string giris = textBox1.Text.ToLower();
            textBox1.Clear();
            textBox1.Focus();

            if (secilen == -1)
            {
                MessageBox.Show("Əvvəlcə bir boşluğa klikləyin!");
                return;
            }

            if (giris.Length != 1)
            {
                MessageBox.Show("Bir hərf yazın!");
                return;
            }

            char herf = giris[0];

            if (yoxlanan.Contains(herf))
            {
                can--;
                label2.Text = "Qalan can: " + can;
                if (can == 0)
                {
                    MessageBox.Show("Uduzdunuz! Söz: " + soz);
                    YeniOyun();
                }
                return;
            }

            yoxlanan.Add(herf);

            if (soz[secilen] == herf)
            {
               
                gizli[secilen] = false;
                herfLabels[secilen].Text = herf.ToString();
                herfLabels[secilen].BackColor = Color.Transparent;
                herfLabels[secilen].Cursor = Cursors.Default;
                secilen = -1;
            }
            else
            {
                can--;                       
            }

            label2.Text = "Qalan can: " + can;

           
            bool hamisiAcildi = true;
            for (int i = 0; i < gizli.Length; i++)
            {
                if (gizli[i]) hamisiAcildi = false;
            }

            if (hamisiAcildi)
            {
                MessageBox.Show("Qazandınız! Söz: " + soz);
                YeniOyun();
            }
            else if (can == 0)
            {
                MessageBox.Show("Uduzdunuz! Söz: " + soz);
                YeniOyun();
            }
        }
    }
}