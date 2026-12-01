using System;
using System.Collections.Generic;
using System.Text;

namespace SmartHomeController
{
    public class DeviceStorage
    {
        // private fields
        private string filePath;
        
        // public property
        public string FilePath
        {
            get { return filePath; }
            set { filePath = value; }
        }

        //  Constructor
        public DeviceStorage(string filePath)
        {
            this.FilePath = filePath;
        }

        public bool FileExists()
        {
        return File.Exists(filePath);
        
        }

        public void Load()
        {
            List<SmartDevice> devices = new List<SmartDevice>();
            string[] lines = File.ReadAllLines(filePath);

            foreach(string line in lines)
            {
                individualDevice SmartDevice = SmartDevice.FromCsv(line);
                individualDevice.Add(individualDevice);
                devices.Add(SmartDevice.FromCsv(line));
            }
        }
        private void FromCsv(string line)
        {
            string[] parts = line.Split(',');
            string type = parts[0].Trim();
            int id = int.Parse(parts[1].Trim());
            string name = parts[2].Trim();
            bool on = bool.Parse(parts[3].Trim());

            switch (type)
            {
                case "Light":
                    double brightness = double.Parse(parts[4].Trim());
                    string colour = parts[5].Trim();
                    return new SmartLight(brightness, colour, id, name, on);
               case "Speaker":
                    int volume = int.Parse(parts[4].Trim());
                    bool isPlaying = parts[5].Trim() == "YES";
                    return new SmartSpeaker(volume, isPlaying, id, name, on);
                case "Thermostat":
                    double currentTemp = double.Parse(parts[4].Trim());
                    double targetTemp = double.Parse(parts[5].Trim());
                    return new SmartThermostat(id, name, on, currentTemp, targetTemp);
                case "Camera":
                    string resolution = parts[4].Trim();
                    bool recordingStatus = parts[5].Trim() == "RECORDING";
                    return new SmartSecurityCamera(id, name, on, resolution, recordingStatus);
             
                default:
                    throw new ArgumentException($"Unknown device type: {type}");
            }
        }
    }
}
