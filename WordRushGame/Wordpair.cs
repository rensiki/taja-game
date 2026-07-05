using System;

namespace WordRushGame
{
    // 1차 단어(힌트)와 2차 단어(정답)를 담는 데이터 클래스
    public class WordPair
    {
        public string Hint { get; private set; }
        public string Answer { get; private set; }

        public WordPair(string hint, string answer)
        {
            Hint = hint;
            Answer = answer;
        }
    }
}