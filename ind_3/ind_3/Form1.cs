using System.Security.Cryptography.Pkcs;

namespace ind_3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            subject_index.ReadText();
            string text = "";
            for (int i = 0; i < subject_index.lines.Count; i++)
            {
                text += subject_index.lines[i];
            }
            Text.Text = text;
        }

        private void Find_Click(object sender, EventArgs e)
        {
            if (WordFind.Text != "" && WordFind != null)
            {
                subject_index.FindWord(WordFind.Text);

                string res = $"Слово {WordFind.Text} повторено: {subject_index.words} раз(а)" +
                    $"\n";

                for (int i = 0; i < subject_index.count_words.Count; i++)
                {
                    if (subject_index.count_words[i] > 0)
                    {
                        res += $"раз(а) {subject_index.count_words[i]} на {i + 1} строке\n";
                    }
                }

                Res.Text = res;
            }
        }
    }
}
