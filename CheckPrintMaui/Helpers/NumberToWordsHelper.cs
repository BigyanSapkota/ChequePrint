using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CheckPrintMaui.Helpers
{
    public static class NumberToWordsHelper
    {

        private static readonly string[] Units =
    {
        "Zero","One","Two","Three","Four","Five","Six","Seven","Eight","Nine",
        "Ten","Eleven","Twelve","Thirteen","Fourteen","Fifteen","Sixteen",
        "Seventeen","Eighteen","Nineteen"
    };

        private static readonly string[] Tens =
        {
        "Zero","Ten","Twenty","Thirty","Forty","Fifty","Sixty","Seventy","Eighty","Ninety"
    };

        public static string Convert(decimal number)
        {
            if (number == 0)
                return "Zero Only";

            long integerPart = (long)number;
            int decimalPart = (int)((number - integerPart) * 100);

            var words = new StringBuilder();
            words.Append(NumberToWords(integerPart) );

            if (decimalPart > 0)
                words.Append(" and " + NumberToWords(decimalPart) );

            words.Append(" Only");

            return words.ToString();
        }

        private static string NumberToWords(long number)
        {
            if (number < 20)
                return Units[number];

            if (number < 100)
                return Tens[number / 10] + ((number % 10 > 0) ? " " + Units[number % 10] : "");

            if (number < 1000)
                return Units[number / 100] + " Hundred" +
                       ((number % 100 > 0) ? " " + NumberToWords(number % 100) : "");

            if (number < 100000)
                return NumberToWords(number / 1000) + " Thousand" +
                       ((number % 1000 > 0) ? " " + NumberToWords(number % 1000) : "");

            if (number < 10000000)
                return NumberToWords(number / 100000) + " Lakh" +
                       ((number % 100000 > 0) ? " " + NumberToWords(number % 100000) : "");

            return NumberToWords(number / 10000000) + " Crore" +
                   ((number % 10000000 > 0) ? " " + NumberToWords(number % 10000000) : "");
        }



    }
}

