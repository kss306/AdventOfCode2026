namespace AdventOfCode2026.day_3;

public class DayThree : IRunner
{
    public void Run()
    {
        int rowLength = input.Grid.IndexOf("\n");
        string standardizedGrid = input.Grid.Replace("\n", "");

        int currentRow = 1;
        int rowboundCounter = 0;
        int quadratCount = 0;

        for (int i = 0; i < standardizedGrid.Length; i++)
        {
            if(rowboundCounter == rowLength)
            {
                currentRow++;
                rowboundCounter = 0;
            }
            
            char currentCheckedChar = standardizedGrid[i];

            if (currentCheckedChar == '#')
            {
                int rowLimit = currentRow * rowLength;
                
                for(int j = i+1; j < rowLimit; j++)
                {
                    if(standardizedGrid[j] == '#')
                    {
                        int d = j - i;
                        int bottomLeft  = i + d * rowLength;
                        int bottomRight = j + d * rowLength;

                        if (bottomLeft  < standardizedGrid.Length &&
                            bottomRight < standardizedGrid.Length &&
                            standardizedGrid[bottomLeft]  == '#'  &&
                            standardizedGrid[bottomRight] == '#')
                        {
                            quadratCount++;
                        }
                    }
                }
            }
            
            rowboundCounter++;
            
        }
        
        Console.WriteLine($"Found {quadratCount} quadrats");

        PartTwo();
    }

    private void PartTwo()
    {
        string[] rows = input.Grid.Split('\n');
        int numRows = rows.Length;

        var trees = new List<(int row, int col)>();
        var treeSet = new HashSet<(int row, int col)>();

        for (int r = 0; r < numRows; r++)
        {
            for (int c = 0; c < rows[r].Length; c++)
            {
                if (rows[r][c] == '#')
                {
                    trees.Add((r, c));
                    treeSet.Add((r, c));
                }
            }
        }

        long count = 0;

        foreach (var A in trees)
        {
            foreach (var B in trees)
            {
                if (A == B) continue;

                int dr = B.row - A.row;
                int dc = B.col - A.col;

                // 90° CW Drehung des Kantenvektors ergibt C und D
                var C = (row: B.row + dc, col: B.col - dr);
                var D = (row: A.row + dc, col: A.col - dr);

                if (treeSet.Contains(C) && treeSet.Contains(D))
                    count++;
            }
        }

        Console.WriteLine($"Found {count / 4} quadrats (inkl. rotiert)");
    }
}