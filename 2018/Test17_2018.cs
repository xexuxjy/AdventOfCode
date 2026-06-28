using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using Spectre.Console;

public class Test17_2018 : BaseTest
{
    private readonly char WALL = '#';
    private readonly char EMPTY = '.';
    private readonly char SPRING = '+';
    private readonly char WATER_MOVING = '|';
    private readonly char WATER_STATIC = '~';

    /*
........+........
#.......|.......#
#.......|.......#
#.......|.......#
#.......|.......#
#.......|.......#
#.....||||||||||#
#....#|#~~~~~~~~#
#....#~#~~~~~~~~#
#....#~#~~~~~~~~#
#....###~~~~~~~~#
#~~~~~~~~~~~~~~~#
#~~~~~~~~~~~~~~~#
#################
*/
    public char[] Board;
    public int Width;
    public int Height;

    public IntVector2 BoardMin;
    public IntVector2 BoardMax;
    public IntVector2 SpringPos;


    public int GetIndex(IntVector2 position)
    {
        return (position.Y * Width) + position.X;
    }

    public bool IsWall(IntVector2 position)
    {
        return Board[GetIndex(position)] == WALL;
    }

    public bool IsEmpty(IntVector2 position)
    {
        char c = Board[GetIndex(position)];
        return c == EMPTY || c == WATER_MOVING || c == SPRING;
    }


    public bool IsWater(IntVector2 position)
    {
        return Board[GetIndex(position)] == WATER_STATIC;
    }

    public void SetBoard(IntVector2 position, char character)
    {
        Board[GetIndex(position)] = character;
    }

    public override void Initialise()
    {
        Year = 2018;
        TestID = 17;
    }

    public override void Execute()
    {
        IntVector2 min = new IntVector2(int.MaxValue, int.MaxValue);
        IntVector2 max = new IntVector2(int.MinValue, int.MinValue);

        List<(IntVector2, IntVector2)> inputs = new List<(IntVector2, IntVector2)>();
        foreach (string line in m_dataFileContents)
        {
            int xStart = 0;
            int xEnd = 1;
            int yStart = 0;
            int yEnd = 1;

            IntVector2 start = new IntVector2();
            IntVector2 end = new IntVector2();

            string[] tokens = line.Split(',', StringSplitOptions.TrimEntries);
            if (tokens[0].StartsWith("x="))
            {
                xStart = Convert.ToInt32(tokens[0].Replace("x=", ""));
                xEnd = xStart + 1;
            }
            else
            {
                yStart = Convert.ToInt32(tokens[0].Replace("y=", ""));
                yEnd = yStart + 1;
            }

            string[] tokens2 = tokens[1].Split("..", StringSplitOptions.TrimEntries);

            if (tokens2[0].StartsWith("x="))
            {
                xStart = Convert.ToInt32(tokens2[0].Replace("x=", ""));
                xEnd = Convert.ToInt32(tokens2[1]) + 1;
            }
            else
            {
                yStart = Convert.ToInt32(tokens2[0].Replace("y=", ""));
                yEnd = Convert.ToInt32(tokens2[1]) + 1;
            }

            start = new IntVector2(xStart, yStart);
            end = new IntVector2(xEnd, yEnd);

            inputs.Add((start, end));

            min.Min(start);
            max.Max(end);
        }

        IntVector2 size = max; // - min;
        Width = size.X;
        Height = size.Y;

        Width++;
        
        
        Board = new char[Width * Height];
        Array.Fill(Board, EMPTY);

        foreach (var input in inputs)
        {
            for (int y = input.Item1.Y; y < input.Item2.Y; y++)
            {
                for (int x = input.Item1.X; x < input.Item2.X; x++)
                {
                    Board[y * Width + x] = WALL;
                }
            }
        }

        SpringPos = new IntVector2(500, 0);
        Board[GetIndex(SpringPos)] = SPRING;

        BoardMin = min;
        BoardMin.X--;
        //BoardMin.Min(SpringPos);

        BoardMax = max;
        BoardMax.X++;

        bool useTestBoard = false;

        if (useTestBoard)
        {
            string[] testBoard = new string[]
            {
                "......+..........",
                ".................",
                ".................",
                "#...............#",
                "#...............#",
                "#...............#",
                "#...............#",
                "#...............#",
                "#...............#",
                "#....#.#........#",
                "#....#.#........#",
                "#....#.#........#",
                "#....###........#",
                "#...............#",
                "#...............#",
                "#################"
            };


            Width = testBoard[0].Length;
            Height = testBoard.Length;

            Board = new char[Width * Height];
            for (int y = 0; y < Height; y++)
            {
                for (int x = 0; x < Width; x++)
                {
                    Board[y * Width + x] = testBoard[y][x];
                }
            }

            SpringPos = new IntVector2(testBoard[0].IndexOf(SPRING), 0);
            BoardMin = new IntVector2(0, 1);
            BoardMax = new IntVector2(Width, Height);
        }
        //DebugOutput(Helper.DrawGrid(Board, Width, Height));


        WaterSource startSource = new WaterSource() { StartPosition = SpringPos };
        startSource.Active = true;

        WaterSources.Add(startSource);


        int waterCount = 0;
        int staticWaterCount = 0;


        int[] counts = new int[] { 1, 2, 3, 4, 5 };
        int[] staticCounts = new int[] { 1, 2, 3, 4, 5 };

        int iteration = 0;
        bool keepGoing = true;
        while (keepGoing)
        {
            foreach (WaterSource waterSource in WaterSources.Where(x => x.Active)
                         .OrderByDescending(x => x.CurrentPosition.Y))
            {
                if (IsEmpty(waterSource.StartPosition))
                {
                    TraceWaterPath(waterSource);
                }
                else
                {
                    //waterSource.Active = false;
                }
                // string text = Helper.DrawGrid(Board, Width, Height);
                // DebugOutput(text);
                // DebugOutput("\n\n");
            }

            foreach (WaterSource waterSource in NewWaterSources)
            {
                WaterSources.Add(waterSource);
            }

            NewWaterSources.Clear();


            waterCount = 0;
            staticWaterCount = 0;
            for (int y = BoardMin.Y; y < BoardMax.Y; y++)
            {
                for (int x = BoardMin.X; x < BoardMax.X; x++)
                {
                    char c = Board[GetIndex(new IntVector2(x, y))];
                    if (c == WATER_MOVING || c == WATER_STATIC)
                    {
                        waterCount++;
                    }

                    if (c == WATER_STATIC)
                    {
                        staticWaterCount++;
                    }
                }
            }

            counts[iteration % counts.Length] = waterCount;
            staticCounts[iteration % counts.Length] = staticWaterCount;
            iteration++;
            bool allMatch = true;

            for (int i = 0; i < counts.Length; i++)
            {
                if (counts[i] != counts[(i + 1) % counts.Length])
                {
                    allMatch = false;
                }
            }

            if (allMatch)
            {
                keepGoing = false;
            }
        }

        DrawGrid();

        // adjust for original spring
        //waterCount--;
        DebugOutput($"Water managed to reach {waterCount} squares");
        DebugOutput($"Static water {staticWaterCount} squares");
    }

    public void DrawGrid()
    {
        StringBuilder sb = new StringBuilder();
        for (int y = BoardMin.Y; y < BoardMax.Y; y++)
        {
            for (int x = BoardMin.X; x < BoardMax.X; x++)
            {
                sb.Append(Board[GetIndex(new IntVector2(x, y))]);
            }
            sb.AppendLine();
        }
        DebugOutput(sb.ToString());
    }
    
    
    public bool InBounds(IntVector2 position)
    {
        return Helper.InBounds(position, Width, Height);
    }

    public bool CheckSide(IntVector2 position, IntVector2 side, out int steps)
    {
        bool hasWall = false;
        IntVector2 checkSide = position + side;

        steps = 0;
        bool checkComplete = false;
        while (!checkComplete)
        {
            if (InBounds(checkSide))
            {
                if (IsWall(checkSide))
                {
                    hasWall = true;
                    checkComplete = true;
                }
                else
                {
                    IntVector2 checkBelow = checkSide + IntVector2.Up;
                    if (InBounds(checkBelow))
                    {
                        steps++;
                        if (IsEmpty(checkBelow))
                        {
                            checkComplete = true;
                        }
                    }
                }
            }
            else
            {
                checkComplete = true;
            }

            checkSide += side;
        }

        return hasWall;
    }

    public void FillSide(WaterSource waterSource, IntVector2 position, IntVector2 side, int steps, char fillchar)
    {
        for (int i = 0; i <= steps; i++)
        {
            SetBoard(position + (side * i), fillchar);
        }
    }

    private static int fixedNumber = 3;

    public void TraceWaterPath(WaterSource waterSource)
    {
        waterSource.CurrentPosition = waterSource.StartPosition;

        bool debugSection = false;
        // if (waterSource.StartPosition == new IntVector2(482, 233))
        // {
        //     if (fixedNumber >= 0)
        //     {
        //         debugSection = true;
        //         fixedNumber--;
        //     }
        // }

        bool complete = false;
        while (!complete)
        {
            if (debugSection)
            {
                DrawGrid();
            }

            if (InBounds(waterSource.CurrentPosition))
            {
                if (IsEmpty(waterSource.CurrentPosition))
                {
                    IntVector2 checkBelow = waterSource.CurrentPosition + IntVector2.Up;

                    if (checkBelow == new IntVector2(6, 9))
                    {
                        int ibreak = 0;
                    }

                    //string test = Helper.DrawGrid(Board,Width,Height);

                    if (InBounds(checkBelow))
                    {
                        if (IsEmpty(checkBelow))
                        {
                            SetBoard(waterSource.CurrentPosition, WATER_MOVING);
                        }
                        else //if (IsWall(checkBelow) || IsWater(checkBelow))
                        {
                            bool wallLeft = CheckSide(waterSource.CurrentPosition, IntVector2.Left, out int numStepsL);
                            bool wallRight = CheckSide(waterSource.CurrentPosition, IntVector2.Right,
                                out int numStepsR);

                            if (wallLeft && wallRight)
                            {
                                SetBoard(waterSource.CurrentPosition, WATER_STATIC);
                                FillSide(waterSource, waterSource.CurrentPosition, IntVector2.Left, numStepsL,
                                    WATER_STATIC);
                                FillSide(waterSource, waterSource.CurrentPosition, IntVector2.Right, numStepsR,
                                    WATER_STATIC);
                                //string test2 = Helper.DrawGrid(Board,Width,Height);
                                int ibreak = 0;
                            }
                            else
                            {
                                FillSide(waterSource, waterSource.CurrentPosition, IntVector2.Left, numStepsL,
                                    WATER_MOVING);
                                FillSide(waterSource, waterSource.CurrentPosition, IntVector2.Right, numStepsR,
                                    WATER_MOVING);
                                if (!wallLeft)
                                {
                                    IntVector2 pos = waterSource.CurrentPosition + (IntVector2.Left * numStepsL);
                                    WaterSource child = waterSource.AddChild(pos);
                                    //SetBoard(pos,SPRING);
                                    NewWaterSources.Add(child);
                                }

                                if (!wallRight)
                                {
                                    IntVector2 pos = waterSource.CurrentPosition + (IntVector2.Right * numStepsR);
                                    WaterSource child = waterSource.AddChild(pos);
                                    //SetBoard(pos,SPRING);
                                    NewWaterSources.Add(child);
                                }
                            }

                            complete = true;
                        }
                    }
                    else
                    {
                        SetBoard(waterSource.CurrentPosition, WATER_MOVING);
                        complete = true;
                    }
                }

                waterSource.CurrentPosition += IntVector2.Up;
            }
            else
            {
                complete = true;
            }
        }
    }


    public class WaterSource : IEquatable<WaterSource>
    {
        public bool Equals(WaterSource? other)
        {
            if (other is null) return false;
            if (ReferenceEquals(this, other)) return true;
            return StartPosition.Equals(other.StartPosition);
        }

        public override bool Equals(object? obj)
        {
            if (obj is null) return false;
            if (ReferenceEquals(this, obj)) return true;
            if (obj.GetType() != GetType()) return false;
            return Equals((WaterSource)obj);
        }

        public override int GetHashCode()
        {
            return StartPosition.GetHashCode();
        }

        public bool Active;

        public IntVector2 StartPosition;
        public IntVector2 CurrentPosition;
        public List<WaterSource> Children = new List<WaterSource>();
        public int Depth;

        public WaterSource AddChild(IntVector2 position)
        {
            WaterSource child = new WaterSource();
            child.StartPosition = position;
            child.Depth = Depth + 1;
            Children.Add(child);
            child.Active = true;
            return child;
        }
    }


    public HashSet<WaterSource> WaterSources = new HashSet<WaterSource>();

    public HashSet<WaterSource> NewWaterSources = new HashSet<WaterSource>();
    //public HashSet<IntVector2> DeadWaterSources = new HashSet<IntVector2>();
}