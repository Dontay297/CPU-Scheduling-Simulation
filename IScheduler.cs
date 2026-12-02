using System.Collections.Generic;
namespace CPUSchedulingSimulation;

// Interface implemented by all algorithms 
public interface IScheduler
{
    // Display scheduler name
    string Name {get;}
    
    // Selects the next process from the ready queue
    Process? PickNext(List<Process> readyQueue);
    
    // Determine whether the current process needs to be preempted 
    bool ShouldPreempt(Process running, List<Process> readyQueue, int ticksUsedThisTurn);
    
}
