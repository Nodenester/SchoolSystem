using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Sharpnlp.Data;


namespace Sharpnlp.Pre_Proccesing
{
    class RemoveStopWords
    {
        StopWords SW = new StopWords();
        TextOpretations TX = new TextOpretations();

        public string RemoveStopWord(string text)
        {
            List<string> retu = null;
            List<string> Words = TX.Tokenizer(text);
            foreach (string x in Words)
            {
                if (SW.stopword.Contains(x) == false)
                {
                    retu.Add(x);
                    retu.Add(" ");
                }
            }
            return retu.ToString();
        }
    }
}
