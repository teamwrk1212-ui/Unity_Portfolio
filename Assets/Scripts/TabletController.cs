using UnityEngine;
using System.Net.Sockets;
using System.Text;

public class TabletController : MonoBehaviour
{
    public string pcIP = "10.174.33.79"; // USB tether default
    public int port = 5050;

    public void SendDO()
    {
        Send("DO");
        Debug.Log("Do Button Clicked");
    }

    public void SendDONT()
    {
        Send("DONT");
        Debug.Log("Dont Button Clicked");
    }

    void Send(string msg)
    {
        TcpClient client = new TcpClient(pcIP, port);
        NetworkStream stream = client.GetStream();
        byte[] data = Encoding.ASCII.GetBytes(msg);
        stream.Write(data, 0, data.Length);
        client.Close();
    }
}
