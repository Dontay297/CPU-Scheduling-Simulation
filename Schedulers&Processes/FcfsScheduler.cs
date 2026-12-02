using System.Collections.Generic;

namespace CPUSchedulingSimulation;
// Implement FCFS scheduling
// Processes are selected based on arrival time
public class FcfsScheduler : IScheduler
{
    public string Name => "FCFS";
    // Picks the process that arrived first 
    // if arrival times are equal, the lower PID is chosen
    public Process PickNext(List<Process> readyQueue)
    {
       Process best = null;
       foreach (var p in readyQueue)
        {
            if(best == null || p.ArrivalTime < best.ArrivalTime || (p.ArrivalTime == best.ArrivalTime && p.Pid < best.Pid))
            {
                best = p;
            }
        }
        return best;
        
    }
    // checks if current process should be preempted 
    // supports the I/O preemption

    public bool ShouldPreempt(Process running, List<Process> readyQueue, int ticksUsedThisTurn)
    {
        foreach(var p in readyQueue)
        {
            if(p.ArrivalTime < running.ArrivalTime) return true;
        }
        return false;
    }







}
