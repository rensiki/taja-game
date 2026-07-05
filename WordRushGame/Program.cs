using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;

namespace WordRushGame
{
    
    public class Program
    {
        // 한 틱당 시간 (밀리초). 무한루프 방지를 위해 종료 조건과 함께 사용 - 유의사항 1번 대응
        private const int TICK_MS = 100;

        // 안전을 위한 전체 틱 상한 (약 1시간 분량). 유의사항 1번 대응
        private const int MAX_TICKS = 36000;

        private static bool isEnterClicked = false;



        public static void Main(string[] args)
        {
            List<WordPair> words = BuildWordList();
            WordPool pool = new WordPool(words);
            GameManager game = new GameManager(pool);

            StringBuilder inputBuffer = new StringBuilder();

            Console.OutputEncoding = Encoding.UTF8;
            Console.CursorVisible = false;

            int tickCount = 0;

            while (!game.IsGameOver && tickCount < MAX_TICKS)
            {
                // 1. 비동기 키 입력 처리 (Enter 누를 때까지 버퍼에 누적)
                while (Console.KeyAvailable)
                {
                    ConsoleKeyInfo key = Console.ReadKey(true);

                    if (key.Key == ConsoleKey.Enter)
                    {
                        string typed = inputBuffer.ToString();
                        game.OnPlayerInput(typed);
                        inputBuffer.Clear();
                        isEnterClicked = true;
                    }
                    else if (key.Key == ConsoleKey.Backspace)
                    {
                        if (inputBuffer.Length > 0)
                        {
                            inputBuffer.Length -= 1;
                        }
                    }
                    else if (key.Key == ConsoleKey.Escape)
                    {
                        // 즉시 종료 옵션
                        inputBuffer.Clear();
                        Render(game, inputBuffer.ToString());
                        Console.WriteLine();
                        Console.WriteLine("게임을 종료합니다.");
                        Console.CursorVisible = true;
                        return;
                    }
                    else if (!char.IsControl(key.KeyChar))
                    {
                        // 입력 버퍼 길이 상한 - 유의사항 4번 대응
                        if (inputBuffer.Length < 64)
                        {
                            inputBuffer.Append(key.KeyChar);
                        }
                    }
                }

                // 2. 게임 상태 업데이트
                game.Tick(TICK_MS / 1000f);

                // 3. 화면 렌더링
                Render(game, inputBuffer.ToString());

                // 4. 틱 간격 대기 (별도 스레드 생성 없이 메인 스레드만 지연)
                Thread.Sleep(TICK_MS);
                tickCount++;
            }

            Render(game, inputBuffer.ToString());
            Console.WriteLine();
            Console.WriteLine("=== Game Over ===");
            Console.WriteLine("최종 점수: " + game.GetScore());
            Console.CursorVisible = true;
        }

        private static void Render(GameManager game, string currentInput)
        {
            const int FIELD_WIDTH = 50;
            int fieldHeight = (int)game.GetBottomY() + 1;

            // 화면 버퍼 준비 (각 행을 문자열로)
            string[] rows = new string[fieldHeight];
            for (int i = 0; i < fieldHeight; i++)
            {
                rows[i] = new string(' ', FIELD_WIDTH);
            }

            // 적 배치
            foreach (Enemy e in game.GetEnemies())
            {
                int row = (int)e.PositionY;
                if (row < 0 || row >= fieldHeight)
                {
                    continue;
                }

                string display = e.GetDisplayWord();
                if (display.Length > FIELD_WIDTH)
                {
                    display = display.Substring(0, FIELD_WIDTH);
                }

                StringBuilder rowBuilder = new StringBuilder(rows[row]);
                for (int c = 0; c < display.Length; c++)
                {
                    rowBuilder[c] = display[c];
                }
                rows[row] = rowBuilder.ToString();
            }

            // 출력
            Console.Clear();
            Console.WriteLine("=== Word Rush ===");
            Console.WriteLine("HP: " + game.GetHP() + "   Score: " + game.GetScore() + "   Gold: " + game.GetGold());
            Console.WriteLine(new string('-', FIELD_WIDTH));

            for (int i = 0; i < fieldHeight; i++)
            {
                Console.WriteLine(rows[i]);
            }
            if (isEnterClicked)
            {
                Console.WriteLine(" ㅣ ");
                isEnterClicked = false;
            }
            else
            {
                Console.WriteLine("   ");
            }
            Console.WriteLine("^ㅗ^" + new string(' ', FIELD_WIDTH - 30) + "[slow buff(Cost: " + game.GetSlowBuffCost() + ") , gold buff(Cost: " + game.GetGoldBuffCost() + ")]");
            
            Console.WriteLine(new string('-', FIELD_WIDTH));
            Console.WriteLine("입력: " + currentInput);
            Console.WriteLine("(Enter: 확정 / Backspace: 삭제 / Esc: 종료)");
        }

        // 게임에서 사용할 단어 목록 (1차 단어 = 힌트, 2차 단어 = 정답)
        private static List<WordPair> BuildWordList()
        {
            List<WordPair> list = new List<WordPair>();

            list.Add(new WordPair("animal", "cat"));
            list.Add(new WordPair("fruit", "apple"));
            list.Add(new WordPair("color", "blue"));
            list.Add(new WordPair("country", "korea"));
            list.Add(new WordPair("programming language", "csharp"));
            list.Add(new WordPair("season", "summer"));
            list.Add(new WordPair("beverage", "coffee"));
            list.Add(new WordPair("sport", "soccer"));
            list.Add(new WordPair("통신반번호", "2538"));
            list.Add(new WordPair("편집하다", "compile"));

            return list;
        }
    }
}