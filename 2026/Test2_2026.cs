using System;
using System.Collections.Generic;

public class Test2_2026 : BaseTest
{
    public override void Initialise()
    {
        Year = 2026;
        TestID = 2;
    }

    public override void Execute()
    {
        string waypoints = "roygbv";
        int currentPosition = 0;
        string program = m_dataFileContents[0];

        
        int total = 0;
        char lastChar = '\0';

        if (IsPart1)
        {
            foreach (char c in program)
            {
                if (c == lastChar)
                {
                    currentPosition++;
                    total++;
                    currentPosition = currentPosition % waypoints.Length;
                }

                while (waypoints[currentPosition] != c)
                {
                    currentPosition++;
                    total++;
                    currentPosition = currentPosition % waypoints.Length;
                }

                lastChar = c;
            }
        }
        else
        {
            List<char> availableCommands = new List<char>();
            foreach (char c2 in program)
            {
                availableCommands.Add(c2);
            }

            char c = waypoints[0];
            lastChar = waypoints[0];
            
            while (ChooseNextCommand(waypoints[currentPosition], waypoints, availableCommands, ref c))
            {
                if (c == lastChar)
                {
                    currentPosition++;
                    total++;
                    currentPosition = currentPosition % waypoints.Length;
                }

                while (waypoints[currentPosition] != c)
                {
                    currentPosition++;
                    total++;
                    currentPosition = currentPosition % waypoints.Length;
                }

                lastChar = c;

            }
        }

        DebugOutput($"Finished with {total} steps");
        
    }

    public bool ChooseNextCommand(char currentLocation, string waypoints,List<char> availableCommands, ref char chosenCommand)
    {
        int increment = waypoints.Length;
        while (availableCommands.Count > 0)
        {
            int index = (waypoints.IndexOf(currentLocation)+increment) % waypoints.Length;
            char preferredLocation = waypoints[index];
            if (availableCommands.Contains(preferredLocation))
            {
                availableCommands.Remove(preferredLocation);
                chosenCommand = preferredLocation;
                return true;
            }

            increment--;
        }
        
        return false;
    }
    
}