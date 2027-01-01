using System;

namespace Midnight961.Rules
{
    public static class MobileBudget
    {
        public const int PhysicsHz = 60;
        public const float StepSeconds = 1f / PhysicsHz;

        public static int FrameCap(int tier) => tier switch
        {
            0 => 30,
            1 => 60,
            _ => throw new ArgumentOutOfRangeException(nameof(tier))
        };
    }
}
