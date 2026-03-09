using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Sharpnlp.Data;

namespace Sharpnlp.Pre_Proccesing
{
    class TextOpretations
    {
        StopWords SW = new StopWords();
        public List<string> Tokenizer(string text)
        {
            char[] separators = new char[] { ' ' };
            return text.Split(separators, StringSplitOptions.RemoveEmptyEntries).ToList();
        }

        public List<string> Sentences(string text)
        {
            char[] separators = new char[] { '.' };
            return text.Split(separators, StringSplitOptions.RemoveEmptyEntries).ToList();
        }
        public bool IsStopWord(string word)
        {
            return SW.stopword.Contains(word);
        }
    }
}
