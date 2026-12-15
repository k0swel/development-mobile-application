using System;
using System.Collections.Generic;
using System.Text;

namespace WebInterface.Common
{
    public interface IPluralize
    {
        public string ToPlurarize(int count, string one, string few, string many);
    }

    public class Plurarize {
        private Plurarize() {
        }
        public static string ToPlurarize(int count, string one, string few, string many)
        {
            int mod100 = count % 100;
            int mod10 = count % 10;

            if (mod100 >= 11 && mod100 <= 14) return many;
            if (mod10 == 1) return one;
            if (mod10 >= 2 && mod10 <= 4) return few;
            return many;
        }
    }
}
