//using System;

//namespace Paysafe.Zeus3DE.Data
//{
//    public class DocumentException : Zeus3DEException
//    {
//        private int _ErrorCode = 0;

//        public DocumentException(string errMessage)
//            : base(errMessage)
//        {

//        }

//        public DocumentException(string errMessage, int errorCode)
//            : base(errMessage)
//        {
//            this._ErrorCode = errorCode;
//        }


//        public DocumentException(string errMessage, Exception innerEx)
//            : base(errMessage, innerEx)
//        {

//        }

//        public DocumentException(string errMessage, Exception innerEx, int errorCode)
//            : base(errMessage, innerEx)
//        {
//            this._ErrorCode = errorCode;
//        }

//        public int ErrorCode
//        {
//            get
//            {
//                return this._ErrorCode;
//            }
//        }
//    }
//}
