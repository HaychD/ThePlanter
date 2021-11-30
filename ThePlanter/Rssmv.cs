using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ThePlanter
{
    public static class Rssmv
    {

        private static string Salt = "P07aJK8soogA815CxjkTcA==";

        public static string o_2(List<string> param1)
        {
            string _loc2_ = arrayToString(param1);
            return getHashString(_loc2_);
        }

        private static string arrayToString(List<string> param1)
        {
            string _loc2_ = "";
            int _loc3_ = 0;

            while(_loc3_ < param1.ToList().Count)
            {
                _loc2_ = _loc2_ + param1.ToList()[_loc3_];
                _loc3_++;
            }

            return _loc2_;
        }

        private static string getHashString(string param1)
        {
            if (param1 == "" || param1 == null)
                return param1;

            Ne6 _loc2_ = new Ne6();
            return _loc2_.Calculate(Salt + param1);
        }

    }
}
