using System;
using System.Collections.Generic;

public class Test1_2026 : BaseTest
{
    public override void Initialise()
    {
        Year = 2026;
        TestID = 1;
    }

    public override void Execute()
    {
        List<int> ids = new List<int>();
        foreach (string line in m_dataFileContents)
        {
            ids.Add(int.Parse(line));
        }

        Dictionary<int,int> occurrences = new Dictionary<int, int>();
        foreach (int id in ids)
        {
            if (!occurrences.ContainsKey(id))
            {
                occurrences.Add(id, 0);
            }
            occurrences[id]++;
        }

        int numKeys = 3;
        int score = 1;
        
        IOrderedEnumerable<KeyValuePair<int,int>> orderedOccurrences = IsPart1 ? occurrences.OrderByDescending(o => o.Value) : occurrences.OrderBy(o => o.Value);
        
        foreach (KeyValuePair<int, int> pair in orderedOccurrences)
        {
            score *= pair.Key;
            numKeys--;
            if (numKeys == 0)
            {
                break;
            }

        }

        DebugOutput($"Final score is {score}");
    }
}