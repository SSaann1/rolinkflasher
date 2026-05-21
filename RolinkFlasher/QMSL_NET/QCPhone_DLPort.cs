using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO.Ports;
using System.Threading;

namespace xPlusProject.QMSL_NET
{
    internal class QCPhone_DLPort
    {
        #region members
        SerialPort comport = new SerialPort();
        #endregion

        #region consturct
        public QCPhone_DLPort()
        {
        }
        #endregion

        #region private methods
        #endregion

        #region properties
        public string ComportName
        {
            get { return this.comport.PortName; }
        }
        #endregion

        #region methods
        public bool Open(uint comport)
        {
            this.comport = new SerialPort();
            this.comport.PortName = string.Format("COM{0}", comport);
            this.comport.BaudRate = 115200*1;
            //this.comport.BaudRate = 921600;
            this.comport.DataBits = 8;
            this.comport.StopBits = StopBits.One;
            //port.Parity = Parity.None;
            this.comport.ReceivedBytesThreshold = 1;
            this.comport.RtsEnable = true;
            this.comport.WriteTimeout = 5000;
            this.comport.ReadTimeout = 5000;
            this.comport.WriteBufferSize = 32768;
            this.comport.ReadBufferSize = 32768;

            try
            {
                this.comport.Open();
                Thread.Sleep(50);
            }
            catch (System.Exception ex)
            {
                this.comport = new SerialPort();
                this.comport.Close();
                this.comport.Dispose();
                return false;
            }

            if (this.comport.IsOpen)
            {
                return true;
            }
            return false;
        }
        public bool Open(uint comport, int tryTimes)
        {
            for (int i = 0; i < tryTimes; i++ )
            {
                bool result = this.Open(comport);
                if (result)
                {
                    this.comport.DiscardInBuffer();
                    this.comport.DiscardOutBuffer();
                    return true;
                }
                Thread.Sleep(500);
                this.comport.Close();
                this.comport = new SerialPort();
            }
            return false;
        }
        public void Close()
        {
            if (this.comport == null)
            {
                return;
            }
            this.comport.Close();
        }
        public void Dispose()
        {
            this.comport.Dispose();
            this.comport = null;
        }
        public bool Send(byte[] bytesToSend, int sendLength)
        {
            
            try
            {
                this.comport.Write(bytesToSend, 0, sendLength);
            }
            catch (System.Exception ex)
            {
                return false;
            }
            //Thread.Sleep(10);
            return true;
        }
        public bool Read(ref byte[] bytesToRead)
        {
            if (this.comport.BytesToRead > 0)
            {
                try
                {
                    Thread.Sleep(5);
                    this.comport.Read(bytesToRead, 0, bytesToRead.Length);
                    return true;
                }
                catch (System.Exception ex)
                {
                    return false;
                }
            }
            return false;
        }
        public bool SendRead(byte[] bytesToSend, int sendLength, ref byte[] bytesToRead, int retryTimes, int waitTime)
        {
            bool result = false;
            for (int i = 0; i < retryTimes; i++)
            {
                if (!this.Send(bytesToSend, sendLength))
                {
                    return false;
                }

                Thread.Sleep(waitTime);
                try
                {
                    if (this.comport.BytesToRead < 1)
                    {
                        continue;
                    }
                    else if (this.comport.BytesToRead > 2048)
                    {
                        continue;
                    }
                    if (this.Read(ref bytesToRead))
                    {
                        result = true;
                        break;
                    }
                }
                catch (System.Exception ex)
                {
                    return true;
                }
                
            }
            return result;
        }
        public bool FastWrite(byte[] bytesToWrite)
        {
            try
            {
                if (!this.comport.IsOpen)
                {
                    return false;
                }
                this.comport.Write(bytesToWrite, 0, bytesToWrite.Length);
                //Thread.Sleep(1);
                return true;
            }
            catch (System.Exception ex)
            {
                return false;
            }
        }
        public byte[] SendReceiveWithHead(byte[] BytesToWrite_, int WaitMillSeconds_)
        {
            if (!this.comport.IsOpen)
            {
                this.comport.Close();
                return null;
            }
            CRC _Crc = new CRC();
            byte[] _CrcedBytes = _Crc.ConstructFrameWithHead(BytesToWrite_);
            byte[] _BytesResponse = new byte[_CrcedBytes.Length];
            this.comport.Write(_CrcedBytes, 0, _CrcedBytes.Length);
            if (WaitMillSeconds_ > 0)
            {
                Thread.Sleep(WaitMillSeconds_);
            }

            int _WaitCount = 0;
            while ((this.comport.IsOpen)
                && (this.comport.BytesToRead <= 0)
                && (_WaitCount++ < 5))
            {
                Thread.Sleep(1);
            }
            if (!this.comport.IsOpen)
            {
                this.comport.Close();
                return null;
            }
            else if (_WaitCount >= 5)
            {
                return null;
            }

            byte[] _BytesRead = new byte[this.comport.BytesToRead];
            this.comport.Read(_BytesRead, 0, _BytesRead.Length);
            if (!_Crc.CheckFrameWithHead(_BytesRead))
            {
                return null;
            }
            byte[] _BytesResolved = _Crc.ExtractFrameWithHead(_BytesRead);
            return _BytesResolved;
        }
        public byte[] StreamSendReceiveWithHead(byte[] BytesToWrite_)
        {
            if (!this.comport.IsOpen)
            {
                this.comport.Close();
                return null;
            }
            CRC _Crc = new CRC();
            byte[] _CrcedBytes = _Crc.ConstructFrameWithHead(BytesToWrite_);
            byte[] _BytesResponse = new byte[_CrcedBytes.Length];
            this.comport.Write(_CrcedBytes, 0, _CrcedBytes.Length);

            while (this.comport.BytesToRead <= 0) { }

            byte[] _BytesRead = new byte[this.comport.BytesToRead];
            this.comport.Read(_BytesRead, 0, _BytesRead.Length);
            if (!_Crc.CheckFrameWithHead(_BytesRead))
            {
                return null;
            }
            byte[] _BytesResolved = _Crc.ExtractFrameWithHead(_BytesRead);
            return _BytesResolved;
        }
        public bool StreamWrite(byte[] BytesOffsetAddress_, byte[] BytesToWrite_)
        {
            CRC _Crc = new CRC();
            byte[] _BytesCmd = new byte[2 + BytesOffsetAddress_.Length + BytesToWrite_.Length];
            int _Count = 0;
            _BytesCmd[_Count++] = 0x7E;
            _BytesCmd[_Count++] = 0x07;
            for (int i = 0; i < BytesOffsetAddress_.Length; i++)
            {
                _BytesCmd[_Count++] = BytesOffsetAddress_[i];
            }
            for (int i = 0; i < BytesToWrite_.Length; i++)
            {
                _BytesCmd[_Count++] = BytesToWrite_[i];
            }

            byte[] _BytesRead = StreamSendReceiveWithHead(_BytesCmd);
            if (null == _BytesRead)
            {
                return false;
            }
            else if ((_BytesRead.Length > BytesOffsetAddress_.Length) && (_BytesRead[0] == 0x08))
            {
                for (int i = 1; i <= BytesOffsetAddress_.Length; i++)
                {
                    if (_BytesRead[i] != BytesOffsetAddress_[i - 1])
                    {
                        return false;
                    }
                }

                return true;
            }

            return false;
        }
        public bool IsOpen()
        {
            if (this.comport == null)
            {
                return false;
            }
            return this.comport.IsOpen;
        }
        public void DiscardInBuffer()
        {
            if (this.comport == null)
            {
                return;
            }
            if (this.comport.IsOpen)
            {
                try
                {
                    this.comport.DiscardInBuffer();
                }
                catch (System.Exception ex)
                {
                    ;
                }
            }
        }
        public void DiscardOutBuffer()
        {
            if (this.comport == null)
            {
                return;
            }
            if (this.comport.IsOpen)
            {
                try
                {
                    this.comport.DiscardOutBuffer();
                }
                catch (System.Exception ex)
                {
                    ;
                }
            }
        }
        #endregion
    }
}
