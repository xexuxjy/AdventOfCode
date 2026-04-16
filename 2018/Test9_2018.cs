using System;
using System.Collections.Generic;

public class Test9_2018 : BaseTest
{
    public override void Initialise()
    {
        Year = 2018;
        TestID = 9;
    }

    public override void Execute()
    {
        RunGame(9,25);
        RunGame(10,1618);
        RunGame(13,7999);
        RunGame(17,1104);
        RunGame(21,6111);
        RunGame(30,5807);
        RunGame(424,71144);
        RunGame(424,7114400);
    }

    public void RunGame(int numPlayers, int numMarbles)
    {
        LinkedList<int> marbles = new LinkedList<int>();
        LinkedListNode<int> firstMarble = marbles.AddFirst(numMarbles);
        LinkedListNode<int> currentNode = firstMarble;
        Dictionary<int,long> playerScores = new Dictionary<int, long>();

        int playerTurn = 1;
        
        for (int i = 1; i < numMarbles; i++)
        {
            LinkedListNode<int> newNode = new LinkedListNode<int>(i);

            if (i % 23 != 0)
            {
                LinkedListNode<int> afterNode = CircularLinkedList.NextOrFirst(currentNode);
                marbles.AddAfter(afterNode, newNode);
                currentNode = newNode;
            }
            else
            {
                if (!playerScores.ContainsKey(playerTurn))
                {
                    playerScores.Add(playerTurn, 0);
                }
                playerScores[playerTurn] += i;

                LinkedListNode<int> toRemove = currentNode;
                for (int j = 0; j < 7; j++)
                {
                    toRemove = CircularLinkedList.PreviousOrLast(toRemove);
                }
                
                playerScores[playerTurn] += toRemove.Value;
                currentNode = CircularLinkedList.NextOrFirst(toRemove);
                marbles.Remove(toRemove);
            }
            
            playerTurn = (playerTurn +1)%numPlayers;;
        }

        long highestScore = playerScores.Values.Max();
        DebugOutput($"The highest score for {numPlayers} and {numMarbles} is {highestScore}");

    }
    
}