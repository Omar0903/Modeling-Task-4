using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public class SystemSimulation
    {
        private List<Distribution> thinkTimes;
        private List<Distribution> serviceTimes;
        private Random rand;

        // --------------------- LCG VARIABLES (Optional) ---------------------
        private int x = 27;     // Seed X0
        private const int a = 17;
        private const int c = 43;
        private const int m = 100;
        private int NextLCG()
        {
            x = (a * x + c) % m;
            return x + 1;
        }
        // -------------------------------------------------------------------

        public Queue<Job> JobsQueue { get; set; }
        public int CpuIdleTime { get;  set; } = 0;

        public SystemSimulation(List<Distribution> thinkTimes, List<Distribution> serviceTimes)
        {
            this.thinkTimes = thinkTimes;
            this.serviceTimes = serviceTimes;
            this.JobsQueue = new Queue<Job>();
            this.rand = new Random();
        }

        public void GenerateJobs(int numberOfJobs)
        {
            JobsQueue.Clear();
            List<Job> jobsList = new List<Job>();

            for (int i = 1; i <= numberOfJobs; i++)
            {
                Job job = new Job();
                job.Id = i;

                int serviceRandom = rand.Next(1, 101);
                job.ServiceTime = GetValueFromDistribution(serviceRandom, serviceTimes);

                int thinkingRandom = rand.Next(1, 101);
                job.ThinkingTime = GetValueFromDistribution(thinkingRandom, thinkTimes);

                jobsList.Add(job);
            }

            // Sort by thinking time
            jobsList.Sort((x, y) => x.ThinkingTime.CompareTo(y.ThinkingTime));

            foreach (var job in jobsList)
            {
                JobsQueue.Enqueue(job);
            }
        }

        private int GetValueFromDistribution(int randomNumber, List<Distribution> list)
        {
            foreach (var dist in list)
            {
                if (randomNumber >= dist.MinRange && randomNumber <= dist.MaxRange)
                    return dist.Value;
            }
            return 0;
        }

        public void RunRoundRobin(int quantum)
        {
            Queue<Job> cpuQueue = new Queue<Job>(JobsQueue);
            Queue<Job> finishedJobs = new Queue<Job>();

            int currentTime = 0;

            while (cpuQueue.Count > 0)
            {
                Job job = cpuQueue.Dequeue();

                if (currentTime < job.ThinkingTime)
                {
                    CpuIdleTime += job.ThinkingTime - currentTime;
                    currentTime = job.ThinkingTime;
                }

                if (job.FirstStartTime == -1)
                {
                    job.FirstStartTime = currentTime;
                }

                if (job.RemainingTime == 0)
                {
                    job.RemainingTime = job.ServiceTime;
                    job.StartTime = currentTime;
                }

                if (job.RemainingTime > quantum)
                {
                    job.RemainingTime -= quantum;
                    currentTime += quantum;
                    cpuQueue.Enqueue(job);
                }
                else
                {
                    int serviceUsed = job.RemainingTime;
                    currentTime += serviceUsed;

                    CpuIdleTime += (quantum - serviceUsed);  

                    job.EndTime = currentTime;
                    job.RemainingTime = 0;

                    finishedJobs.Enqueue(job);
                }

            }

            JobsQueue = finishedJobs;
        }





        public double AverageResponseTime
        {
            get
            {
                //if (JobsQueue == null || JobsQueue.Count == 0)
                //    return 0;
                double totalResponse = 0;
                foreach (var job in JobsQueue)
                {
                    totalResponse += job.ResponseTime;
                }
                return totalResponse / JobsQueue.Count;
            }
        }
        public double AveragWaitingTime
        {
            get
            {
                //if (JobsQueue == null || JobsQueue.Count == 0)
                //    return 0;
                double totalWait = 0;
                foreach (var job in JobsQueue)
                {
                    totalWait += job.WaitingTime;
                }
                return totalWait / JobsQueue.Count;
            }
        }

        public double Utilization
        {
            get
            {
                //if (JobsQueue == null || JobsQueue.Count == 0)
                //    return 0;

                int finishTime = 0;
                foreach (var job in JobsQueue)
                    if (job.EndTime > finishTime)
                        finishTime = job.EndTime;

                return (double)(finishTime - CpuIdleTime) / finishTime;
            }
        }


        public void FillGrid(DataGridView grid)
        {
            grid.Rows.Clear();
            grid.Columns.Clear();
            grid.Columns.Add("Id", "ID");
            grid.Columns.Add("Think", "Thinking Time");
            grid.Columns.Add("Service", "Service Time");
            grid.Columns.Add("Start", "Start Time");
            grid.Columns.Add("End", "End Time");
            grid.Columns.Add("Response", "Response Time");
            grid.Columns.Add("Waiting", "Waiting Time");


            foreach (var job in JobsQueue)
            {
                grid.Rows.Add(
                    job.Id,
                    job.ThinkingTime,
                    job.ServiceTime,
                    job.StartTime,
                    job.EndTime,
                    job.ResponseTime,
                    job.WaitingTime
                );
            }
        }
    }
}