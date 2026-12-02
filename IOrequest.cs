namespace CPUSchedulingSimulation;

public class IoRequest
{
// CPU time at which the process requests I/O
 public int AtCpuTime {get; set;}

// Duration of the I/O operation
 public int Duration {get; set;}

 public IoRequest(int atCpuTime, int duration)
    {
        AtCpuTime = atCpuTime;
        Duration = duration;
    }


}
