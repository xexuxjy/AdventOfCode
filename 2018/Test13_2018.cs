using System;
using System.Collections.Generic;

public class Test13_2018 : BaseTest
{
    
    
    public override void Initialise()
    {
        Year = 2018;
        TestID = 13;
    }

    public override void Execute()
    {
        List<Cart> carts = new List<Cart>();
        Dictionary<IntVector2, char> trackLayout = new Dictionary<IntVector2, char>();

        for (int y = 0; y < m_dataFileContents.Count; y++)
        {
            string line = m_dataFileContents[y];
            for (int x = 0; x < line.Length; x++)
            {
                char c = line[x];
                if (IsCart(c))
                {
                    Cart cart = new Cart();
                    cart.Position = new IntVector2(x, y);
                    cart.Direction = Helper.DirectionFromPointer(c);
                    carts.Add(cart);
                    if (cart.Direction == IntVector2.Left || cart.Direction == IntVector2.Right)
                    {
                        trackLayout[new IntVector2(x, y)] = '-';
                    }
                    else
                    {
                        trackLayout[new IntVector2(x, y)] = '|';
                    }
                }
                else if (IsTrack(c) || IsJunction(c))
                {
                    trackLayout[new IntVector2(x, y)] = c;
                }
            }
        }

        if (IsPart1)
        {
            SimulatePart1(carts, trackLayout);
        }
        else
        {
            SimulatePart2(carts, trackLayout);
        }
        
    }


    public void SimulatePart1(List<Cart> carts,Dictionary<IntVector2, char> trackLayout)
    {
        int collisionCount = 0;
        int turnCount = 0;
        IntVector2 firstCollision = IntVector2.Zero;
        while (collisionCount == 0)
        {
            foreach (Cart c in carts.OrderBy(x => x.Position.Y).ThenBy((x => x.Position.X)))
            {
                IntVector2 nextPosition = c.Position + c.Direction;

                foreach (Cart c2 in carts)
                {
                    if (c2 != c)
                    {
                        if (c2.Position == nextPosition)
                        {
                            if (collisionCount == 0)
                            {
                                firstCollision = nextPosition;
                            }

                            collisionCount++;
                        }
                    }
                }

                char trackAtNew = trackLayout[nextPosition];
                if (IsJunction(trackAtNew))
                {
                    c.MakeTurn();
                }
                else if (IsTrack(trackAtNew))
                {
                    if (trackAtNew == '\\')
                    {
                        if (c.Direction == IntVector2.Left || c.Direction == IntVector2.Right)
                        {
                            c.Direction = Helper.TurnRight(c.Direction);
                        }
                        else if (c.Direction == IntVector2.Down || c.Direction == IntVector2.Up)
                        {
                            c.Direction = Helper.TurnLeft(c.Direction);
                        }
                    }
                    else if (trackAtNew == '/')
                    {
                        if (c.Direction == IntVector2.Left || c.Direction == IntVector2.Right)
                        {
                            c.Direction = Helper.TurnLeft(c.Direction);
                        }
                        else if (c.Direction == IntVector2.Down || c.Direction == IntVector2.Up)
                        {
                            c.Direction = Helper.TurnRight(c.Direction);
                        }
                    }
                    // dont care about others?

                }
                else
                {
                    int ibreak = 0;
                }

                c.Position = nextPosition;


            }

            //carts.Sort((x, y) => x.Position.Y.CompareTo(y.Position.Y));
            turnCount++;
        }
        DebugOutput($"First collision occurred at position {firstCollision} turn {turnCount}");

    }

    public void SimulatePart2(List<Cart> carts, Dictionary<IntVector2, char> trackLayout)
    {
        int collisionCount = 0;
        int turnCount = 0;
        IntVector2 firstCollision = IntVector2.Zero;
        while (carts.Count > 1)
        {
            HashSet<Cart> collidedCarts = new HashSet<Cart>();
            foreach (Cart c in carts.OrderBy(x => x.Position.Y).ThenBy((x => x.Position.X)))
            {
                if (collidedCarts.Contains(c))
                {
                    continue;
                }
                
                IntVector2 nextPosition = c.Position + c.Direction;

                foreach (Cart c2 in carts)
                {
                    if (c2 != c)
                    {
                        if (c2.Position == nextPosition)
                        {
                            collidedCarts.Add(c);
                            collidedCarts.Add(c2);
                        }
                    }
                }

                char trackAtNew = trackLayout[nextPosition];
                if (IsJunction(trackAtNew))
                {
                    c.MakeTurn();
                }
                else if (IsTrack(trackAtNew))
                {
                    if (trackAtNew == '\\')
                    {
                        if (c.Direction == IntVector2.Left || c.Direction == IntVector2.Right)
                        {
                            c.Direction = Helper.TurnRight(c.Direction);
                        }
                        else if (c.Direction == IntVector2.Down || c.Direction == IntVector2.Up)
                        {
                            c.Direction = Helper.TurnLeft(c.Direction);
                        }
                    }
                    else if (trackAtNew == '/')
                    {
                        if (c.Direction == IntVector2.Left || c.Direction == IntVector2.Right)
                        {
                            c.Direction = Helper.TurnLeft(c.Direction);
                        }
                        else if (c.Direction == IntVector2.Down || c.Direction == IntVector2.Up)
                        {
                            c.Direction = Helper.TurnRight(c.Direction);
                        }
                    }
                    // dont care about others?

                }
                else
                {
                    int ibreak = 0;
                }

                c.Position = nextPosition;


            }

            carts.RemoveAll(x=>collidedCarts.Contains(x));
            
            //carts.Sort((x, y) => x.Position.Y.CompareTo(y.Position.Y));
            turnCount++;
        }
        DebugOutput($"Position of final cart is  {carts[0].Position}");

        
    }

    
    
    public bool IsCart(char c)
    {
        return c == '<' || c == '>' || c == 'v'  || c == '^';
    }

    public bool IsJunction(char c)
    {
        return c == '+';
    }
    
    public bool IsTrack(char c)
    {
        return c == '/' || c == '\\' || c == '|' || c == '-';
    }
    
    
    public class Cart
    {
        public IntVector2 Position;
        public IntVector2 Direction;
        public int TurnCount;

        public void MakeTurn()
        {
            if (TurnCount == 0)
            {
                Direction = Helper.TurnLeft(Direction);
            }
            else if (TurnCount == 1)
            {
                
            }
            else if (TurnCount == 2)
            {
                Direction = Helper.TurnRight(Direction);
            }
            TurnCount++;
            TurnCount = TurnCount % 3;
        }

    }


    public void DrawTracks(List<Cart> carts, Dictionary<IntVector2, char> trackLayout)
    {
        for (int y = 0; y < 50; y++)
        {
            string line = "";
            for (int x = 0; x < 50; x++)
            {
                char c = ' ';
                IntVector2 pos = new IntVector2(x, y);
                trackLayout.TryGetValue(pos, out c);

                foreach (Cart cart in carts)
                {
                    if (cart.Position == pos)
                    {
                        c = Helper.PointerFromDirection(cart.Direction);
                        break;
                    }
                }

                line += c;
            }

            DebugOutput(line);
        }
    }
    
}


