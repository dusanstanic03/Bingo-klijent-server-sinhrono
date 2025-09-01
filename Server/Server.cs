using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Threading.Tasks;

namespace Server
{

    
    public class Server  
    {
        private Socket serverSocket;
        private formaServer frmServer;
        private int[] tacnaKombinacija;



        public Server(formaServer frmServer)
        {
            serverSocket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
            this.frmServer = frmServer;
            tacnaKombinacija = frmServer.TacnaKombinacija;
        }

        private List<User> users = new List<User>()
        {
            new User() { Email = "ds@gmail.com", Sifra = "11", Ime = "Dule", Prezime = "Savic" },

            new User() { Email = "sl@gmail.com", Sifra = "12", Ime = "Sasa", Prezime = "Lazarevic" }
        };

        public List<User> Users { get => users; set => users = value; }
        

        public void Listen()
        {
            Konfiguracija konfiguracija = JsonSerializer.Deserialize<Konfiguracija>(File.ReadAllText("config.json"));
            int brojPorta = konfiguracija.BrojPorta;

            serverSocket.Bind(new IPEndPoint(IPAddress.Parse("127.0.0.1"), brojPorta));
            serverSocket.Listen();
        }

        private List<ClientHandler> handlers = new List<ClientHandler>();
        internal List<ClientHandler> Handlers { get => handlers; set => handlers = value; }

        public void Start()
        {
            try
            {
                while (true)
                {
                    Socket clientSocket = serverSocket.Accept();
                    ClientHandler handler = new ClientHandler(clientSocket, this);
                    Handlers.Add(handler);
                    Thread nit = new Thread(handler.HandleRequests); //ne trebaju nam (), ovo je refenenca na funkciju
                    nit.IsBackground = true;
                    nit.Start(); 
                }
            }
            catch (SocketException ex)
            {

               Debug.WriteLine(ex.Message);
            }
        }

        public void Stop()
        {
            if(serverSocket != null)
            {
                serverSocket.Close();
                foreach(ClientHandler handler in Handlers)
                {
                    handler.Stop();
                }
            }
        }

        internal void RemoveClient(ClientHandler clientHandler)
        {
            try
            {
                Handlers.Remove(clientHandler);
            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message);
            }
        }


        public User VratiUsera(string email, string sifra)
        {
            foreach (User user in Users)
            {
                if (user.Email == email && user.Sifra == sifra)
                {
                    return user;
                }
            }
            return null;
        }


       

        public int[] ValidirajCifre(int[] pokusajKombinacija)
        {
            int pogodjeneNaMestu = 0;
            int pogodjeneVanMesta = 0;
            bool[] iskorisceneTacne = new bool[4];
            bool[] iskoriscenePokusaj = new bool[4];


            //1. pogodjene na svom mestu
            for (int i = 0; i <= 3; i++)
            {
                if (pokusajKombinacija[i] == tacnaKombinacija[i])
                {
                    pogodjeneNaMestu++;
                    iskorisceneTacne[i] = true;
                    iskoriscenePokusaj[i] = true;
                }
            }

            //2. pogodjene van svog mesta
            for(int i = 0;i <= 3; i++)
            {
                if (iskoriscenePokusaj[i])
                    continue;

                for(int j = 0; j <= 3; j++)
                {
                    if (iskorisceneTacne[j])
                        continue;

                    if(pokusajKombinacija[i] == tacnaKombinacija[j])
                    {
                        pogodjeneVanMesta++;
                        iskorisceneTacne[j] = true;
                        iskoriscenePokusaj[i] = true;
                        break; //!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!
                    }
                }
            }

            return [pogodjeneNaMestu, pogodjeneVanMesta];
        }

        
    }
}
