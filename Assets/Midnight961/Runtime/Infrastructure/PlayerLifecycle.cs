using Midnight961.Flow;
using UnityEngine;

namespace Midnight961.Infrastructure
{
    public sealed class PlayerLifecycle
    {
        private readonly LaunchSession session;
        private bool paused;
        private bool focused = true;

        public PlayerLifecycle(LaunchSession session)
        {
            this.session = session;
            Apply();
        }

        public void FocusChanged(bool value) { focused = value; Apply(); }
        public void PauseChanged(bool value) { paused = value; Apply(); }

        private void Apply()
        {
            // Mobile platforms can deliver both events for one interruption, in either order.
            session.SetSuspended(paused || !focused);
            if (!session.Suspended) Application.targetFrameRate = session.TargetFps;
        }
    }
}
