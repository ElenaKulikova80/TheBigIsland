class Program
{
    static void Main()
    {
        // Чтение размера матрицы
        if (!int.TryParse(Console.ReadLine(), out int n) || n <= 0) return;

        int[,] matrix = new int[n, n];

        // Чтение матрицы
        for (int i = 0; i < n; i++)
        {
            string line = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(line)) continue;

            string[] parts = line.Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
            for (int j = 0; j < n && j < parts.Length; j++)
            {
                matrix[i, j] = int.Parse(parts[j]);
            }
        }

        int islandsCount = 0;

        // Проход по всей матрице
        for (int i = 0; i < n; i++)
        {
            for (int j = 0; j < n; j++)
            {
                // Нашли новую единицу, которая ещё не принадлежит какому-либо острову
                if (matrix[i, j] == 1)
                {
                    islandsCount++;
                    ClearIsland(matrix, i, j, n); // "Закрашиваем" весь остров
                }
            }
        }

        Console.WriteLine(islandsCount);
    }

    // Помечает все клетки, принадлежащие одному острову, как посещённые
    static void ClearIsland(int[,] matrix, int startR, int startC, int n)
    {
        var queue = new Queue<(int r, int c)>();
        queue.Enqueue((startR, startC));
        matrix[startR, startC] = 0; 

        int[] dr = { -1, 1, 0, 0 };
        int[] dc = { 0, 0, -1, 1 };

        while (queue.Count > 0)
        {
            var (r, c) = queue.Dequeue();

            for (int i = 0; i < 4; i++)
            {
                int nr = r + dr[i];
                int nc = c + dc[i];

                if (nr >= 0 && nr < n && nc >= 0 && nc < n && matrix[nr, nc] == 1)
                {
                    matrix[nr, nc] = 0; 
                    queue.Enqueue((nr, nc));
                }
            }
        }
    }
}