using System;
using System.Collections.Generic;
using System.Text;

public class Test4_2026 : BaseTest
{
    public override void Initialise()
    {
        Year = 2026;
        TestID = 4;
    }

    public override void Execute()
    {
        int total = 0;
        foreach (string barcode in m_dataFileContents)
        {
            string shortened = ShortenCode(barcode);
            total += shortened.Length;
        }
        
        DebugOutput($"Total instructions {total}");
    }

    public string ShortenCode(string originalCode)
    {
        HashSet<char> uniqueChars = new HashSet<char>(originalCode.ToCharArray());
        
        // quick tests to reduce recursion
        if (uniqueChars.Count == 1)
        {
            // pick simple option
            if (originalCode[0] == '?')
            {
                return "r";
            }
            return  ""+originalCode[0];
        }
        
        if (uniqueChars.Count == 2)
        {
            // if it's just a char and a wildcard then return that char
            if (uniqueChars.Contains('?'))
            {
                return uniqueChars.First(x=>x!='?').ToString();
            }
        }
        HashSet<string> uniqueCodes = new HashSet<string>();
        GenerateOptions(originalCode.ToCharArray(),0,uniqueCodes);
        
        
        // return shortest unique code
        
        return uniqueCodes.OrderBy(x=>x.Length).First();
    }

    public string ShortenCode2(string originalCode)
    {
        for (int segmentLength = 2; segmentLength < originalCode.Length; segmentLength++)
        {
            StringBuilder sb = new StringBuilder();
            string segment = null;
            while (sb.Length < originalCode.Length)
            {
                for (int j = 0; j < segmentLength; j++)
                {
                    sb.Append(originalCode[j]);
                }

                if (segment == null)
                {
                    segment = sb.ToString();
                }
            }

            bool matches = true;
            char[] chars =  sb.ToString().ToCharArray();
            for (int c = 0; c < originalCode.Length; c++)
            {
                if (chars[c] != originalCode[c])
                {
                    matches = false;
                    break;
                }
            }

            if (matches)
            {
                return segment;
            }

        }
        return originalCode;
    }
    
    public void GenerateOptions(char[] input,int position,HashSet<string> uniqueCodes)
    {
        if (position >= input.Length)
        {
            string shortened = ShortenCode2(new string(input));
            //uniqueCodes.Add(new string(input));
            uniqueCodes.Add(shortened);
            return;
        }
        
        char[] replacements = { 'r', 'o', 'y', 'g', 'b', 'v' };
        
        if (input[position] == '?')
        {
            foreach (char replacement in replacements)
            {
                char[] clone = input.Clone() as char[];
                clone[position] = replacement;
                GenerateOptions(clone,position + 1, uniqueCodes);
            }
        }
        else
        {
            GenerateOptions(input, position+1,uniqueCodes);    
        }
    }
    
}