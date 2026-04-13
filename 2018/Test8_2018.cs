using System;
using System.Collections.Generic;

public class Test8_2018 : BaseTest
{
    public override void Initialise()
    {
        Year = 2018;
        TestID = 8;
    }

    public override void Execute()
    {
        List<int> treeStructure =  new List<int>();
        foreach (string line in m_dataFileContents)
        {
            string[] tokens = line.Split(' ',StringSplitOptions.RemoveEmptyEntries);
            foreach (string token in tokens)
            {
                treeStructure.Add(int.Parse(token));
            }
        }

        int index = 0;
        Test8TreeNode currentNode = new Test8TreeNode();
        currentNode.NumChildren = treeStructure[index++];
        currentNode.NumMetadata = treeStructure[index++];
        BuildTree(currentNode,treeStructure,ref index);

        int total = IsPart1?CountMetaDataPart1(currentNode):CountMetaDataPart2(currentNode);
        DebugOutput($"The sum of the metadata is {total}");

    }

    public int CountMetaDataPart1(Test8TreeNode node)
    {
        int total = node.MetadataEntries.Sum();
        foreach (var child in node.Children)
        {
            total += CountMetaDataPart1(child);
        }

        return total;
    }

    public int CountMetaDataPart2(Test8TreeNode node)
    {
        if (node.Children.Count == 0)
        {
            return node.MetadataEntries.Sum();
        }

        int total = 0;
        foreach (int metadataIndex in node.MetadataEntries)
        {
            
            if (metadataIndex > 0)
            {
                int adjustedIndex = metadataIndex-1;
                if (adjustedIndex < node.NumChildren)
                {
                    total += CountMetaDataPart2(node.Children[adjustedIndex]);
                }
            }
        }

        return total;
    }

    
    
    public void BuildTree(Test8TreeNode node,List<int> treeStructure,ref int index)
    {
        for (int i = 0; i < node.NumChildren; i++)
        {
            Test8TreeNode child = new Test8TreeNode();
            node.Children.Add(child);
            child.NumChildren = treeStructure[index++];
            child.NumMetadata = treeStructure[index++];
            
            BuildTree(child,treeStructure,ref index);
        }

        for (int i = 0; i < node.NumMetadata; i++)
        {
            node.MetadataEntries.Add(treeStructure[index++]);
        }
    }
    
}

public class Test8TreeNode
{
    public int NumChildren;
    public int NumMetadata;
    public List<Test8TreeNode> Children = new List<Test8TreeNode>();
    public List<int> MetadataEntries = new List<int>();

}