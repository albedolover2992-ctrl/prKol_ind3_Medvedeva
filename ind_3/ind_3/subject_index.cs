using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ind_3
{
    internal class subject_index
    {
        // Поля
        public static int words; // Кол-во повторов слова
        public static List <int> count_words = new List<int>(); // Кол-во слов на строку
        public static List <string> lines = new List<string>(); // Линии текста из документа
        public static List<string> positions = new List<string>(); // Позиции выделенных слов

        // Поиск всех слов
        public static void FindWord (string word)
        {
            for (int i = 0; i < lines.Count; i++)
            {
                List<string> wordsInLine = new List<string>();
                wordsInLine.AddRange(lines[i].Split(' '));
                int x = 0; ;
                string pos = "";
                for (int j = 0; j < wordsInLine.Count; j++)
                {
                    if (wordsInLine[j].ToLower() == word.ToLower())
                    {
                        words++;
                        x++;
                        pos += j + "~";
                    }
                }
                count_words.Add(x);
            }
        }

        // Чтение файла
        public static void ReadText ()
        {
            if (File.Exists("text.txt"))
            {
                using (StreamReader read = File.OpenText("text.txt"))
                {
                    while(!read.EndOfStream)
                    {
                        lines.Add(read.ReadLine());
                    }
                }
            }
        }


    }
}
