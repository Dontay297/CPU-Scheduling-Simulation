using System.Collections.Generic;

namespace CPUSchedulingSimulation;
// Implements preemptive Priority Scheduling 
// Lower priority values represent critical processes
public class PriorityScheduler : IScheduler
{
    public string Name => "Priority";
    // Selects the highest priority process from the ready queue
    public Process? PickNext(List<Process> readyQueue)
    {
        Process best = null;

        foreach (var p in readyQueue)
        {
            if (best == null || p.Priority < best.Priority)
            {
                best = p;
            }
        }

        return best;
    }
    // Preempts the running process when higher priority
    // process then enters the ready queue again
    public bool ShouldPreempt(Process running, List<Process> readyQueue, int ticksUsedThisTurn)
    {
        foreach (var p in readyQueue)
        {
            if (p.Priority < running.Priority)
            {
                return true;
            }
        }

        return false;
    }
}
