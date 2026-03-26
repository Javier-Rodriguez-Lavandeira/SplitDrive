using System;
using System.Collections.Concurrent;
using System.Globalization;
using UnityEngine;
using System.IO.Ports;
using System.Threading.Tasks;



public class SerialReading : MonoBehaviour
{
    public string port = "COM9";
    public int baudRate = 9600;

    private SerialPort serial;
    private bool isRunning = true;

    private ConcurrentQueue<string> inboxQueue = new ConcurrentQueue<string>();

    // Your parsed values
    public float leftInput;
    public float rightInput;
    public bool button1;
    public bool button2;

    /*async void Start()
    {
        serial = new SerialPort(port, baudRate);
        serial.ReadTimeout = 1000;

        serial.Open();

        // Important for ESP32 reset
        await Task.Delay(2000);

        await Task.Run(ReadLoop);
    }

    void ReadLoop()
    {
        while (isRunning && serial.IsOpen)
        {
            try
            {
                string message = serial.ReadLine().Trim();
                inboxQueue.Enqueue(message);
            }
            catch (TimeoutException)
            {
                // completely normal  DO NOTHING
            }
            catch (Exception e)
            {
                Debug.Log("REAL Serial Error: " + e.Message);
            }
        }
    }

    void Update()
    {
        if (inboxQueue.TryDequeue(out string message))
        {
            ParseData(message);
        }
    }*/

    public void ParseData(string line)
    {
        string[] data = line.Split(',');

        if (data.Length != 4) return;

        float.TryParse(data[0], System.Globalization.NumberStyles.Float,
            System.Globalization.CultureInfo.InvariantCulture, out leftInput);

        float.TryParse(data[1], System.Globalization.NumberStyles.Float,
            System.Globalization.CultureInfo.InvariantCulture, out rightInput);

        button1 = data[2] == "1";
        button2 = data[3] == "1";

        //Debug.Log(leftInput + "" + rightInput +  button1 + button1);
    }

    /*void OnApplicationQuit()
    {
        isRunning = false;

        if (serial != null && serial.IsOpen)
            serial.Close();
    }*/
}
