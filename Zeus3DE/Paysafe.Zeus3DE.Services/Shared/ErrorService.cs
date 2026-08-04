using Paysafe.Zeus3DE.Model;
using Paysafe.Zeus3DE.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Paysafe.Zeus3DE.Services
{
    public static class ErrorService
    {
        public static Error GetError(string message)
        {
            return new Error()
            {
                Message = message
            };
        }
        public static Error GetError(string message, Exception ex)
        {
            Error _Error = new Error();
            _Error.ErrorMessage = ex.ToString();
            _Error.Message = message;

            switch (ex.GetType().ToString())
            {
                case "System.IO.IOException":
                    _Error.ErrorCode = Constants.ErrorCode.IOException; break;
                case "System.IndexOutOfRangeException":
                    _Error.ErrorCode = Constants.ErrorCode.IndexOutOfRangeException; break;
                case "System.ArrayTypeMismatchException":
                    _Error.ErrorCode = Constants.ErrorCode.ArrayTypeMismatchException; break;
                case "System.NullReferenceException":
                    _Error.ErrorCode = Constants.ErrorCode.NullReferenceException; break;
                case "System.DivideByZeroException":
                    _Error.ErrorCode = Constants.ErrorCode.DivideByZeroException; break;
                case "System.InvalidCastException":
                    _Error.ErrorCode = Constants.ErrorCode.InvalidCastException; break;
                case "System.OutOfMemoryException":
                    _Error.ErrorCode = Constants.ErrorCode.InvalidCastException; break;
                case "System.StackOverflowException":
                    _Error.ErrorCode = Constants.ErrorCode.StackOverflowException; break;
                default:
                    _Error.ErrorCode = Constants.ErrorCode.Unknown; break;
            }
            return _Error;
        }
    }
}
