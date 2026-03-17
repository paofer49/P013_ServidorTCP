using System;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;

class ServidorTCP
{
    static void Main(string[] args)
    {
        int puerto = 5010;
        TcpListener servidor = new TcpListener(IPAddress.Any, puerto);

        servidor.Start();
        Console.WriteLine($"Servidor escuchando en el puerto {puerto}...");

        // Aceptar un solo cliente
        TcpClient cliente = servidor.AcceptTcpClient();
        Console.WriteLine("Cliente conectado.");

        NetworkStream stream = cliente.GetStream();
        StreamReader reader = new StreamReader(stream, Encoding.UTF8);
        StreamWriter writer = new StreamWriter(stream, Encoding.UTF8) { AutoFlush = true };

        bool activo = true;

        while (activo)
        {
            try
            {
                string mensaje = reader.ReadLine();

                if (mensaje == null)
                    break;

                Console.WriteLine($"Cliente: {mensaje}");

                string respuesta = ProcesarComando(mensaje);

                writer.WriteLine(respuesta);

                if (mensaje.ToUpper() == "SALIR")
                {
                    activo = false;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
                break;
            }
        }

        Console.WriteLine("Cerrando conexión...");
        reader.Close();
        writer.Close();
        stream.Close();
        cliente.Close();
        servidor.Stop();
    }

    static string ProcesarComando(string comando)
    {
        string cmd = comando.Trim();

        if (cmd.ToUpper() == "HOLA")
        {
            return "Hola, cliente!";
        }
        else if (cmd.ToUpper() == "HORA")
        {
            return DateTime.Now.ToString("HH:mm:ss");
        }
        else if (cmd.ToUpper().StartsWith("MAYUS "))
        {
            string texto = cmd.Substring(6);
            return texto.ToUpper();
        }
        else if (cmd.ToUpper() == "SALIR")
        {
            return "Conexión cerrada.";
        }
        else
        {
            return "Comando no reconocido.";
        }
    }
}