using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sharpnlp.Pre_Proccesing
{
    class GenerateNumbers
    {
        TextOpretations TX = new TextOpretations();
        public string SetNumbers(string text)
        {
            List<string> Words = TX.Tokenizer(text);
            foreach (string x in Words)
            {

            } 
        }
    }
}
