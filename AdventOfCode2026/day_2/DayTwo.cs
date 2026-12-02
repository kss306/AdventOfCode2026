namespace AdventOfCode2026.day_2;

public class DayTwo : IRunner
{
    public void Run()
    {
        
        string data = Input.Data;
        
        Console.WriteLine($"Data: {data}");
        Console.WriteLine("--------------------");

        string programInput = RearangeProgramString();
        
        if (string.IsNullOrEmpty(programInput)) 
            return;
        
        Console.WriteLine($"Program input: {programInput}");

        int stepsMadeSinceLast = 0;
        int stepsMadeTotal = 0;

        bool running = true;
        bool firstPass = true;
        int startingIndex = 1;


        while (running)
        {
            
            for (int i = startingIndex; i < data.Length; i++)
            {
                if(firstPass)
                {
                    firstPass = false;
                    startingIndex = 0;
                }
                
                char character = data[i];
            
                stepsMadeSinceLast++;

                if (programInput.Length == 0)
                {
                    running = false;
                    break;
                }
                
                if(character == programInput[0])
                {
                    programInput = programInput.Remove(0, 1);
                    stepsMadeTotal += stepsMadeSinceLast;
                    stepsMadeSinceLast = 0;
                }
            } 
        }
        
        
        
        Console.WriteLine($"Steps made: {stepsMadeTotal}");
        
    }

    private string RearangeProgramString()
    {
        // Rearanges the Program string to the largest possible movepath Part 2 of Day 2
        
        string prio = "rvbgyo";
        string newProgram = "";

        string oldProgram = Input.Program;

        foreach (char priochar in prio)
        {
            foreach (char character in oldProgram)
            {
                if(character == priochar)
                {
                    newProgram += character;
                }
            }
        }
        
        return newProgram;

    }
}