using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.VisualBasic.ApplicationServices;
using Zajednicki;
using Timer = System.Windows.Forms.Timer;



namespace Klijent
{
    public partial class formaKlijent : Form
    {
        private Random random = new Random();
        private Timer timer1 = new Timer();
        private Timer timer2 = new Timer();
        private Timer timer3 = new Timer();
        private Timer timer4 = new Timer();
        private int brojacPokusaja = 1;
        
        public formaKlijent(string ime, string prezime)
        {
            InitializeComponent();
            this.Text = ime + " " + prezime;

            lblBroj1.Text = random.Next(0, 10).ToString();
            lblBroj2.Text = random.Next(0, 10).ToString();
            lblBroj3.Text = random.Next(0, 10).ToString();
            lblBroj4.Text = random.Next(0, 10).ToString();

            timer1.Interval = 200;
            timer2.Interval = 200;
            timer3.Interval = 200;
            timer4.Interval = 200;

            timer1.Tick += timer1_Tick;
            timer2.Tick += timer2_Tick;
            timer3.Tick += timer3_Tick;
            timer4.Tick += timer4_Tick;

            lblBrojacPokusaja.Text = brojacPokusaja.ToString();


        }

        private void timer4_Tick(object? sender, EventArgs e)
        {
            lblBroj4.Text = random.Next(0, 10).ToString();
        }

        private void timer3_Tick(object? sender, EventArgs e)
        {
            lblBroj3.Text = random.Next(0, 10).ToString();
        }

        private void timer2_Tick(object? sender, EventArgs e)
        {
            lblBroj2.Text = random.Next(0, 10).ToString();
        }

        private void timer1_Tick(object? sender, EventArgs e)
        {
            lblBroj1.Text = random.Next(0, 10).ToString();
        }

        private void btnStart1_Click(object sender, EventArgs e) => timer1.Start();
        private void btnStart2_Click(object sender, EventArgs e) => timer2.Start();
        private void btnStart3_Click(object sender, EventArgs e) => timer3.Start();
        private void btnStart4_Click(object sender, EventArgs e) => timer4.Start();
        private void btnStop1_Click(object sender, EventArgs e) => timer1.Stop();
        private void btnStop2_Click(object sender, EventArgs e) => timer2.Stop();
        private void btnStop3_Click(object sender, EventArgs e) => timer3.Stop();
        private void btnStop4_Click(object sender, EventArgs e) => timer4.Stop();

        private void btnPosalji_Click(object sender, EventArgs e)
        {
            int broj1 = int.Parse(lblBroj1.Text);
            int broj2 = int.Parse(lblBroj2.Text);
            int broj3 = int.Parse(lblBroj3.Text);
            int broj4 = int.Parse(lblBroj4.Text);
            int[] pokusaj = [broj1, broj2, broj3, broj4];
            //int pogodjeneNaMestu;
            //int pogodjeneVanMesta;


            Komunikacija.Instance.PosaljiPokusaj(pokusaj);
            Poruka odgovor = Komunikacija.Instance.ProcitajPoruku();

            if(odgovor.Operacija == Operacija.ValidirajCifre)
            {
                lblJesu.Text = odgovor.NaMestuVanMesta[0].ToString();
                lblNisu.Text = odgovor.NaMestuVanMesta[1].ToString();
                string linija = $"{brojacPokusaja}: {string.Join(" ", pokusaj)}       Na svom mestu: {odgovor.NaMestuVanMesta[0]}         Nisu na svom mestu: {odgovor.NaMestuVanMesta[1]}\n";
                richTextBox1.AppendText(linija);
                if (odgovor.NaMestuVanMesta[0] == 4)
                {
                    MessageBox.Show("Pobedili ste!");
                    //implementirati cuvanje
                    this.Close();
                }
                brojacPokusaja++;
                if(brojacPokusaja == 7)
                {
                    MessageBox.Show("Iskoristili ste sve pokusaje => izgubiili ste");
                    //implementirati cuvanje
                    this.Close();
                }
                lblBrojacPokusaja.Text = brojacPokusaja.ToString();
            }

            
        }
    }


}
