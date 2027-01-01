using Midnight961.Rules;
using UnityEngine;

namespace Midnight961.Simulation
{
    public static class SimulationClock
    {
        public static void Configure()
        {
            // Preserve the same simulation step when the display target changes.
            Time.fixedDeltaTime = MobileBudget.StepSeconds;
        }
    }
}
