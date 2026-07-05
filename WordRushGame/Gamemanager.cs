using System;
using System.Collections.Generic;

namespace WordRushGame
{
    // 게임 전체 상태(적, 점수, 체력)를 관리하는 핵심 클래스
    public class GameManager
    {
        // 화면에 동시에 존재할 수 있는 적의 최대 수 - 유의사항 4번 대응
        private const int MAX_ENEMIES = 50;

        private const float SPAWN_INTERVAL_SECONDS = 3.0f;
        private const float BOTTOM_Y = 15f;
        private const float BASE_SPEED = 1.0f;
        private const int START_HP = 5;

        private List<Enemy> _enemies;
        private WordPool _wordPool;
        private float _spawnTimer;
        private int _playerHP;
        private int _score;
        private int _gold;

        // 상점 버프들
        private int _slowBuffCost = 5;
        private int _slowBuff = 0;

        private int _goldBuffCost = 5;
        private int _goldBuff = 0;

        public bool IsGameOver { get; private set; }

        public GameManager(WordPool pool)
        {
            _enemies = new List<Enemy>();
            _wordPool = pool;
            _spawnTimer = 0f;
            _playerHP = START_HP;
            _score = 0;
            _gold = 0;
            IsGameOver = false;
        }

        // 매 틱마다 호출. deltaTime은 초 단위
        public void Tick(float deltaTimeSeconds)
        {
            if (IsGameOver)
            {
                return;
            }

            UpdateSpawn(deltaTimeSeconds);
            UpdateEnemies(deltaTimeSeconds);
        }

        private void UpdateSpawn(float deltaTimeSeconds)
        {
            _spawnTimer += deltaTimeSeconds;

            if (_spawnTimer >= SPAWN_INTERVAL_SECONDS && _enemies.Count < MAX_ENEMIES)
            {
                SpawnEnemy();
                _spawnTimer = 0f;
            }
        }

        private void SpawnEnemy()
        {
            WordPair word = _wordPool.GetRandom();
            if (word == null)
            {
                return;
            }

            // 점수가 오를수록 속도 증가 (난이도 상승)
            float speed = Math.Max(BASE_SPEED, BASE_SPEED + ((_score - _slowBuff) * 0.001f));
            _enemies.Add(new Enemy(word, speed));
        }

        private void UpdateEnemies(float deltaTimeSeconds)
        {
            // 역순 순회: 리스트 중간 요소를 안전하게 제거하기 위함
            // 리스트 크기는 MAX_ENEMIES로 상한이 보장되어 있음 (유의사항 4번)
            for (int i = _enemies.Count - 1; i >= 0; i--)
            {
                Enemy e = _enemies[i];
                e.Move(deltaTimeSeconds);

                if (e.HasReachedBottom(BOTTOM_Y))
                {
                    TakeDamage(1);
                    _enemies.RemoveAt(i);
                    continue;
                }

                if (e.IsDead)
                {
                    _enemies.RemoveAt(i);
                }
            }
        }

        // 플레이어가 입력을 확정(Enter)했을 때 호출
        public void OnPlayerInput(string typed)
        {
            if (IsGameOver || string.IsNullOrEmpty(typed))
            {
                return;
            }

            if(typed == "slow buff")
            {
                if(_gold >= _slowBuffCost)
                {
                    _gold -= _slowBuffCost;
                    _slowBuffCost *= 2;
                    _slowBuff += 100;
                }
                return;
            }
            else if(typed == "gold buff")
            {
                if(_gold >= _goldBuffCost)
                {
                    _gold -= _goldBuffCost;
                    _goldBuffCost *= 2;
                    _goldBuff += 5;
                }
                return;
            }

            // 가장 먼저(가장 아래에 위치한, 즉 위험한) 적부터 검사
            Enemy target = FindClosestMatchingEnemy(typed);
            if (target == null)
            {
                return;
            }

            bool wasHintRevealedBefore = target.IsHintRevealed;
            int result = target.OnInput(typed);

            if (result == 2)
            {
                // 1차 단어를 거치지 않고 바로 2차 단어를 맞췄다면 추가 점수
                bool skippedHint = !wasHintRevealedBefore;
                _score += skippedHint ? 20 : 10;
                _gold += 1 + _goldBuff;
            }
            else if (result == 1)
            {
                _score += 5; // 1차 단어 적중 보너스
                _gold += 1 + _goldBuff;
            }
        }

        // 입력과 일치할 가능성이 있는 적 중, 화면 아래쪽(가장 위험한)에 있는 적을 우선 선택
        private Enemy FindClosestMatchingEnemy(string typed)
        {
            Enemy best = null;

            // 리스트 크기는 MAX_ENEMIES로 상한 보장됨
            for (int i = 0; i < _enemies.Count; i++)
            {
                Enemy e = _enemies[i];
                if (e.IsDead)
                {
                    continue;
                }

                bool matchesAnswer = (typed == e.Word.Answer);
                bool matchesHint = (!e.IsHintRevealed && typed == e.Word.Hint);

                if (matchesAnswer || matchesHint)
                {
                    if (best == null || e.PositionY > best.PositionY)
                    {
                        best = e;
                    }
                }
            }

            return best;
        }

        private void TakeDamage(int amount)
        {
            _playerHP -= amount;
            if (_playerHP <= 0)
            {
                _playerHP = 0;
                IsGameOver = true;
            }
        }

        public int GetScore()
        {
            return _score;
        }

        public int GetGold()
        {
            return _gold;
        }

        public int GetSlowBuffCost()
        {
            return _slowBuffCost;
        }

        public int GetGoldBuffCost()
        {
            return _goldBuffCost;
        }

        public int GetHP()
        {
            return _playerHP;
        }

        public void AddSlowBuff(int level)
        {
            _slowBuff += level;
        }

        public void AddGoldBuff(int level)
        {
            _goldBuff += level;
        }

        public List<Enemy> GetEnemies()
        {
            return _enemies;
        }

        public float GetBottomY()
        {
            return BOTTOM_Y;
        }
    }
}