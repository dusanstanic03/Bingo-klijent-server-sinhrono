using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Timer = System.Windows.Forms.Timer;


namespace Server
{
    public partial class formaServer : Form
    {
        private Random random = new Random();
        private Timer timer = new Timer();
        private Server server;
        

        private int[] tacnaKombinacija;

        public int[] TacnaKombinacija { get => tacnaKombinacija; set => tacnaKombinacija = value; }

        public formaServer()
        {
            InitializeComponent();
            btnPokreniIgru.Enabled = true;

            PrikaziRandomKombinaciju();


            timer.Interval = 50;
            timer.Tick += Timer_Tick; //saljemo samo referencu, ne trebaju nam () jer bi to onda slalo povratnu vrednost koja nam ne treba 

        }

        private void Timer_Tick(object sender, EventArgs e)
        {

            PrikaziRandomKombinaciju();
        }




        public void PrikaziRandomKombinaciju()
        {

            int broj1 = random.Next(0, 10);
            int broj2 = random.Next(0, 10);
            int broj3 = random.Next(0, 10);
            int broj4 = random.Next(0, 10);

            lblBroj1.Text = broj1.ToString();
            lblBroj2.Text = broj2.ToString();
            lblBroj3.Text = broj3.ToString();
            lblBroj4.Text = broj4.ToString();
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            timer.Start();
        }

        private void btnStop_Click(object sender, EventArgs e)
        {
            timer.Stop();
        }

        private void btnPokreniIgru_Click(object sender, EventArgs e)
        {
            TacnaKombinacija = [int.Parse(lblBroj1.Text), int.Parse(lblBroj2.Text), int.Parse(lblBroj3.Text), int.Parse(lblBroj4.Text)];
            server = new Server(this);

            try
            {
                server.Listen();
                Thread thread = new Thread(server.Start);
                thread.IsBackground = true;
                thread.Start();
                MessageBox.Show("Uspesno pokrenut server");
                btnPokreniIgru.Enabled = false;
            }
            catch (Exception ex)
            {

                MessageBox.Show("Server: " + ex.Message);
            }


            
        }
    }
}
