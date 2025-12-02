using System;
using System.Collections.Generic;

namespace WindowsFormsApp1
{
    public class Distribution
    {
        public int Value { get; set; }
        public decimal Probability { get; set; }
        public decimal CummProbability { get; set; }
        public int MinRange { get; set; }
        public int MaxRange { get; set; }

        public Distribution()
        {
        }

        public Distribution(int value, decimal probability)
        {
            Value = value;
            Probability = probability;
        }

        public static void CalculateRanges(List<Distribution> list)
        {
            decimal cumulative = 0;
            foreach (var dist in list)
            {
                cumulative += dist.Probability;
                dist.CummProbability = cumulative;
                dist.MinRange = (int)((cumulative - dist.Probability) * 100) + 1;
                dist.MaxRange = (int)(cumulative * 100);
            }
        }
    }
}
