using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace system_optemos.Core.Service.MakeTextBoxNumber
{
    public static class GetNextNumberCode
    {
        public static string GetNextNumber(string Number,string ValueStart)
        {
            if (Number == string.Empty || Number == null)
            {
                return ValueStart;
            }
            int num = int.Parse(Number);
            num++;
            return num.ToString();
        }
    }
}
