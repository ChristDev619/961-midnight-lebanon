using System;
using Midnight961.Rules;

namespace Midnight961.Flow
{
    // This session is transient. It never writes to a player's profile.
    public sealed class LaunchSession
    {
        public int TargetFps { get; }
        public bool DiagnosticsOpen { get; private set; }
        public bool Suspended { get; private set; }
        public int PeakTouches { get; private set; }
        public int Resumes { get; private set; }

        public LaunchSession(int tier) => TargetFps = MobileBudget.FrameCap(tier);

        public void ToggleDiagnostics()
        {
            if (!Suspended) DiagnosticsOpen = !DiagnosticsOpen;
        }

        public void ObserveTouches(int count)
        {
            if (!Suspended && DiagnosticsOpen) PeakTouches = Math.Max(count, PeakTouches);
        }

        public void SetSuspended(bool suspended)
        {
            if (Suspended && !suspended) Resumes++;
            Suspended = suspended;
        }
    }
}
