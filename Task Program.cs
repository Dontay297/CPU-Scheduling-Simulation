using System;
using System.Linq;
using System.Collections.Generic;
using System.Diagnostics;
namespace CPUSchedulingSimulation;

class TaskProgram
{
  static List<Process> _processes = new();
    static void Main()
    {
       //EngineTests.RunAll();
       //return;
      //Remeber to add processes.cvs data here//
      int choice = 0;
      Console.WriteLine("Hello, welcome to the CPU Task Schedluling Program");
      _processes.Add(new Process(1, 0, 10, 1, 2, 3));
      _processes.Add(new Process(2, 2, 6, 2, 1, 2));
      _processes.Add(new Process(3, 4, 8, 1, 3, 1));
      _processes.Add(new Process(4, 5, 5, 3));
      _processes.Add(new Process(5, 6, 7, 2, 2, 2));
      
      _processes.Add(new Process(6, 7, 4, 1));
      _processes.Add(new Process(7, 8, 9, 3, 4, 1));
      _processes.Add(new Process(8, 10, 6, 2));
      _processes.Add(new Process(9, 11, 3, 1, 1, 2));
      _processes.Add(new Process(10, 12, 8, 2));
      
      _processes.Add(new Process(11, 13, 5, 3));
      _processes.Add(new Process(12, 14, 7, 1, 3, 2));
      _processes.Add(new Process(13, 15, 4, 2));
      _processes.Add(new Process(14, 16, 6, 1, 2, 1));
      _processes.Add(new Process(15, 18, 8, 3));
      
      _processes.Add(new Process(16, 19, 5, 2, 1, 3));
      _processes.Add(new Process(17, 20, 7, 1));
      _processes.Add(new Process(18, 21, 4, 2, 2, 2));
      _processes.Add(new Process(19, 22, 9, 1, 4, 1));
      _processes.Add(new Process(20, 24, 6, 3));

    do{
      Console.WriteLine("==== Main Tasks ====");
      Console.WriteLine("1.FIRST COME FIRST SERVE");
      Console.WriteLine("2.PRIORITY");
      Console.WriteLine("3.ROUND ROBIN");
      Console.WriteLine("4 EXIT");
      Console.WriteLine("Tell me, what type of algorithm do you want use ?");

      int.TryParse(Console.ReadLine(), out choice);

      switch (choice)
      {
        case 1: FCFS();
        break;

        case 2: Priority();
        break;

        case 3: RR();
        break;

        case 4: Console.WriteLine("Okay, Exting menu...");
        break;

        default: Console.WriteLine("Invalid number, pick a number from 1 - 3 or hit 4 to exit");
        break;

      }
      }

   while(choice != 4);

  }
    


static void FCFS()
  {
    RunSimulation(new FcfsScheduler());
  }

static void Priority()
  {
    RunSimulation(new PriorityScheduler());
  }

static void RR()
  {
    Console.Write("Enter a Time Quantum: ");
    int quantum = int.TryParse(Console.ReadLine(), out int q) && q > 0? q:4;
    RunSimulation(new RoundRobinScheduler(quantum));
  }

 static void RunSimulation(IScheduler scheduler)
  {
    var engine = new SimulationEngine(scheduler);

    var processCopies = _processes.Select(p => p.Clone()).ToList();

    var results = engine.Run(processCopies);

    printResults(results, scheduler);

    engine.PrintGanttChart();
  }
  
static void printResults(List<Process> results, IScheduler scheduler)
{
    Console.WriteLine($"\n*** {scheduler.Name} Scheduling ***\n");

    Console.WriteLine(
        $"{"PID",-5} {"Arrival",-8} {"Burst",-8} {"Priority",-10} {"IOStart",-8} {"IOLength",-10} {"Completion",-12} {"Turnaround",-12} {"Waiting",-8}");

    foreach (var p in results)
    {
        string ioStart = p.IoRequests.Count > 0
            ? p.IoRequests[0].AtCpuTime.ToString()
            : "-";

        string ioLength = p.IoRequests.Count > 0
            ? p.IoRequests[0].Duration.ToString()
            : "-";

        Console.WriteLine(
            $"{p.Pid,-5} " +
            $"{p.ArrivalTime,-8} " +
            $"{p.BurstTime,-8} " +
            $"{p.Priority,-10} " +
            $"{ioStart,-8} " +
            $"{ioLength,-10} " +
            $"{p.CompletionTime,-12} " +
            $"{p.TurnaroundTime,-12} " +
            $"{p.WaitingTime,-8}");
    }

    if (results.Count > 0)
    {
        double avgTurnaround = results.Average(p => p.TurnaroundTime);
        double avgWaiting = results.Average(p => p.WaitingTime);

        Console.WriteLine();
        Console.WriteLine($"Average Turnaround Time: {avgTurnaround:F2}");
        Console.WriteLine($"Average Waiting Time:    {avgWaiting:F2}");
    }
}
}  
