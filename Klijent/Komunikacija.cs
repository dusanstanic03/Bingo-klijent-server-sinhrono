using Server;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Zajednicki;

namespace Klijent
{
    public class Komunikacija
    {

        private static Komunikacija instance;
        private Socket socket;
        private NetworkStream stream;
        private StreamReader reader;
        private StreamWriter writer;

        private Komunikacija()
        {
            socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
        }

        public static Komunikacija Instance
        {
            get
            {
                if (instance == null)
                    instance = new Komunikacija();
                return instance;
            }
        }

       

        public void Connect()
        {
            Konfiguracija konfiguracija = JsonSerializer.Deserialize<Konfiguracija>(File.ReadAllText("config.json"));
            socket.Connect("127.0.0.1", konfiguracija.BrojPorta);
            stream = new NetworkStream(socket);
            reader = new StreamReader(stream);
            writer = new StreamWriter(stream);
            writer.AutoFlush = true;

            
           
        }

        public void Disconnect()
        {
            if(socket != null)
            {
                socket.Close();
            }
        }

        public Poruka ProcitajPoruku()
        {
            return JsonSerializer.Deserialize<Poruka>(reader.ReadLine());
        }

        public void PrijaviSe(string email, string sifra)
        {
            Poruka p = new Poruka()
            {
                Email = email,
                Sifra = sifra,
                Operacija = Operacija.Login              
            };

            writer.WriteLine(JsonSerializer.Serialize(p));
        }

        public void PosaljiPokusaj(int[] pokusaj)
        {
            Poruka p = new Poruka()
            {
                Pokusaj = pokusaj,
                Operacija = Operacija.ValidirajCifre

            };
            writer.WriteLine(JsonSerializer.Serialize(p));

        }


    }
}
