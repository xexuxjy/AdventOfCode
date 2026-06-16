using System;
using System.Collections.Generic;
using System.Text;

public class Test15_2018 : BaseTest,IMapDataInt
{
    static List<Unit> Units = new List<Unit>();
    static Dictionary<IntVector2,char> Map = new Dictionary<IntVector2, char>();

    public override void Initialise()
    {
        Year = 2018;
        TestID = 15;
    }

    public string DrawMap(Dictionary<IntVector2, char> map,List<Unit> units)
    {
        IntVector2 min = new IntVector2(Int32.MaxValue, Int32.MaxValue);
        IntVector2 max = new IntVector2(Int32.MinValue, Int32.MinValue);

        foreach (IntVector2 v in map.Keys)
        {
            min.Min(v);
            max.Max(v);
        }

        StringBuilder sb = new StringBuilder();
        for (int y = min.Y; y <= max.Y; y++)
        {
            for (int x = min.X; x <= max.X; x++)
            {
                sb.Append(map[new IntVector2(x, y)]);
            }

            foreach (Unit unit in units.FindAll(z => z.Position.Y == y).OrderBy(z => z.Position.X))
            {
                sb.Append($" {unit.Side}({unit.HitPoints}) ");
            }
            
            sb.AppendLine();
        }

        return sb.ToString();
    }
    
    public override void Execute()
    {
        for(int y=0;y<m_dataFileContents.Count;++y)
        {
            string line = m_dataFileContents[y];
            for (int x = 0; x < line.Length; ++x)
            {
                IntVector2 position = new IntVector2(x, y);
                if (line[x] == '#')
                {
                    Map[position] = '#';
                }
                else
                {
                    Map[position] = '.';
                    if (line[x] == 'E' || line[x] == 'G')
                    {
                        Map[position] = line[x];
                        Unit unit = new Unit(){Side=""+line[x],Position = position,AttackPower = 3,HitPoints = 200};
                        Units.Add(unit);
                    }
                }
            }
        }

        AStarInt astarInt = new AStarInt(SearchMethod.AStar);
        astarInt.Initialize(this);
        
        bool battleWon = false;
        int limitRoundCount = 0;

        int roundCount = 0;
        int finalScore = 0;
        DebugOutput(DrawMap(Map,Units));
        
        while (!battleWon)
        {
            foreach (Unit unit in Units.OrderBy(x => x.Position.Y).ThenBy(x => x.Position.X))
            {
                unit.ProcessRound(Units, Map, astarInt);
            }

            roundCount++;
            
            int goblinCount = Units.Count(x => (x.Side == "G" && x.HitPoints > 0));
            int elfCount = Units.Count(x => (x.Side == "E" && x.HitPoints > 0));

            DebugOutput($"Round [{roundCount}] Elves [{elfCount}] Goblins [{goblinCount}]");

            DebugOutput(DrawMap(Map,Units));

            
            if (goblinCount == 0 || elfCount == 0)
            {
                // last round didn't complete fully
                //roundCount--;
                
                battleWon = true;
                int unitsHealth = 0;
                foreach (Unit unit in Units)
                {
                    if (unit.HitPoints > 0)
                    {
                        unitsHealth += unit.HitPoints;
                    }
                }
                finalScore = roundCount * unitsHealth; 
                DebugOutput($"Final score after {roundCount} rounds is {finalScore}");
            }

            if (limitRoundCount > 0)
            {
                limitRoundCount--;
                if (limitRoundCount == 0)
                {
                    break;
                }
            }
            
            
        }

        
    }

    public class Unit
    {
        public string Side;
        public IntVector2 Position;
        public int AttackPower;
        public int HitPoints;
        
        public List<Unit> Targets = new List<Unit>();
        public IntVector2 TargetPosition = new IntVector2(int.MaxValue,int.MaxValue);

        public void BuildTargetsForRound(List<Unit> units)
        {
            Targets.Clear();
            foreach (Unit unit in units)
            {
                if (unit.Side != Side && unit.HitPoints > 0)
                {
                    Targets.Add(unit);
                }
            }
            // sort targets by distance.
            Targets.OrderBy(x => x.Position.ManhattanDistance(Position));
        }


        public void ProcessRound(List<Unit> units,Dictionary<IntVector2,char> map,AStarInt astarInt)
        {
            if (HitPoints > 0)
            {
                BuildTargetsForRound(units);
                if (Targets.Count > 0)
                {
                    //ChooseTargetPosition(map,astarInt);
                    ChooseTargetPosition2(map,astarInt);
                    MoveAndAttack(map);
                }
            }
        }
        
        // public void ChooseTargetPosition(Dictionary<IntVector2,char> map,AStarInt astarInt)
        // {
        //     // Find the adjacent target with the lowest hitpoints
        //     CurrentTarget = Targets.FindAll(x=>x.Position.ManhattanDistance(Position)==1).OrderBy(x=>x.HitPoints).FirstOrDefault();
        //     // No target in range.
        //     if (CurrentTarget == null)
        //     {
        //         // find all possible positions
        //         HashSet<IntVector2> possiblePositions = new HashSet<IntVector2>();
        //         foreach (Unit unit in Targets)
        //         {
        //             foreach (IntVector2 offset in IntVector2.Directions)
        //             {
        //                 IntVector2 newPosition = unit.Position + offset;
        //                 if (map.ContainsKey(newPosition) && map[newPosition] == '.')
        //                 {
        //                     possiblePositions.Add(newPosition);
        //                 }
        //             }
        //         }
        //         TargetPosition = new IntVector2(int.MaxValue,int.MaxValue);
        //         
        //         List<List<IntVector2>> possibleRoutes = new List<List<IntVector2>>();
        //         foreach (IntVector2 possiblePosition in possiblePositions)
        //         {
        //             List<IntVector2> route = new List<IntVector2>();
        //             if (astarInt.FindPath(Position, possiblePosition, route))
        //             {
        //                 possibleRoutes.Add(route);
        //             }
        //         }
        //
        //         
        //         
        //         
        //         // find the shortest routes.
        //         possibleRoutes.Sort((x,y) => x.Count.CompareTo(y.Count));
        //
        //         if (possibleRoutes.Count > 0)
        //         {
        //
        //             int shortestRoute = possibleRoutes.Select(x=>x.Count).Min();
        //             possibleRoutes.RemoveAll(x=>x.Count > shortestRoute);
        //
        //             List<IntVector2> chosenRoute = possibleRoutes.OrderBy(x => x.Last().Y).ThenBy(x => x.Last().X).FirstOrDefault();
        //             if (chosenRoute != null)
        //             {
        //                 IntVector2 diff = IntVector2.Zero;
        //                 //IntVector2 chosenPosition = chosenRoute.Last();
        //                 IntVector2 chosenPosition = chosenRoute[1];
        //                 if (chosenPosition.Y >= Position.Y)
        //                 {
        //                     if (chosenPosition.X != Position.X)
        //                     {
        //                         diff = chosenPosition.X > Position.X? IntVector2.Right : IntVector2.Left;
        //                     }
        //                     else
        //                     {
        //                         diff = IntVector2.Up;
        //                     }
        //                 }
        //                 else
        //                 {
        //                     diff = IntVector2.Down;
        //                 }
        //
        //                 TargetPosition = Position + diff;
        //
        //                 // if (diff.Y != 0)
        //                 // {
        //                 //     TargetPosition = Position + ((diff.Y > 0) ? IntVector2.Up : IntVector2.Down);
        //                 // }
        //                 // else
        //                 // {
        //                 //     TargetPosition = Position + ((diff.X > 0) ? IntVector2.Right : IntVector2.Left);
        //                 // }
        //                 //TargetPosition = chosenRoute[1];
        //             }
        //             
        //             // int minLength = possibleRoutes[0].Count;
        //             //
        //             // List<IntVector2> possiblemoves = new List<IntVector2>();
        //             //
        //             // foreach (List<IntVector2> possibleRoute in possibleRoutes)
        //             // {
        //             //     if (possibleRoute.Count == minLength)
        //             //     {
        //             //         possiblemoves.Add(possibleRoute[1]);
        //             //     }
        //             // }
        //             // if (possiblemoves.Count > 0)
        //             // {
        //             //     TargetPosition = possiblemoves.OrderBy(x => x.Y).ThenBy(x => x.X).First();
        //             // }
        //         }
        //
        //     }
        //     
        // }

        public void ChooseTargetPosition2(Dictionary<IntVector2,char> map,AStarInt astarInt)
        {
            TargetPosition = new IntVector2(int.MaxValue,int.MaxValue);

            if (Targets.FindAll(x => x.Position.ManhattanDistance(Position) == 1).OrderBy(x => x.HitPoints)
                    .FirstOrDefault() != null)
            {
                // don't need to move.
                return;
            }
            
            IntVector2 min = new IntVector2(Int32.MaxValue, Int32.MaxValue);
            IntVector2 max = new IntVector2(Int32.MinValue, Int32.MinValue);

            foreach (IntVector2 v in map.Keys)
            {
                min.Min(v);
                max.Max(v);
            }
            // find all possible positions
            HashSet<IntVector2> possiblePositions = new HashSet<IntVector2>();
            foreach (Unit unit in Targets)
            {
                foreach (IntVector2 offset in IntVector2.Directions)
                {
                    IntVector2 newPosition = unit.Position + offset;
                    if (map.ContainsKey(newPosition) && map[newPosition] == '.')
                    {
                        // if it's reachable.
                        List<IntVector2> route = new List<IntVector2>();
                        if (astarInt.FindPath(Position, newPosition, route))
                        {
                            possiblePositions.Add(newPosition);
                        }
                    }
                }
            }
            
            // Find the closest possible position
            IntVector2 minPosition = new  IntVector2(int.MaxValue, int.MaxValue);
            int minScore = int.MaxValue;
            foreach (IntVector2 v in possiblePositions)
            {
                int score = (v.Y * max.X) + v.X;
                if (score < minScore)
                {
                    minScore = score;
                    minPosition = v;
                }
            }

            List<List<IntVector2>> possibleRoutes = new List<List<IntVector2>>();
            List<IntVector2> currentRoute = new List<IntVector2>();
            FindRoutes(Position, minPosition, currentRoute, possibleRoutes, min, max);


            // List<List<IntVector2>> possibleRoutes = new List<List<IntVector2>>();
            // foreach (IntVector2 possiblePosition in possiblePositions)
            // {
            //     List<IntVector2> currentRoute = new List<IntVector2>();
            //     FindRoutes(Position, possiblePosition, currentRoute, possibleRoutes, min, max);
            // }

            // this list should contain all shortest routes.

            // now remove ones that aren't first in reading order
            
            
            List<IntVector2> chosenRoute = null;
            int highScore = int.MaxValue;
            if (possibleRoutes.Count > 0)
            {
                // choose the destination of the route that comes first in reading order.
                foreach (List<IntVector2> route in possibleRoutes)
                {
                    
                    int score = (route.Last().Y * max.X) + route.Last().X;
                    if (score < highScore)
                    {
                        highScore = score;
                        chosenRoute = route;
                    }
                }
            }

            possibleRoutes.RemoveAll(x => ((x.Last().Y * max.X) + x.Last().X) > highScore);
            if (possibleRoutes.Count > 0)
            {

                chosenRoute = null;
                highScore = int.MaxValue;

                foreach (List<IntVector2> route in possibleRoutes)
                {
                    int score = (route[0].Y * max.X) + route[0].X;
                    if (score < highScore)
                    {
                        highScore = score;
                        chosenRoute = route;
                    }
                }

                if (chosenRoute != null && chosenRoute.Count > 0)
                {
                    TargetPosition = chosenRoute[0];
                }
            }
        }

        
        public void TakeDamage(int amount, Dictionary<IntVector2, char> map)
        {
            HitPoints -= amount;
            if (HitPoints <= 0)
            {
                map[Position] = '.';
            }
        }
        
        public void MoveAndAttack(Dictionary<IntVector2, char> map)
        {
            if (TargetPosition.X != int.MaxValue)
            {
                Move(TargetPosition,map);    
            }
            
            Unit currentTarget = Targets.FindAll(x=>x.Position.ManhattanDistance(Position)==1).OrderBy(x=>x.HitPoints).FirstOrDefault();
            
            if (currentTarget != null)
            {
                currentTarget.TakeDamage(AttackPower,map);
            }

        }

        public void Move(IntVector2 newPosition, Dictionary<IntVector2, char> map)
        {
            map[Position] = '.';
            map[newPosition] = Side[0];
            Position = newPosition;
        }
        
    }

    public bool CanMove(IntVector2 from, IntVector2 to)
    {
        return Map.ContainsKey(to) && Map[to] == '.';
    }

    public IntVector2[] GetDirections()
    {
        return IntVector2.Directions;
    }

    public float DistanceToTarget(IntVector2 v, IntVector2 t)
    {
        return v.ManhattanDistance(t);
    }
    
    public static void FindRoutes(IntVector2 current, IntVector2 to, List<IntVector2> currentRoute,
        List<List<IntVector2>> succesfulRoutes,IntVector2 min,IntVector2 max)
    {
        int shortest = int.MaxValue;
        
        if (succesfulRoutes.Count > 0)
        {
            shortest = succesfulRoutes.Min(x => x.Count);
        }

        if (currentRoute.Count > shortest)
        {
            return;
        }
        
        if (current == to)
        {
            if (currentRoute.Count <= shortest)
            {
                if (currentRoute.Count < shortest)
                {
                    succesfulRoutes.Clear();
                }
                succesfulRoutes.Add(currentRoute);
            }

            return;
        }
        // try moving towards.
        foreach (IntVector2 v in IntVector2.Directions.OrderBy(x=>(current + x).ManhattanDistance(to)))
        {
            IntVector2 adjusted = current + v;
            if (Helper.InBounds(adjusted, min, max) && (Map.ContainsKey(adjusted) && Map[adjusted] == '.'))
            {
                if (!currentRoute.Contains(adjusted))
                {
                    List<IntVector2> routeCopy = new List<IntVector2>();
                    routeCopy.AddRange(currentRoute);
                    routeCopy.Add(adjusted);
                    FindRoutes(adjusted, to, routeCopy, succesfulRoutes, min, max);
                }
            }
        }
    
    }
    
}


