using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

public class Test10_2018 : BaseTest
{
    public override void Initialise()
    {
        Year = 2018;
        TestID = 10;
    }

    public override void Execute()
    {
        List<IntVector2> positions = new List<IntVector2>();
        List<IntVector2> velocities = new List<IntVector2>();

        // position=< 9,  1> velocity=< 0,  2>
        string numberPattern = @"\.*[\+-]?\d+\.*";

        Regex r1 = new Regex(numberPattern);
        foreach (string line in m_dataFileContents)
        {
            Match m1 = r1.Match(line);
            int px = int.Parse(m1.Value);
            m1 = m1.NextMatch();
            int py = int.Parse(m1.Value);
            m1 = m1.NextMatch();        
            int vx = int.Parse(m1.Value);
            m1 = m1.NextMatch();        
            int vy = int.Parse(m1.Value);
        
            positions.Add(new IntVector2(px, py));
            velocities.Add(new IntVector2(vx, vy));
        }

        int ibreak = 0;

        int numRounds = IsTestInput?20:100000;

        int bestRound = -1;
        int bestRoundWidth = int.MaxValue;
        int bestRoundHeight = int.MaxValue;
        string bestRoundData = "";
        
        // find the round where the height and width are minimised? (closest packing is probably the message)
        
        for (int i = 0; i < numRounds; i++)
        {
            List<IntVector2> newPositions = new List<IntVector2>();
            for (int j = 0; j < positions.Count; ++j)
            {
                newPositions.Add(positions[j]+(velocities[j]*i));
            }

            int minx = int.MaxValue;
            int maxx = int.MinValue;
            int miny = int.MaxValue;
            int maxy = int.MinValue;

            
            foreach (IntVector2 v in newPositions)
            {
                minx = Math.Min(minx, v.X);
                maxx = Math.Max(maxx, v.X);
                miny = Math.Min(miny, v.Y);
                maxy = Math.Max(maxy, v.Y);
            }

            int width = maxx - minx;
            int height = maxy - miny;

            if (width < bestRoundWidth && height < bestRoundHeight)
            {
                bestRoundWidth = width;
                bestRoundHeight = height;
                bestRound = i;
                //bestRoundData = Helper.DrawGridSparse(newPositions);
            }
        }

        DebugOutput($"Best round was {bestRound}");
        
        List<IntVector2> finalPositions = new List<IntVector2>();
        for (int j = 0; j < positions.Count; ++j)
        {
            finalPositions.Add(positions[j]+(velocities[j]*bestRound));
        }
        
        bestRoundData = Helper.DrawGridSparse(finalPositions);
        DebugOutput(bestRoundData);
        
    }
    
    
    
    
}