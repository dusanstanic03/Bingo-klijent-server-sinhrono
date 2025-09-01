using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Zajednicki;

namespace Klijent
{
    public partial class formaLogin : Form
    {
        
        public formaLogin()
        {
            InitializeComponent();

            try
            {
                Komunikacija.Instance.Connect();
            }
            catch (SocketException ex)
            {

                MessageBox.Show("Nije moguce poevzati se sa serverom");
                return;
            }


        }

        private void btnPrijaviSe_Click(object sender, EventArgs e)
        {
            string email = tbEmail.Text;
            string sifra = tbSifra.Text;

            if (email == "")
            {
                MessageBox.Show("Niste uneli email");
                return;
            }

            if (sifra == "")
            {
                MessageBox.Show("Niste uneli sifru");
                return;
            }


            

            Komunikacija.Instance.PrijaviSe(email, sifra);

            Poruka porukaOdServera = Komunikacija.Instance.ProcitajPoruku();

            if (porukaOdServera.Operacija == Operacija.Login)
            {
                if (porukaOdServera.Uspesno == true)
                {
                    formaKlijent formaKlijent = new formaKlijent(porukaOdServera.Ime, porukaOdServera.Prezime);
                    formaKlijent.Show();
                }
                else
                {
                    MessageBox.Show("Nepostojeci korisnik! Unesite ponovo email i sifru!");
                    
                    return;
                }
            }


        }

        
        
    }
}
