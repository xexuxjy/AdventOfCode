using System;
using System.Collections.Generic;

public class Test18_2018 : BaseTest
{
    public int Width;
    public int Height;

    public char OPEN = '.';
    public char TREE = '|';
    public char LUMBERYARD = '#';
    
    
    public IntVector2 MinBounds;
    public IntVector2 MaxBounds;
    public override void Initialise()
    {
        Year = 2018;
        TestID = 18;
    }

    
    
    public override void Execute()
    {
        Width = m_dataFileContents[0].Length;
        Height = m_dataFileContents.Count;
        MinBounds = new IntVector2();
        MaxBounds = new IntVector2(Width,Height)-new  IntVector2(1,1);
        
        List<char> data = new List<char>();
        foreach (string line in m_dataFileContents)
        {
            foreach (char c in line)
            {
                data.Add(c);
            }
        }

        int numIterations = IsPart1?10:1000000000;
        int repeatsAfter = 0;
        int repeatPeriod = 0;
        
        List<List<char>> copyList = new List<List<char>>();
        List<int> repeatIntervals =  new List<int>();
        int repeatCount = 2;
        
        List<char> current = data;
        for (int i = 0; i < numIterations; i++)
        {
            current = Simulate(current);

            for(int j=0;j<copyList.Count;j++)
            {
                List<char> c = copyList[j];
                if (c.SequenceEqual(current))
                {
                    if (repeatCount > 0)
                    {
                        repeatsAfter = i;
                        DebugOutput($"Found a repeat after {i} / {j} iterations");
                        repeatCount--;
                        repeatIntervals.Add(j);
                        if (repeatIntervals.Count > 1)
                        {
                            repeatPeriod = i-j;
                        }
                        
                    }
                    else
                    {
                        goto End;
                    }
                }
            }
            copyList.Add(current);
        }
        
        End:
        if (IsPart2)
        {
            DebugOutput($"Part2 - repeat starts at {repeatsAfter} with a period of {repeatPeriod}");
            current = data;
            for (int i = 0; i < repeatsAfter; i++)
            {
                current = Simulate(current);
            }
            
            int skipNumber = numIterations-repeatsAfter;
            int extraIterations = skipNumber % repeatPeriod;
            
            for (int i = 0; i < extraIterations; i++)
            {
                current = Simulate(current);
            }
        
        }
        
        int woodCount = current.FindAll(x=>x==TREE).Count;
        int openCount = current.FindAll(x=>x==OPEN).Count;
        int lumberyardCount = current.FindAll(x=>x==LUMBERYARD).Count;
        
        DebugOutput($"The result after [{numIterations}] iterations is Open [{openCount}] Wood [{woodCount}] and Lumberyard [{lumberyardCount}] for a total of [{woodCount*lumberyardCount}]");
        
    }

    public List<char> Simulate(List<char> input)
    {
        List<char> output = new List<char>();
        for (int y = 0; y < Height; y++)
        {
            for (int x = 0; x < Width; x++)
            {
                int index = (y * Width) + x;
                char resultChar = input[index];
                
                if (input[index] == OPEN)
                {
                    if (CountSurrounding(input, new IntVector2(x, y), TREE) >= 3)
                    {
                        resultChar = TREE;
                    }
                }
                else if (input[index] == TREE)
                {
                    if (CountSurrounding(input, new IntVector2(x, y), LUMBERYARD) >= 3)
                    {
                        resultChar = LUMBERYARD;
                    }
                }
                else if (input[index] == LUMBERYARD)
                {
                    resultChar = OPEN;
                    if (CountSurrounding(input, new IntVector2(x, y), LUMBERYARD) >= 1 &&
                        CountSurrounding(input, new IntVector2(x, y), TREE) >= 1)
                    {
                        resultChar = LUMBERYARD;
                    }
                }
                output.Add(resultChar);
            }
        }
        return output;
    }


    public int CountSurrounding(List<char> input, IntVector2 position, char search)
    {
        int count = 0;
        foreach (var dirMod in IntVector2.AllDirections)
        {
            IntVector2 mod  = position + dirMod;
            if (Helper.InBounds(mod, MinBounds, MaxBounds))
            {
                int index = (mod.Y * Width) + mod.X;
                if (input[index] == search)
                {
                    count++;
                }
            }
        }

        return count;
    }
    
}