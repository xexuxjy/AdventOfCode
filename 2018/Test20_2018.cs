using System;
using System.Collections.Generic;
using System.Text;

public class Test20_2018 : BaseTest
{
    private const char WALL = '#';
    private const char UNKNOWN = '?';
    private const char DOOR = '|';
    private const char EMPTY = '.';
    
    public override void Initialise()
    {
        Year = 2018;
        TestID = 20;
    }

    public override void Execute()
    {
        if (IsTestInput)
        {
            //TestString("^WNE$", 3);
            TestString("^ENWWW(NEEE|SSE(EE|N))$", 10);
            //TestString("^ENNWSWW(NEWS|)SSSEEN(WNSE|)EE(SWEN|)NNN$", 18);
            // TestString("^ESSWWN(E|NNENN(EESS(WNSE|)SSS|WWWSSSSE(SW|NNNE)))$", 23);
            // TestString("^WSSEESWWWNW(S|NENNEEEENN(ESSSSW(NWSW|SSEN)|WSWWN(E|WWS(E|SS))))$", 31);
        }
        else
        {
            TestString(m_dataFileContents[0],-1);
        }
    }

    public List<(int,int)> ExtractSections(string input)
    {
        Stack<int> openPos = new Stack<int>();
        List<(int,int)> pairs = new List<(int,int)>();
        
        for (int i = 0; i < input.Length; i++)
        {
            if (input[i] == '(')
            {
                openPos.Push(i);
            }
            else if (input[i] == ')')
            {
                pairs.Add((openPos.Pop(),i));
            }
        }

        return pairs;
    }
    
    
    
    
    
    public void TestString(string input,int expected)
    {
        RegExpNode startNode = BuildNode(input);
        IntVector2 startPosition = new IntVector2(0, 0);
        Dictionary<IntVector2, char> discoveredMap = new Dictionary<IntVector2, char>();
        discoveredMap.Add(startPosition, 'S');


        foreach (IntVector2 child in startNode.PositionEnumerator(startPosition, discoveredMap))
        {

        }

        // any questionmarks are now walls?
        foreach (var key in discoveredMap.Keys)
        {
            if (discoveredMap[key] == UNKNOWN)
            {
                discoveredMap[key] = WALL;
            }
        }
        //DrawMap(discoveredMap);
        
        int maxCost = startNode.CalcOpenDoors();
        
        DebugOutput($"{(maxCost == expected?"PASS":"FAIL")}  The longest route cost for {input}  was {maxCost}  / {expected} .");


    }
    


    public void DrawMap(Dictionary<IntVector2, char> discoveredMap)
    {
        IntVector2 min = new IntVector2(int.MaxValue,Int32.MaxValue);
        IntVector2 max = new IntVector2(int.MinValue,Int32.MinValue);

        foreach (var k in discoveredMap.Keys)
        {
            min.Min(k);
            max.Max(k);
        }
        
        int width = max.X  - min.X;
        int height = max.Y - min.Y;
        width += 1;
        height += 1;
        
        StringBuilder sb = new StringBuilder();
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                IntVector2 pos = min + new IntVector2(x, y);
                if (discoveredMap.ContainsKey(pos))
                {
                    sb.Append(discoveredMap[pos]);
                }
                else
                {
                    sb.Append(' ');
                }
            }

            sb.AppendLine();
        }
        DebugOutput(sb.ToString());
        
        
    }
    
    
    // ^ENNWSWW(NEWS|)SSSEEN(WNSE|)EE(SWEN|)NNN$
    // ^ENWWW(NEEE|SSE(EE|N))$

    public bool IsDirection(char c)
    {
        return (c == 'N' || c == 'S' || c == 'E' || c == 'W');
    }
    
    public RegExpNode BuildNode(string input)
    {
        Stack<RegExpNode> groupStack = new Stack<RegExpNode>();
        
        RegExpNodeChildGroup rootGroup = new RegExpNodeChildGroup(null);
        groupStack.Push(rootGroup);
        
        
        for(int i=0; i<input.Length;)
        {
             
            char c = input[i];
            
            if (IsDirection(c))
            {
                string text = "" ;
                do
                {
                    text += c;
                    i++;
                    c = input[i];
                } while (IsDirection(c));

                groupStack.Peek().Children.Add(new RegExpNodeText() { RouteSegment = text });

            }
            else if (c == '(')
            {
                RegExpNodeChildGroup childGroup = new RegExpNodeChildGroup(groupStack.Peek());
                groupStack.Peek().Children.Add(childGroup);
                groupStack.Push(childGroup);
                RegExpOptionNode optionNode = new RegExpOptionNode();
                childGroup.Children.Add(optionNode);
                groupStack.Push(optionNode);
                i++;
            }
            else if (c == ')')
            {
                groupStack.Pop();
                groupStack.Pop();
                i++;
            }
            else if (c == '|')
            {
                RegExpOptionNode optionNode = new RegExpOptionNode();
                groupStack.Peek().Children.Add(optionNode);
                groupStack.Push(optionNode);
                i++;    
            }
            else
            {
                i++;
            }
        }
        return rootGroup;
    }


    public class RegExpNodeText : RegExpNode
    {
        public string RouteSegment ="";

        public override int CalcOpenDoors()
        {
            return RouteSegment.Length;
        }

        public override IEnumerable<IntVector2> PositionEnumerator(IntVector2 startPosition,Dictionary<IntVector2, char> discoveredMap)
        {
            IntVector2 position = startPosition;  
            foreach (char c in RouteSegment)
            {
                switch (c)
                {
                    case 'N':
                        position += IntVector2.Down;
                        break;
                    case 'S':
                        position += IntVector2.Up;
                        break;
                    case 'E':
                        position += IntVector2.Right;
                        break;
                    case 'W':
                        position += IntVector2.Left;
                        break;
                }

                PopulateMap(position, discoveredMap);
                discoveredMap[position] = DOOR;
                switch (c)
                {
                    case 'N':
                        position += IntVector2.Down;
                        break;
                    case 'S':
                        position += IntVector2.Up;
                        break;
                    case 'E':
                        position += IntVector2.Right;
                        break;
                    case 'W':
                        position += IntVector2.Left;
                        break;
                }

                discoveredMap[position] = EMPTY;
                PopulateMap(position, discoveredMap);

                yield return position;
            }
        }
        public void PopulateMap(IntVector2 location,Dictionary<IntVector2, char> discoveredMap)
        {

            foreach (IntVector2 v in IntVector2.DiagonalDirections)
            {
                discoveredMap[location+v] = WALL;    
            }
        

            foreach(IntVector2 v in IntVector2.Directions)
            {
                if (!discoveredMap.ContainsKey(location + v))
                {
                    discoveredMap[location + v] = UNKNOWN;
                }
            }
        }
        
    }

    public class RegExpNodeChildGroup : RegExpNode
    {
        private RegExpNode m_parent;

        public RegExpNodeChildGroup(RegExpNode parent)
        {
            m_parent = parent;
        }

        public override IEnumerable<IntVector2> PositionEnumerator(IntVector2 startPosition,Dictionary<IntVector2, char> discoveredMap)
        {
            int nodeCount = 0;
            foreach (RegExpNode child in Children)
            {
                IntVector2 pos = startPosition;
                foreach (var val in child.PositionEnumerator(pos,discoveredMap))
                {
                    nodeCount++;
                    if (nodeCount > MaxNodeCount)
                    {
                        MaxNodeCount = nodeCount;
                    }
                    yield return val;
                }
            }        
        }

        public override int CalcOpenDoors()
        {
            int total = 0;
            return 0;
        }
    }

    public class RegExpOptionNode : RegExpNode
    {

    }
    
    
    public class RegExpNode
    {
        public List<RegExpNode> Children = new List<RegExpNode>();

        public int MaxNodeCount = 0;
        
        
        public virtual IEnumerable<IntVector2> PositionEnumerator(IntVector2 startPosition,Dictionary<IntVector2, char> discoveredMap)
        {
            return null;
        }

        public virtual int CalcOpenDoors()
        {
            return 0;
        }
    }
}