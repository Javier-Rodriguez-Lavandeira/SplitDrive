using System;
using System.IO.Ports;
using UnityEngine;


// Reads input from an Arduino controller over serial port.
// Arduino sends: "left,right,button1,button2\n"
//   left/right : float in [-1.0, 1.0]
//   button1/2  : 0 or 1

public class ArduinoController : MonoBehaviour
{
    public static ArduinoController Instance { get; private set; }

    //  Inspector settings 
    [Header("Serial Port")]
    public string portName = "COM9";
    public int baudRate = 9600;

    [Header("Debug")]
    public bool showDebugGUI = true;

    // Left potentiometer axis, -1 (min) to +1 (max), 0 = center
    public float LeftAxis { get; private set; }
    //Right potentiometer axis, -1 (min) to +1 (max), 0 = center
    public float RightAxis { get; private set; }
    // Left button — 1 while held
    public bool Button1 { get; private set; }
    // Right button — 1 while held.
    public bool Button2 { get; private set; }

   
    public event Action<float, float, bool, bool> OnInputReceived;

    
    private SerialPort _serial;
    private string _lastRaw = "";
    private string _lastError = "";
    private bool _connected = false;

    public float leftInput;
    public float rightInput;
    public bool button1;
    public bool button2;

     

    void Awake()
    {
        // Singleton setup — persist across scenes
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    void Start()
    {
        OpenPort();
    }

    void Update()
    {
        if (!_connected) return;

        try
        {
            // If there are bytes to read, read them
            if (_serial.BytesToRead > 0)
            {
                string line = _serial.ReadLine().Trim();
                ParseLine(line);
            }
        }
        catch (TimeoutException) { /* common exception */ }
        catch (Exception ex)
        {
            // If some error shows up
            _lastError = ex.Message;
            Debug.LogWarning($"[ArduinoController] Read error: {ex.Message}");
        }
    }

    // Closes port if the game is closed or the component is destroyed
    void OnDestroy()
    {
        ClosePort();
    }

    void OnApplicationQuit()
    {
        ClosePort();
    }

    
    // Open the serial port if theres no error
    private void OpenPort()
    {
        try
        {
            _serial = new SerialPort(portName, baudRate)
            {
                ReadTimeout = 20,   // in ms — short so Update() doesn't stall
                WriteTimeout = 20,
                DtrEnable = true  // resets Arduino on connect
            };
            _serial.Open();
            _connected = true;
            Debug.Log($"[ArduinoController] Opened {portName} @ {baudRate} baud.");
        }
        catch (Exception ex)
        {
            _lastError = ex.Message;
            _connected = false;
            Debug.LogError($"[ArduinoController] Could not open {portName}: {ex.Message}");
        }
    }

    // Closes Serial port
    private void ClosePort()
    {
        if (_serial != null && _serial.IsOpen)
        {
            _serial.Close();
            Debug.Log("[ArduinoController] Serial port closed.");
        }
        _connected = false;
    }

     
    // Parsing
    

    
    // Expected format: "left,right,button1,button2"
    // e.g. "-0.350,0.820,0,1"
 
    private void ParseLine(string line)
    {
        // Divide line by ","
        string[] data = line.Split(',');

        // If it has extra data stash the line
        if (data.Length != 4) return;

        // Parse the string Potenciometer data to float
        float.TryParse(data[0], System.Globalization.NumberStyles.Float,
            System.Globalization.CultureInfo.InvariantCulture, out leftInput);

        float.TryParse(data[1], System.Globalization.NumberStyles.Float,
            System.Globalization.CultureInfo.InvariantCulture, out rightInput);

        // Parse the string Button data to bool
        button1 = data[2] == "1";
        button2 = data[3] == "1";


    }

    
    // debug overlay
    // Shows the data on the screen on real time, can be disabled on the editor

    void OnGUI()
    {
        if (!showDebugGUI) return;

        GUILayout.BeginArea(new Rect(10, 10, 260, 130));
        GUILayout.Label("-- Arduino Controller --");
        GUILayout.Label(_connected
            ? $"Port: {portName}   connected"
            : $"Port: {portName}   DISCONNECTED");
        if (!string.IsNullOrEmpty(_lastError))
            GUILayout.Label($"Error: {_lastError}");
        GUILayout.Label($"Left  axis : {leftInput:+0.000;-0.000; 0.000}");
        GUILayout.Label($"Right axis : {rightInput:+0.000;-0.000; 0.000}");
        GUILayout.Label($"Buttons    : B1={button1}  B2={button2}");
        GUILayout.Label($"Raw        : {_lastRaw}");
        GUILayout.EndArea();
    }
}