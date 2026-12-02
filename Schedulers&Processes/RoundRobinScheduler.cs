using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using Microsoft.VisualBasic;

namespace CPUSchedulingSimulation;
// Implement Round Robin scheduling using a fixed time quantum
public class RoundRobinScheduler : IScheduler
{
    public string Name => "Round Robin";
    // Max CPU time a process can use before being preempted 
    private readonly int _quantum;

    public RoundRobinScheduler(int quantum)
    {
        _quantum = quantum;
    }
    // Picks the next process from the start of the ready queue
    public Process? PickNext(List<Process> readyQueue)
    {

        if (readyQueue.Count == 0)
        {
            return null;
        }

        return readyQueue[0];
    }
    // Preempt the running process once it reaches its time limit
    public bool ShouldPreempt(Process running, List<Process> readyQueue, int ticksUsedThisTurn)
    {
        
        return ticksUsedThisTurn >= _quantum;
    }







}
