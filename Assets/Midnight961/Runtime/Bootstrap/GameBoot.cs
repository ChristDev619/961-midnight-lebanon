using Midnight961.Flow;
using Midnight961.Infrastructure;
using Midnight961.Presentation;
using Midnight961.Simulation;
using UnityEngine;

namespace Midnight961.Bootstrap
{
    [DisallowMultipleComponent, RequireComponent(typeof(Camera))]
    public sealed class GameBoot : MonoBehaviour
    {
        [SerializeField] private Texture2D backdrop;
        private PlayerLifecycle lifecycle;
        private int previousCap;

        public Texture2D Backdrop => backdrop;
        public LaunchSession Session { get; private set; }

        private void Awake()
        {
            if (!backdrop) throw new MissingReferenceException("Boot needs its Jounieh background.");
            previousCap = Application.targetFrameRate;
            Session = new LaunchSession(QualitySettings.GetQualityLevel());
            lifecycle = new PlayerLifecycle(Session);
            SimulationClock.Configure();
            gameObject.AddComponent<LaunchView>().Initialize(Session, backdrop);
        }

        private void OnApplicationFocus(bool focused) => lifecycle?.FocusChanged(focused);
        private void OnApplicationPause(bool paused) => lifecycle?.PauseChanged(paused);
        private void OnDestroy()
        {
            if (lifecycle != null) Application.targetFrameRate = previousCap;
        }
    }
}
