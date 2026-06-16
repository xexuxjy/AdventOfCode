using System;
using System.Collections.Generic;
using System.Security.AccessControl;

public class Test16_2018 : BaseTest
{
    public override void Initialise()
    {
        Year = 2018;
        TestID = 16;
    }

    public override void Execute()
    {
        int numRegisters = 4;
        int numOpCodes = 16;
        
        
        List<(string,string,string)> testCases = new List<(string,string,string)>();

        for (int c = 0; c < m_dataFileContents.Count;)
        {
            if (m_dataFileContents[c].StartsWith("Before"))
            {
                testCases.Add((m_dataFileContents[c], m_dataFileContents[c + 1], m_dataFileContents[c + 2]));
                c += 3;
            }
            else
            {
                c++;
            }
        }


        Dictionary<int, string> opcodeDictionary = new Dictionary<int, string>();

        int opcodeCount = 0;
        opcodeDictionary.Add(opcodeCount++, "addr");
        opcodeDictionary.Add(opcodeCount++, "addi");
        opcodeDictionary.Add(opcodeCount++, "mulr");
        opcodeDictionary.Add(opcodeCount++, "muli");
        opcodeDictionary.Add(opcodeCount++, "banr");
        opcodeDictionary.Add(opcodeCount++, "bani");
        opcodeDictionary.Add(opcodeCount++, "borr");
        opcodeDictionary.Add(opcodeCount++, "bori");
        opcodeDictionary.Add(opcodeCount++, "setr");
        opcodeDictionary.Add(opcodeCount++, "seti");
        opcodeDictionary.Add(opcodeCount++, "gtir");
        opcodeDictionary.Add(opcodeCount++, "gtri");
        opcodeDictionary.Add(opcodeCount++, "gtrr");
        opcodeDictionary.Add(opcodeCount++, "eqir");
        opcodeDictionary.Add(opcodeCount++, "eqri");
        opcodeDictionary.Add(opcodeCount++, "eqrr");
        
        Dictionary<int,List<string>> opcodeMatchCounts = new Dictionary<int,List<string>>();
        Dictionary<int,(HashSet<string>,HashSet<string>)> overallOpcodeMatchCounts = new Dictionary<int,(HashSet<string>,HashSet<string>)>();

        for (int c = 0; c < numOpCodes; c++)
        {
            (HashSet<string>,HashSet<string>) opcodeMatches =  (new HashSet<string>(),new HashSet<string>());
            overallOpcodeMatchCounts.Add(c, opcodeMatches);
        
            // fully populate the instructions , they will be removed by failed sets later.
            // for (int d = 0; d < numOpCodes; d++)
            // {
            //     opcodeMatches.Add(opcodeDictionary[d]);
            // }
        }
        
        
        int[] startValues = new int[numRegisters];
        int[] instructionValues = new int[numRegisters];
        int[] endValues = new int[numRegisters];
        
        Dictionary<int, Register> registerMap = new Dictionary<int, Register>();
        RegisterSet registerSet = new RegisterSet();

        for (int i = 0; i < numRegisters; i++)
        {
            registerMap[i] = registerSet.GetRegister("" + i);
        }

        int part1Score = 0;
        int count = 0;
        foreach(var testCase in testCases)
        {
            string before = testCase.Item1;
            string instruction = testCase.Item2;
            string after = testCase.Item3;

            string[] registerValues = Helper.SubstringBetween(before, "[", "]").Split(',');
            for (int i = 0; i < registerValues.Length; i++)
            {
                startValues[i] = int.Parse(registerValues[i]);
            }

            registerValues = instruction.Split(' ');
            for (int i = 0; i < registerValues.Length; i++)
            {
                instructionValues[i] = int.Parse(registerValues[i]);
            }

            registerValues = Helper.SubstringBetween(after, "[", "]").Split(',');
            for (int i = 0; i < registerValues.Length; i++)
            {
                endValues[i] = int.Parse(registerValues[i]);
            }

            opcodeMatchCounts.Clear();
            
            for (int opCode = 0; opCode < numOpCodes; opCode++)
            {
                for (int j = 0; j < numRegisters; j++)
                {
                    registerMap[j].Value = startValues[j];
                }

                TryOpCode(opCode, instructionValues[1], instructionValues[2], instructionValues[3], registerMap);

                string possibleCode = opcodeDictionary[opCode];
                
                bool matches = true;
                for (int i = 0; i < numRegisters; i++)
                {
                    if (registerMap[i].Value != endValues[i])
                    {
                        // remove from possible and add to exclude
                        overallOpcodeMatchCounts[instructionValues[0]].Item1.Remove(possibleCode);
                        overallOpcodeMatchCounts[instructionValues[0]].Item2.Add(possibleCode);
                        
                        matches = false;
                        break;
                    }
                }
                // if that worked then add a possible outcome.
                if (matches)
                {
                    if(!opcodeMatchCounts.TryGetValue(instructionValues[0],out List<string> possibleCodes))
                    {
                        possibleCodes = new List<string>();
                        opcodeMatchCounts[instructionValues[0]] = possibleCodes;
                        
                        
                    }
                    // add to possible if not already excluded.
                    if(!overallOpcodeMatchCounts[instructionValues[0]].Item2.Contains(possibleCode))
                    {
                        overallOpcodeMatchCounts[instructionValues[0]].Item1.Add(possibleCode);
                    }
                    
                    possibleCodes.Add(opcodeDictionary[opCode]);
                }
                
            }

            foreach (var list in opcodeMatchCounts.Values)
            {
                if (list.Count >= 3)
                {
                    part1Score++;
                }
            }
            
            count += 3;
        }
        DebugOutput($"There are {part1Score} out of {testCases.Count} test cases that have 3 or more possible matches");
        foreach (int code in overallOpcodeMatchCounts.Keys)
        {
            DebugOutput($"Opcode {code} should be : {string.Join(',',overallOpcodeMatchCounts[code].Item1)}");
        }
        
        // need to remove other values, start with known where there is only one valid value and remove that from others?

        bool keepGoing = true;
        while (keepGoing)
        {
            List<string> clearList = new List<string>();
            foreach (var value in overallOpcodeMatchCounts.Values)
            {
                if (value.Item1.Count == 1)
                {
                    clearList.Add(value.Item1.First());
                }
            }

            bool cleared = false;
            foreach (string valueToClear in clearList)
            {
                foreach (var value in overallOpcodeMatchCounts.Values)
                {
                    if (value.Item1.Count > 1 && value.Item1.Contains(valueToClear))
                    {
                        value.Item1.Remove(valueToClear);
                        cleared = true;
                    }
                }
            }
            
            if(!cleared)
            {
                keepGoing = false;
            }
            
        }

        DebugOutput($"After clearing");
        
        foreach (int code in overallOpcodeMatchCounts.Keys)
        {
            DebugOutput($"Opcode {code} should be : {string.Join(',',overallOpcodeMatchCounts[code].Item1)}");
        }

        // ok, should be able to run the program now...

        
        
        RegisterSet finalRegisterSet = new RegisterSet();
        
        Dictionary<int, Register> finalRegisterMap = new Dictionary<int, Register>();

        for (int i = 0; i < numRegisters; i++)
        {
            finalRegisterMap[i] = finalRegisterSet.GetRegister("" + i);
        }

        
        Dictionary<int,int> translatedOpcodes =  new Dictionary<int,int>();

        foreach (int code in overallOpcodeMatchCounts.Keys)
        {
            foreach (int key in opcodeDictionary.Keys)
            {
                if (opcodeDictionary[key].Equals(overallOpcodeMatchCounts[code].Item1.First()))
                {
                    translatedOpcodes[code] = key;
                }
            }
        }
            
        List<string> instructions = new List<string>();
        for (int i = m_dataFileContents.Count - 1; i >= 0; i--)
        {
            if (m_dataFileContents[i] != "")
            {
                instructions.Add(m_dataFileContents[i]);
            }
            else
            {
                break;
            }
        }

        instructions.Reverse();
        
        foreach (string line in instructions)
        {
            string[] registerValues = line.Split(' ');
            for (int i = 0; i < registerValues.Length; i++)
            {
                instructionValues[i] = int.Parse(registerValues[i]);
            }

            int translatedOpCode = translatedOpcodes[instructionValues[0]];
            TryOpCode(translatedOpCode,  instructionValues[1], instructionValues[2], instructionValues[3],finalRegisterMap);

        }

        if (IsPart2)
        {
            int finalValue = finalRegisterMap[0].Value;
            DebugOutput($"The final value in register 0 is {finalValue}");
        }


    }

    public void TryOpCode(int opcode, int input1,int input2,int output,Dictionary<int, Register> registerMap)
    {
        switch (opcode)
        {
            case 0:
                registerMap[output].Value = registerMap[input1].Value + registerMap[input2].Value;
                break;
            case 1:
                registerMap[output].Value = registerMap[input1].Value + input2;
                break;
            case 2:
                registerMap[output].Value = registerMap[input1].Value * registerMap[input2].Value;
                break;
            case 3:
                registerMap[output].Value = registerMap[input1].Value * input2;
                break;
            case 4:
                registerMap[output].Value = registerMap[input1].Value & registerMap[input2].Value;
                break;
            case 5:
                registerMap[output].Value = registerMap[input1].Value & input2;
                break;
            case 6:
                registerMap[output].Value = registerMap[input1].Value | registerMap[input2].Value;
                break;
            case 7:
                registerMap[output].Value = registerMap[input1].Value | input2;
                break;
            case 8:
                registerMap[output].Value = registerMap[input1].Value;
                break;
            case 9:
                registerMap[output].Value = input1;
                break;
            case 10:
                registerMap[output].Value = input1 > registerMap[input2].Value ? 1 : 0;
                break;
            case 11:
                registerMap[output].Value = registerMap[input1].Value > input2 ? 1 : 0;
                break;
            case 12:
                registerMap[output].Value = registerMap[input1].Value > registerMap[input2].Value ? 1 : 0;
                break;
            case 13:
                registerMap[output].Value = input1 == registerMap[input2].Value ? 1 : 0;
                break;
            case 14:
                registerMap[output].Value = registerMap[input1].Value == input2 ? 1 : 0;
                break;
            case 15:
                registerMap[output].Value = registerMap[input1].Value == registerMap[input2].Value ? 1 : 0;
                break;
        }

    }
    
}