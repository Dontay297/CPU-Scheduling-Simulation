using System.Collections.Generic;

namespace CPUSchedulingSimulation;

public enum ProcessState {New, Ready, Running, Waiting, Terminated}

public class Process{
//Input//
// Process attributes provided as simulation inputs
public int Pid {get; set;}
public int ArrivalTime {get; set;}
public int BurstTime {get; set;}
public int Priority {get; set;}

// List of I/O requests associated with the process
public List<IoRequest> IoRequests {get; set;} = new();

//Runtime State//
// Runtime state maintained by the engine 
public ProcessState State {get; set;} = ProcessState.New;
public int RemainingBurst {get; set;}
public int CpuTimeUsed {get; set;}
public int NextIoIndex {get; set;}
public int IoTimeRemaining {get; set;}

//Metrics//
// Performance metrics collected during execution 
public int StartTime {get; set;}
public int CompletionTime {get; set;}
public int ReadyQueueTime {get; set;}
public int TotalIoTime {get; set;}
public int TurnaroundTime => CompletionTime - ArrivalTime;
public int WaitingTime => TurnaroundTime - BurstTime;

// Creates a process and optionally adds I/O
public Process(
    int pid,
    int arrival,
    int burst,
    int priority,
    int ioStart = -1,
    int ioDuration = 0)
{
    Pid = pid;
    ArrivalTime = arrival;
    BurstTime = burst;
    RemainingBurst = burst;
    Priority = priority;

    if (ioStart >= 0)
    {
        IoRequests.Add(
            new IoRequest(ioStart, ioDuration));
    }
}

// Returns the next I/O request when it becomes due
public IoRequest GetDueIoRequest()
{
    if(NextIoIndex < IoRequests.Count && CpuTimeUsed == IoRequests[NextIoIndex].AtCpuTime)
        {
         return IoRequests[NextIoIndex];
        }
    return null;
}

// Creates a copy of the process for the simulation to run
public Process Clone()
{
    var copy = new Process(Pid, ArrivalTime, BurstTime, Priority);
    foreach (var io in IoRequests)
        {
            copy.IoRequests.Add(new IoRequest(io.AtCpuTime, io.Duration));
        }
    return copy;
}

}
