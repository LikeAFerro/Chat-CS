using System.Net;
using System.Net.Sockets;
using System.Text;

// 1. Create the 'Ear' (Listener)
// IPAddress.Any means "listen on all my network cards"
TcpListener server = new TcpListener(IPAddress.Any, 5000);
server.Start();
Console.WriteLine("Server started... Waiting for connection on port 5000");

// 2. Accept the 'Call'
// This line BLOCKS (stops) execution until someone connects
using TcpClient client = server.AcceptTcpClient();
Console.WriteLine("Client connected!");

// 3. Open the Pipe (Stream)
using NetworkStream stream = client.GetStream();
byte[] buffer = new byte[1024];

// 4. Read the Data
int bytesRead = stream.Read(buffer, 0, buffer.Length);
string message = Encoding.UTF8.GetString(buffer, 0, bytesRead);

Console.WriteLine($"Received from Windows: {message}");
server.Stop();