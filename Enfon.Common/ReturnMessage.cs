using System;
using System.Collections.Generic;
using System.Text;

namespace Enfon.Common
{
    public struct ReturnMessage
    {
        public bool isSuccess;
        public String Messgaes;

        public ReturnMessage(bool Success, string msg)
        {
            isSuccess = Success;
            Messgaes = msg;
        }
    }
}
