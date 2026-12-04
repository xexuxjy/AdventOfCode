using System;
using System.Collections.Generic;

public class Test19_2018 : BaseTest
{
    public override void Initialise()
    {
        Year = 2018;
        TestID = 19;
    }

    public override void Execute()
    {
        
        int programCounterRegister = 0;
        
        List<Instruction> instructions = new List<Instruction>(); 
        foreach (string line in m_dataFileContents)
        {
            if (line.StartsWith("#ip "))
            {
                programCounterRegister = int.Parse(line.Replace("#ip ", "")); 
            }
            else
            {

                string[] splitInstruction = line.Split(' ');
                Instruction instruction = new Instruction();
                instruction.OpCode = splitInstruction[0];
                instruction.Input1 = int.Parse(splitInstruction[1]);
                instruction.Input2 = int.Parse(splitInstruction[2]);
                instruction.Input3 = int.Parse(splitInstruction[3]);
                

                instructions.Add(instruction);
            }
        }

        Dictionary<int, Register> registerMap = new Dictionary<int, Register>();
        RegisterSet registerSet = new RegisterSet();

        int numRegisters = 6;
        
        for (int i = 0; i < numRegisters; i++)
        {
            registerMap[i] = registerSet.GetRegister("" + i);
        }

        if (IsPart2)
        {
            registerMap[0].Value = 1;
        }

        int checkValues = 0;
        int period = 1000000;

        int escapeValue = 0;
        
        int programCounter = 0;
        bool keepGoing = true;
        int count = 0;

        while (keepGoing)
        {
            Instruction instruction = instructions[programCounter];

            bool debugOutput = (checkValues < 10 || checkValues > period - 10);
            debugOutput &= programCounter == 3;
            debugOutput |= count < 100;
            
            
            TryOpCode(instruction.OpCode, instruction.Input1,instruction.Input2,instruction.Input3,registerMap,programCounterRegister,ref programCounter,ref count,debugOutput);

            if (programCounter >= instructions.Count)
            {
                keepGoing = false;
            }
            
            checkValues++;
            if (checkValues == period)
            {
                checkValues = 0;
            }

            if (escapeValue > 0 && checkValues > escapeValue)
            {
                keepGoing = false;
            }
        }

        DebugOutput($"Register 0 contains [{registerMap[0].Value}]");
            
    }

    public void TryOpCode(string opcode, int input1, int input2, int output, Dictionary<int, Register> registerMap,
        int programCounterRegister, ref int programCounter,ref int count,bool debugOutput)
    {
        string preExecute = $"[{count}] ip={programCounter} [{registerMap[0].Value},{registerMap[1].Value},{registerMap[2].Value},{registerMap[3].Value},{registerMap[4].Value},{registerMap[5].Value}] {opcode} {input1} {input2} {output} ";
        count++;
        //save value.
        registerMap[programCounterRegister].Value = programCounter;

        if (IsPart2)
        {
            if (count > 20 && programCounter == 3)
            {
                // [21] ip=3 [0,2,1,1,10550400,10551296] mulr 2 3 4  [0,3,1,1,1,10551296]
                //     [22] ip=4 [0,3,1,1,1,10551296] eqrr 4 5 4  [0,4,1,1,0,10551296]
                //     [23] ip=5 [0,4,1,1,0,10551296] addr 4 1 1  [0,5,1,1,0,10551296]
                //     [24] ip=6 [0,5,1,1,0,10551296] addi 1 1 1  [0,7,1,1,0,10551296]
                //     [25] ip=8 [0,7,1,1,0,10551296] addi 3 1 3  [0,8,1,2,0,10551296]
                //     [26] ip=9 [0,8,1,2,0,10551296] gtrr 3 5 4  [0,9,1,2,0,10551296]
                //     [27] ip=10 [0,9,1,2,0,10551296] addr 1 4 1  [0,10,1,2,0,10551296]
                //     [28] ip=11 [0,10,1,2,0,10551296] seti 2 4 1  [0,2,1,2,0,10551296]

                // for r4 = 1..r5
                // for r2 = 1..r5
                // if r4 * r2 == r5:
                // r0 += r4
                // STOP
                int r5Val = registerMap[5].Value;
                int reduced = (int)Math.Sqrt(r5Val);
                reduced += 1;
                
                //for (int i = 1; i <= reduced; ++i)
                for (int i = 1; i <= r5Val; ++i)
                {
                    if(r5Val % i == 0)
                    {
                        registerMap[0].Value += i;
                    }
                }

                programCounter = 17;
                return;
            }

        }

        switch (opcode)
        {
            case "addr":
                registerMap[output].Value = registerMap[input1].Value + registerMap[input2].Value;
                break;
            case "addi":
                registerMap[output].Value = registerMap[input1].Value + input2;
                break;
            case "mulr":
                registerMap[output].Value = registerMap[input1].Value * registerMap[input2].Value;
                break;
            case "muli":
                registerMap[output].Value = registerMap[input1].Value * input2;
                break;
            case "banr":
                registerMap[output].Value = registerMap[input1].Value & registerMap[input2].Value;
                break;
            case "bani":
                registerMap[output].Value = registerMap[input1].Value & input2;
                break;
            case "borr":
                registerMap[output].Value = registerMap[input1].Value | registerMap[input2].Value;
                break;
            case "bori":
                registerMap[output].Value = registerMap[input1].Value | input2;
                break;
            case "setr":
                registerMap[output].Value = registerMap[input1].Value;
                break;
            case "seti":
                registerMap[output].Value = input1;
                break;
            case "gtir":
                registerMap[output].Value = input1 > registerMap[input2].Value ? 1 : 0;
                break;
            case "gtri":
                registerMap[output].Value = registerMap[input1].Value > input2 ? 1 : 0;
                break;
            case "gtrr":
                registerMap[output].Value = registerMap[input1].Value > registerMap[input2].Value ? 1 : 0;
                break;
            case "eqir":
                registerMap[output].Value = input1 == registerMap[input2].Value ? 1 : 0;
                break;
            case "eqri":
                registerMap[output].Value = registerMap[input1].Value == input2 ? 1 : 0;
                break;
            case "eqrr":
                registerMap[output].Value = registerMap[input1].Value == registerMap[input2].Value ? 1 : 0;
                break;
        }

        string postExecute =
            $"[{registerMap[0].Value},{registerMap[1].Value},{registerMap[2].Value},{registerMap[3].Value},{registerMap[4].Value},{registerMap[5].Value}]";

        if (debugOutput)
        {
            DebugOutput($"{preExecute} {postExecute}");
        }

        // restore and incremement.
        programCounter = registerMap[programCounterRegister].Value;
        programCounter++;
    }

    public struct Instruction
    {
        public String OpCode;
        public int Input1;
        public int Input2;
        public int Input3;
    }
}