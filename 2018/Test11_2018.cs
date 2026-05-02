using System;
using System.Collections.Concurrent;
using System.Collections.Generic;

public class Test11_2018 : BaseTest
{
    public override void Initialise()
    {
        Year = 2018;
        TestID = 11;
    }

    public override void Execute()
    {
        int serialNumber = IsTestInput ? 42 : 5177;

        FindBest(serialNumber);
    }

    public void FindBest(int serialNumber)
    {
        int maxPower = int.MinValue;
        IntVector2 bestPosition = IntVector2.Zero;


        int gridSize = 300;

        int squareSize = 3;
        int bestSquareSize = squareSize;

        if (IsPart1)
        {
            squareSize = 3;
            for (int y = 0; y < gridSize - squareSize; y++)
            {
                for (int x = 0; x < gridSize - squareSize; x++)
                {
                    IntVector2 gridPos = new IntVector2(x + 1, y + 1);

                    int squarePower = CalculatePowerForSquare(gridPos, gridSize,squareSize, serialNumber,null);

                    if (squarePower > maxPower)
                    {
                        maxPower = squarePower;
                        bestPosition = gridPos;
                    }
                }
            }
        }
        else
        {
            object sync = new object();

            var options = new ParallelOptions
            {
                MaxDegreeOfParallelism = 8 // Specify how many parallel tasks you want
            };

            int[] precalcGrid = BuildGrid(gridSize, serialNumber);
            
            Parallel.For(1, gridSize, (squareSize, state) =>
            {
                for (int y = 0; y < gridSize - squareSize; y++)
                {
                    for (int x = 0; x < gridSize - squareSize; x++)
                    {
                        IntVector2 gridPos = new IntVector2(x + 1, y + 1);

                        int squarePower = CalculatePowerForSquare(gridPos, gridSize,squareSize, serialNumber,precalcGrid);

                        lock (sync)
                        {
                            if (squarePower > maxPower)
                            {
                                maxPower = squarePower;
                                bestPosition = gridPos;
                                bestSquareSize = squareSize;
                            }
                        }
                    }
                }
            });
        }

        DebugOutput(
            $"The best position for {serialNumber}  SS {bestSquareSize} is {bestPosition} with a power of {maxPower}.");
    }

    public int[] BuildGrid(int gridSize, int serialNumber)
    {
        int[] grid = new int[gridSize * gridSize];
        for (int y = 0; y < gridSize; y++)
        {
            for (int x = 0; x < gridSize; x++)
            {
                IntVector2 gridPos = new IntVector2(x + 1, y + 1);

                int squarePower = CalculatePower(gridPos, serialNumber);
                grid[y * gridSize + x] = squarePower;
            }
        }

        return grid;
    }

    int CalculatePowerForSquare(IntVector2 gridPos, int gridSize,int squareSize, int serialNumber,int [] precalcGrid)
    {
        int squarePower = 0;

        for (int y2 = 0; y2 < squareSize; y2++)
        {
            for (int x2 = 0; x2 < squareSize; x2++)
            {
                IntVector2 squarePos = gridPos + new IntVector2(x2, y2);
                int power = 0;
                if (precalcGrid == null)
                {
                    power = CalculatePowerCache(squarePos, serialNumber);
                }
                else
                {
                    int index = (squarePos.Y-1) * gridSize + (squarePos.X-1);
                    if (index >= precalcGrid.Length)
                    {
                        int ibreak = 0;
                    }
                    power = precalcGrid[index];
                }

                squarePower += power;
            }
        }

        return squarePower;
    }

    public int CalculatePower(IntVector2 pos, int serialNumber)
    {
        int rackId = pos.X + 10;
        int powerLevel = rackId * pos.Y;
        powerLevel += serialNumber;
        powerLevel *= rackId;
        int hundreds = (powerLevel % 1000) / 100;

        int result = hundreds - 5;

        return result;
    }


    public ConcurrentDictionary<IntVector3, int> powerCache = new ConcurrentDictionary<IntVector3, int>();

    public int CalculatePowerCache(IntVector2 pos, int serialNumber)
    {
        IntVector3 key = new IntVector3(pos.X, pos.Y, serialNumber);
        if (!powerCache.TryGetValue(key, out int result))
        {
            int rackId = pos.X + 10;
            int powerLevel = rackId * pos.Y;
            powerLevel += serialNumber;
            powerLevel *= rackId;
            int hundreds = (powerLevel % 1000) / 100;
            result = hundreds - 5;
            powerCache[key] = result;
        }

        return result;
    }
}