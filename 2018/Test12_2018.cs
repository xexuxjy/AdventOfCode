using System;
using System.Collections.Generic;

public class Test12_2018 : BaseTest
{
    public override void Initialise()
    {
        Year = 2018;
        TestID = 12;
    }

    public override void Execute()
    {

        List<string> rules = new List<string>();
        string initialStateStr = m_dataFileContents[0];
        initialStateStr = initialStateStr.Replace("initial state: ", "");
        List<char>initialState = initialStateStr.ToList();
       
        for (int i = 2; i < m_dataFileContents.Count; i++)
        {
            rules.Add(m_dataFileContents[i]);
        }

        List<List<char>> generations = new List<List<char>>();
        
        int numGenerations = 20;
        List<char> currentGeneration = new  List<char>();
        currentGeneration.AddRange(initialState);

        for (int i = 0; i < numGenerations; i++)
        {
            List<char> newGeneration = new  List<char>();
            generations.Add(newGeneration);

            for (int c = 0; c < currentGeneration.Count; c++)
            {
                char resultChar = '.';
                foreach (string rule in rules)
                {
                    if (Matches(currentGeneration, c, rule))
                    {
                        resultChar = rule.Last();
                        break;
                    }
                }
                newGeneration.Add(resultChar);
            }
            // two new empty to the right and left?

            
            newGeneration.Add('.');
            newGeneration.Add('.');
            newGeneration.Add('.');
            newGeneration.Add('.');
            
            newGeneration.Insert(0,'.');
            newGeneration.Insert(0,'.');
            newGeneration.Insert(0,'.');
            newGeneration.Insert(0,'.');
            
            currentGeneration = newGeneration;
        }

        DebugOutput(string.Join("", initialState));
        int genCount = 1;
        foreach (List<char> generation in generations)
        {
            string temp = "";
            for (int i = 0; i < generation.Count; i++)
            {
                int adjusted = (i - (genCount * 2));
                if (adjusted >= -5 && adjusted <= 120)
                {
                    temp += generation[i];
                }
                
            }
            DebugOutput(temp);
            genCount++;
            //DebugOutput(string.Join("", generation));
        }

        int finalScore = 0;

        for (int i = 0; i < currentGeneration.Count; i++)
        {
            if (currentGeneration[i] == '#')
            {
                finalScore += (i - (numGenerations*2));
            }
        }
        DebugOutput($"Final score is {finalScore}");
    }

        public bool Matches(List<char> generation, int position, string rule)
        {
            char L2 = position >= 2 ? generation[position - 2] : '.';
            char L1 = position >= 1 ? generation[position - 1] : '.';
            char R1 = position < generation.Count-1 ? generation[position + 1] : '.';
            char R2 = position < generation.Count-2 ? generation[position + 2] : '.';

            if(L2 == rule[0] && L1 == rule[1] && generation[position] == rule[2] &&  R1 == rule[3] && R2 == rule[4])
            {
                return true;
            }

            return false;
        }
        
}