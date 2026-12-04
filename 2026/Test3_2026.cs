using System;
using System.Collections.Generic;
using System.Diagnostics;

public class Test3_2026 : BaseTest
{
    private const char TREE = '#';
    
    public override void Initialise()
    {
        Year = 2026;
        TestID = 3;
    }

    public override void Execute()
    {
        int width=0;
        int height=0;
        
        char[] grid = Helper.GetCharGrid(m_dataFileContents,ref width,ref height);

        HashSet<Square> allSquares = new HashSet<Square>();
        
        int numSquares = 0;
        for (int y = 0; y < height; ++y)
        {
            for (int x = 0; x < width; ++x)
            {
                IntVector2 topLeft = new IntVector2(x, y);
                if (grid[Helper.GetIndex(topLeft, width)] == TREE)
                {
                    int maxRange = Math.Min(height-y,width-x);
                    // only look for things down and to right to avoid double counting
                    if (IsPart1)
                    {
                        for (int i = 1; i < maxRange; ++i)
                        {
                            
                            if (IsTree(topLeft + new IntVector2(i, 0),grid, width,height) &&
                                IsTree(topLeft + new IntVector2(i, i),grid, width,height) &&
                                IsTree(topLeft + new IntVector2(0, i),grid, width,height))
                            {
                                numSquares++;
                            }
                        }
                    }
                    else
                    {
                        for (int y2 = 0; y2 < height; ++y2)
                        {
                            for (int x2 = 0; x2 < width; ++x2)
                            {
                                IntVector2 corner2 = new IntVector2(x2, y2);
                                if (corner2 != topLeft)
                                {
                                    if (IsTree(corner2,grid,width,height))
                                    {
                                        IntVector2 diff = topLeft - corner2;
                                        IntVector2 orthogonal = diff.Rotate90();
                                        IntVector2 corner3 = topLeft + orthogonal;
                                        if (IsTree(corner3,grid,width,height))
                                        {
                                            IntVector2 corner4 = corner3 - diff;
                                            if (IsTree(corner4,grid,width,height))
                                            {
                                                Square square = new Square(topLeft, corner2, corner3, corner4);
                                                allSquares.Add(square);
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }

        if (IsPart2)
        {
            numSquares = allSquares.Count;
        }
        
        DebugOutput($"There are {numSquares} squares");

    }

    public bool IsTree(IntVector2 pos, char[] grid, int width,int height)
    {
        if (Helper.InBounds(pos, width, height))
        {
            return grid[Helper.GetIndex(pos, width)] == TREE;
        }

        return false;
    }
    
    public class Square : IEquatable<Square>
    {
        public Square(IntVector2 p1, IntVector2 p2, IntVector2 p3, IntVector2 p4)
        {
            List<IntVector2> points = new List<IntVector2>();
            points.Add(p1);
            points.Add(p2);
            points.Add(p3);
            points.Add(p4);
            points = points.OrderBy(x => x.X).ThenBy(y => y.Y).ToList();
            Pos1 = points[0];
            Pos2 = points[1];
            Pos3 = points[2];
            Pos4 = points[3];
            
        }

        public Square(List<IntVector2> points)
        {
            Debug.Assert(points.Count == 4);
            points = points.OrderBy(x => x.X).ThenBy(y => y.Y).ToList();
            Pos1 = points[0];
            Pos2 = points[1];
            Pos3 = points[2];
            Pos4 = points[3];
        }
        
        
        public bool Equals(Square other)
        {
            return Pos1.Equals(other.Pos1) && Pos2.Equals(other.Pos2) && Pos3.Equals(other.Pos3) && Pos4.Equals(other.Pos4);
        }

        public override bool Equals(object? obj)
        {
            return obj is Square other && Equals(other);
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Pos1, Pos2, Pos3, Pos4);
        }

        public IntVector2 Pos1;
        public IntVector2 Pos2;
        public IntVector2 Pos3;
        public IntVector2 Pos4;
    }
}