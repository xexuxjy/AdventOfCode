using System;
using System.Collections.Generic;
public class Test14_2018 : BaseTest
{
public override void Initialise()
{
Year = 2018;
TestID = 14;
}
public override void Execute()
{
    List<int> scores = new List<int>();
    List<Elf> elfList = new List<Elf>();
    int numElves = 2;

    int improveAfter = IsTestInput?18:int.Parse(m_dataFileContents[0]);
    int numImprovements = 10;

    scores.Add(3);
    scores.Add(7);

    for (int i = 0; i < numElves; i++)
    {
        Elf elf = new Elf();
        elf.Id = i;
        elf.CurrentScoreIndex = i;
        elfList.Add(elf);
    }

    
    bool keepGoing = true;
    while(keepGoing)
    {
        // string debug = "";
        // for (int j = 0; j < scores.Count; j++)
        // {
        //     if (elfList[0].CurrentScoreIndex == j)
        //     {
        //         debug += $"({scores[j]}) ";
        //     }
        //     else if (elfList[1].CurrentScoreIndex == j)
        //     {
        //         debug += $"[{scores[j]}] ";
        //     }
        //     else
        //     {
        //         debug += $"{scores[j]} ";
        //     }
        // }
        // DebugOutput(debug);        

        
        int totalScore = 0;
        
        foreach (Elf elf in elfList)
        {
            totalScore += scores[elf.CurrentScoreIndex];
        }

        if (totalScore < 10)
        {
            scores.Add(totalScore);
        }
        else
        {
            scores.Add(1);
            scores.Add(totalScore%10);
        }


        //DebugOutput(string.Join(" ",scores));

        foreach (Elf elf in elfList)
        {
            int newIndex = (elf.CurrentScoreIndex+1 + scores[elf.CurrentScoreIndex])%scores.Count;
            elf.CurrentScoreIndex = newIndex;
        }

        if (IsPart1)
        {
            if (scores.Count >= (improveAfter + numImprovements))
            {
                keepGoing = false;
            }
        }
        else
        {
            string temp = "";

            if (scores.Count > m_dataFileContents[0].Length+1)
            {
                
                
                for (int j = scores.Count - (m_dataFileContents[0].Length+1); j < scores.Count; j++)
                {
                    temp += scores[j];
                }

                if (temp.IndexOf(m_dataFileContents[0]) != -1)
                {
                    keepGoing = false;
                }
            }
        }

    }


    string finalScore = "";
    if (IsPart1)
    {
        for (int i = improveAfter; i < improveAfter + numImprovements; i++)
        {
            finalScore += scores[i];
        }
    }
    else
    {
        string temp = string.Join("",scores);
        string searchVal = IsTestInput?"01245":m_dataFileContents[0];
        int index = temp.IndexOf(searchVal);
        finalScore = "" + index;
    }

    // foreach(int score in scores)
    // {
    //     DebugOutput(""+score);
    // }
    
    DebugOutput(finalScore);

}

public class Elf
{
    public int Id;
    public int CurrentScoreIndex;
    
}

}
