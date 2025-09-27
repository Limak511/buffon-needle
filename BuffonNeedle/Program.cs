namespace BuffonNeedle
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*int needleDrops = 0;
            string? userInputNeedleDrops = string.Empty;
            do
            {
                Console.Clear();
                Console.Write("Give number of needle drops: ");
                userInputNeedleDrops = Console.ReadLine();

            } while (!int.TryParse(userInputNeedleDrops, out needleDrops));

            int needleCrossesLineCount = 0;
            int needleNotCrossesLineCount = 0;
            Random rand = new Random();
            for (int i = 1; i <= needleDrops; i++)
            {
                if (rand.Next() % 2 == 0)
                {
                    needleCrossesLineCount++;
                }
                else
                {
                    needleNotCrossesLineCount++;
                }
            }

            Console.Clear();
            Console.WriteLine($"Total drops: {needleDrops}");
            Console.WriteLine($"Needle crossed line: {needleCrossesLineCount} times");
            Console.WriteLine($"Needle not crossed line: {needleNotCrossesLineCount} times");

            Console.WriteLine($"\n2 * Total drops / Needle crossed line = {2 * (float)needleDrops / needleNotCrossesLineCount}");*/


            int needleDrops = 0;
            string? userInputNeedleDrops = string.Empty;
            do
            {
                Console.Clear();
                Console.Write("Give number of needle drops: ");
                userInputNeedleDrops = Console.ReadLine();

            } while (!int.TryParse(userInputNeedleDrops, out needleDrops));

            Console.Clear();
            Console.WriteLine($"Total drops: {needleDrops}");

            int needleCrossesLineCount = 0;
            int needleNotCrossesLineCount = 0;
            Random rand = new Random();
            for (int j = 0; j < 100; j++)
            {
                for (int i = 1; i <= needleDrops; i++)
                {
                    if (rand.Next() % 2 == 0)
                    {
                        needleCrossesLineCount++;
                    }
                    else
                    {
                        needleNotCrossesLineCount++;
                    }
                }
                Console.WriteLine($"Needle crossed line: {needleCrossesLineCount} times | " +
                                  $"Needle not crossed line: {needleNotCrossesLineCount} times | " +
                                  $"{2 * (double)needleDrops / (double)needleNotCrossesLineCount}");

                needleCrossesLineCount = 0;
                needleNotCrossesLineCount = 0;
            }
        }
    }
}
