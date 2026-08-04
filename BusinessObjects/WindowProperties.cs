using System;
using System.Collections.Generic;
using System.Text;

namespace PaymentXP.BusinessObjects
{
    public class WindowProperties
    {
        //private string m_WindowName = "National Merchant Center";

        private const string EQUAL = "=";
        private const string COMMA = ",";

        private int m_Width;        // Controls the width of the new window.
        private int m_Height;       // Controls the height of the new window.
        //private string m_Width;        // Controls the width of the new window.
        //private string m_Height;       // Controls the height of the new window.
        private string m_Left;
        private string m_Top;
        private bool m_Location;     // Toggles the address or location box.
        private bool m_Toolbar;      // Toggles the toolbar.
        private bool m_Status;       // Toggles the status bar.
        private bool m_Menubar;      // Toggles the menu bar.
        private bool m_Scrollbars;   // Toggles the scrollbars.
        private bool m_Directories;  // Toggles the directories or links bar.
        private bool m_Resizable;    // Is the window resizable ?

        private string m_WindowName = "My Window";

        public string WindowName
        {
            get { return this.m_WindowName; }
            set { this.m_WindowName = value; }
        }

        public int Width
        {
            get { return this.m_Width; }
            set { this.m_Width = value; }
        }

        public int Height
        {
            get { return this.m_Height; }
            set { this.m_Height = value; }
        }

        public string WindowLeft
        {
            get { return this.m_Left; }
            set { this.m_Left = value; }
        }

        public string WindowTop
        {
            get { return this.m_Top; }
            set { this.m_Top = value; }
        }

        public bool Location
        {
            get { return this.m_Location; }
            set { this.m_Location = value; }
        }

        public bool Toolbar
        {
            get { return this.m_Toolbar; }
            set { this.m_Toolbar = value; }
        }

        public bool Status
        {
            get { return this.m_Status; }
            set { this.m_Status = value; }
        }

        public bool Menubar
        {
            get { return this.m_Menubar; }
            set { this.m_Menubar = value; }
        }

        public bool Scrollbars
        {
            get { return this.m_Scrollbars; }
            set { this.m_Scrollbars = value; }
        }

        public bool Directories
        {
            get { return this.m_Directories; }
            set { this.m_Directories = value; }
        }

        public bool Resizable
        {
            get { return this.m_Resizable; }
            set { this.m_Resizable = value; }
        }

        public override string ToString()
        {
            string retVal =
                //"'"           +
                            "width" + EQUAL + this.m_Width + COMMA +
                            "height" + EQUAL + this.m_Height + COMMA +
                            "left" + EQUAL + this.m_Left + COMMA +
                            "top" + EQUAL + this.m_Top + COMMA +
                            "location" + EQUAL + ConvertBoolean(this.m_Location) + COMMA +
                            "toolbar" + EQUAL + ConvertBoolean(this.m_Toolbar) + COMMA +
                            "status" + EQUAL + ConvertBoolean(this.m_Status) + COMMA +
                            "menubar" + EQUAL + ConvertBoolean(this.m_Menubar) + COMMA +
                            "scrollbars" + EQUAL + ConvertBoolean(this.m_Scrollbars) + COMMA +
                            "directories" + EQUAL + ConvertBoolean(this.m_Directories) + COMMA +
                            "resizable" + EQUAL + ConvertBoolean(this.m_Resizable);
            //"'";                            

            return retVal;
        }

        private int ConvertBoolean(bool val)
        {
            if (val)
            {
                return 1;
            }
            else
            {
                return 0;
            }
        }
    }
}
