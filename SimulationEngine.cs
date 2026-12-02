using System.Collections.Generic;
using System;


namespace CPUSchedulingSimulation;

public class SimulationEngine
{
    // Scheduler used to determine process selection and preemption
    private readonly IScheduler _scheduler;

    // Stores CPU execution history for Gantt chart generation
    public List<string> GanttChart { get; } = new();

    public SimulationEngine(IScheduler scheduler)
    {
        _scheduler = scheduler;
    }
// Displays the recorded CPU execution timeline   
public void PrintGanttChart()
{
    Console.WriteLine("\nGantt Chart:");

    foreach (var item in GanttChart)
    {
        Console.Write($"|{item, -4}");
    }

    Console.WriteLine("|");

    for (int i = 0; i <= GanttChart.Count; i++)
    {
        Console.Write($"{i,-5}");
    }

    Console.WriteLine();
}
    
// Executes the simulation until all processes have completed
public List<Process> Run(List<Process> processes)
    {
        int time = 0;
        var notArrived = new List<Process>(processes);
        var readyQueue = new List<Process>();
        var ioQueue = new List<Process>();
        var finished = new List<Process>();
        Process running = null;
        Process ioDevice = null;
        int ticksThisTurn = 0;

        // Continues execution until every process has terminated
        while (finished.Count < processes.Count)
        {
            // Move newly arrived processes into the ready queue
            for (int i = notArrived.Count -1; i >= 0; i--)
            {
             if (notArrived[i].ArrivalTime == time)
                {
                    var p = notArrived[i];
                    p.State = ProcessState.Ready;
                    readyQueue.Add(p);
                    notArrived.RemoveAt(i);
                }
            }
            // Return process to the ready queue when I/O finishes
            if(ioDevice != null && ioDevice.IoTimeRemaining == 0)
            {
                ioDevice.State = ProcessState.Ready;
                readyQueue.Add(ioDevice);
                ioDevice = null;
            }
            
            // Assign the next waiting process to the I/O device
            if (ioDevice == null && ioQueue.Count > 0)
            {
                ioDevice = ioQueue[0];
                ioQueue.RemoveAt(0);
            }

            if (running != null)
            {
                // Check whether the scheduler requires preemption
                if (_scheduler.ShouldPreempt(running,readyQueue,ticksThisTurn)){
                    running.State = ProcessState.Ready;
                    readyQueue.Add(running);
                    running = null;
            }

            }

            // Select the next process from the ready queue
            if (running == null)
            {
                var next = _scheduler.PickNext(readyQueue);
                
               // Execute one CPU tick for the running process
               if (next != null){
                readyQueue.Remove(next);
                next.State = ProcessState.Running;
                running = next;
                ticksThisTurn = 0;

                if (next.StartTime == -1)
                {
                    next.StartTime = time;
                } 
                
             }
                
            }

            if (running != null)
            {
                GanttChart.Add($"P{running.Pid}");
                
                running.RemainingBurst -= 1;
                running.CpuTimeUsed += 1;
                ticksThisTurn += 1;
            }
            else
            {
                GanttChart.Add("IDLE");
            }
            
            // Track time spent waiting in the ready queue
            foreach(var p in readyQueue)
            {
                p.ReadyQueueTime += 1;
            }   

            // Execute one I/O tick for the process using the I/O device
            if(ioDevice != null)
            {
                ioDevice.TotalIoTime += 1;
                ioDevice.IoTimeRemaining -= 1;
            }   

            // Determine whether the running process terminates
            // or request and I/O operation
            if (running != null)
            {
                if (running.RemainingBurst == 0){
                
                running.CompletionTime = time + 1;
                running.State = ProcessState.Terminated;
                finished.Add(running);
                running = null;
                
            }
            else
            {
                var io = running.GetDueIoRequest();
                if(io != null)
                {
                    running.IoTimeRemaining = io.Duration;
                    running.NextIoIndex += 1;
                    running.State = ProcessState.Waiting;
                    ioQueue.Add(running);
                    running = null;
                }
            }
            
            }
          time += 1;
        }
        

     return finished;
    }

}
