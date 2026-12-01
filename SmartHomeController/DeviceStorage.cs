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
        return File.Exists(FilePath);
        
        }


    }
}
