using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;

namespace Paysafe.RapidConnect.Utility
{
    [Flags]
    public enum ClientState
    {
        UNKNOWN = 0x00,

        /// <summary>
        /// not initialized should only be set on initializing of a global variable with type ClientState
        /// </summary>
        NOT_INITIALIZED = 0X02,
        DISCONNECTED = 0x04,
        INITIALIZING = 0x08,
        RESTARTING = 0x10,
        CONNECTED = 0x40,
        CONNECTION_FAILED = 0x80
    }


    /// <summary>
    /// We'll use this class to store response data received from Rapid Connect
    /// </summary>
    internal class RCSocketData 
    {
        /// <summary>
        /// stores buffer data received from socket
        /// </summary>
        public byte[] ReceiveBuffer
        {
            get;
            set;
        }

        /// <summary>
        /// stores the data copied from ReceiveBuffer
        /// </summary>
        public byte[] Data
        {
            get;
            set;
        }

        public RCSocketData(int bufferSize)
        {
            this.ReceiveBuffer = new byte[bufferSize];
            this.Data = new byte[0];
        }
        
        public void AppendData(int iBytesReceived)
        {
            //we're using threaded sockets, so we've gotta lock the data buffer up
            lock (this.Data)
            {
                //create a byte array to store the existing buffer 
                //and the new bytes received from the socket
                byte[] temp = new byte[this.Data.Length + iBytesReceived];

                //first copy the byte buffer into the temp array
                Buffer.BlockCopy(this.Data, 0, temp, 0, this.Data.Length);

                //now we copy the new bytes received from the 
                //receive buffer into the temp array
                Buffer.BlockCopy(this.ReceiveBuffer, 0, temp, this.Data.Length, iBytesReceived);

                //now we assign the data buffer with the temp array
                this.Data = temp;
            }
        }

        public void RemoveData(int iBytesToRemove)
        {
            //we're using threaded sockets, so we've gotta lock the buffer up
            lock (this.Data)
            {
                if (iBytesToRemove > this.Data.Length)
                {
                    //since the number of bytes we want to remove is greater than
                    //the amount of bytes we have in the buffer, we'll just remove everything
                    this.Data = new byte[0];
                }
                else
                {
                    //we'll remove the first iBytesToRemove bytes of the buffer

                    //first we create a temp array of bytes with the total byte buffer
                    //minus the number of bytes we want to remove
                    byte[] temp = new byte[this.Data.Length - iBytesToRemove];

                    //copy the remaining bytes in the buffer to the temp array
                    Buffer.BlockCopy(this.Data, iBytesToRemove, temp, 0, this.Data.Length - iBytesToRemove);

                    //assign the temp array to the buffer
                    this.Data = temp;
                }
            }
        }

    }

    internal class ResponseHandler
    {
        private string _TransRefNo = "";
        private byte[] _Response;
        private System.Threading.ManualResetEvent _RWaitHandle;

        public ResponseHandler(string transRef, System.Threading.ManualResetEvent waitHandler)
        {
            this._TransRefNo = transRef;
            this._RWaitHandle = waitHandler;
        }

        public string TransRefNo
        {
            get { return this._TransRefNo; }
        }

        public byte[] ResponseBytes
        {
            get { return this._Response; }
            set { this._Response = value; }
        }

        public System.Threading.ManualResetEvent WaitHandle
        {
            get { return this._RWaitHandle; }
        }
    }


}
