using System;
using System.Collections.Generic;

namespace WordRushGame
{
    // 게임에서 사용할 단어들을 관리하고 랜덤으로 제공
    public class WordPool
    {
        private List<WordPair> _allWords;
        private Random _rng;

        public WordPool(List<WordPair> words)
        {
            _allWords = words;
            _rng = new Random();
        }

        // 인덱스는 항상 0 <= idx < Count 범위 내에서만 반환됨 (상한 보장)
        public WordPair GetRandom()
        {
            if (_allWords.Count == 0)
            {
                return null;
            }

            int idx = _rng.Next(0, _allWords.Count);
            return _allWords[idx];
        }

        public int Count
        {
            get { return _allWords.Count; }
        }
    }
}