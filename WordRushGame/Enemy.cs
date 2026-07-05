using System;

namespace WordRushGame
{
    // 화면 위에서 아래로 내려오는 적 캐릭터
    public class Enemy
    {
        // 외부 입력(플레이어 타이핑) 길이 상한 - 유의사항 4번 대응
        private const int MAX_TYPED_LENGTH = 64;

        public WordPair Word { get; private set; }
        public float PositionY { get; private set; }
        public float Speed { get; private set; }
        public bool IsHintRevealed { get; private set; }
        public bool IsDead { get; private set; }

        public Enemy(WordPair word, float speed)
        {
            Word = word;
            Speed = speed;
            PositionY = 0f;
            IsHintRevealed = false;
            IsDead = false;
        }

        // 매 틱마다 호출되어 아래로 이동
        public void Move(float deltaTimeSeconds)
        {
            PositionY += Speed * deltaTimeSeconds;
        }

        public bool HasReachedBottom(float bottomY)
        {
            return PositionY >= bottomY;
        }

        // 현재 화면에 표시되어야 할 단어 (1차 또는 2차)
        public string GetDisplayWord()
        {
            return IsHintRevealed ? Word.Answer : Word.Hint;
        }

        // 플레이어 입력 처리
        // 반환값: 0 = 변화 없음, 1 = 1차 단어 적중(2차 노출), 2 = 2차 단어 적중(처치)
        public int OnInput(string typed)
        {
            if (typed == null)
            {
                return 0;
            }

            // 외부 입력 길이 상한 검사 - 유의사항 4번 대응
            if (typed.Length > MAX_TYPED_LENGTH)
            {
                return 0;
            }

            if (IsDead)
            {
                return 0;
            }

            // 2차 단어(정답)는 항상 우선 체크 - 숙련자가 1차를 스킵할 수 있도록
            if (typed == Word.Answer)
            {
                IsDead = true;
                return 2;
            }

            // 아직 1차 단어가 공개되지 않았고, 1차 단어와 일치하면 2차 단어 노출
            if (!IsHintRevealed && typed == Word.Hint)
            {
                IsHintRevealed = true;
                return 1;
            }

            return 0;
        }
    }
}