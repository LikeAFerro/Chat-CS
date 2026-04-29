using System.Net.Sockets;
using System.Text;

// 1. Define the Destination
// IMPORTANT: Change this to your Ubuntu/VM IP address!
string serverIp = "10.0.2.15"; 
int port = 5000;

try
{
    Console.WriteLine($"Connecting to server at {serverIp}:{port}...");

    // 2. Dial the 'Number'
    // This creates the TCP connection.
    using TcpClient client = new TcpClient(serverIp, port);
    Console.WriteLine("Connected successfully!");

    // 3. Open the Pipe (Stream)
    using NetworkStream stream = client.GetStream();

    // 4. Prepare and Send the Message
    string message = "Hello from Windows! The connection is alive.";
    byte[] data = Encoding.UTF8.GetBytes(message);

    // Write to the wire
    stream.Write(data, 0, data.Length);
    Console.WriteLine("Message sent to Fedora!");
}
catch (SocketException e)
{
    Console.WriteLine($"Connection failed: {e.Message}");
    Console.WriteLine("TIP: Check your IP address and ensure the Fedora Firewall allows port 5000.");
}