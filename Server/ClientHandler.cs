using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Zajednicki;

namespace Server
{
    internal class ClientHandler
    {
        private readonly Socket socket;
        private Server server;
        private NetworkStream stream;
        private StreamReader reader;
        private StreamWriter writer;
       
        



        public ClientHandler(Socket socket, Server server)
        {
            this.socket = socket;
            this.server = server;
            stream = new NetworkStream(socket);
            reader = new StreamReader(stream);
            writer = new StreamWriter(stream);
            writer.AutoFlush = true;
        }

        public void HandleRequests()
        {
            try
            {
                while (true)
                {
                    Poruka porukaOdKlijenta = JsonSerializer.Deserialize<Poruka>(reader.ReadLine());
                    Poruka porukaZaKlijenta = new Poruka();

                    switch (porukaOdKlijenta.Operacija)
                    {
                        case Operacija.Login:
                            User user = server.VratiUsera(porukaOdKlijenta.Email, porukaOdKlijenta.Sifra);
                            if (user != null)
                            {
                                //porukaZaKlijenta.Email = porukaOdKlijenta.Email;
                                //porukaZaKlijenta.Sifra = porukaOdKlijenta.Sifra;
                                porukaZaKlijenta.Ime = user.Ime;
                                porukaZaKlijenta.Prezime = user.Prezime;
                                porukaZaKlijenta.Operacija = Operacija.Login;
                                porukaZaKlijenta.Uspesno = true;
                            }
                            else
                            {
                                porukaZaKlijenta.Operacija = Operacija.Login;
                                porukaZaKlijenta.Uspesno = false;
                            }
                        break;

                        case Operacija.ValidirajCifre:
                            porukaZaKlijenta.Operacija = Operacija.ValidirajCifre;
                            porukaZaKlijenta.NaMestuVanMesta = server.ValidirajCifre(porukaOdKlijenta.Pokusaj);
                        break;
                    }

                    writer.WriteLine(JsonSerializer.Serialize(porukaZaKlijenta));
                }
            }
            catch (IOException ex)
            {

                Debug.WriteLine(ex.Message);
            }
            catch (SocketException ex)
            {

                Debug.WriteLine(ex.Message);
            }

            

            finally
            {
                server.RemoveClient(this);
            }
        }

        internal void Stop()
        {
            socket.Shutdown(SocketShutdown.Both);
            socket.Close();
        }
    }
}
