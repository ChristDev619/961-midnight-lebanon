using System.Collections;
using Midnight961.Bootstrap;
using Midnight961.Presentation;
using Midnight961.Rules;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace Midnight961.PlayMode
{
    public sealed class BootTests
    {
        private GameBoot boot;

        [UnitySetUp]
        public IEnumerator Load()
        {
            yield return SceneManager.LoadSceneAsync("Boot", LoadSceneMode.Single);
            yield return null;
            boot = Object.FindFirstObjectByType<GameBoot>();
            Assert.That(boot, Is.Not.Null);
        }

        [UnityTest]
        public IEnumerator BootCreatesOneCameraAndUsableCanvas()
        {
            yield return null;
            Assert.That(Camera.main, Is.EqualTo(boot.GetComponent<Camera>()));
            Assert.That(boot.Backdrop.width, Is.GreaterThan(1000));
            Assert.That(Object.FindFirstObjectByType<RawImage>().texture, Is.SameAs(boot.Backdrop));
            Assert.That(GraphicsSettings.currentRenderPipeline, Is.Not.Null);
            Assert.That(Time.fixedDeltaTime, Is.EqualTo(MobileBudget.StepSeconds).Within(0.000001f));
            Assert.That(Application.targetFrameRate, Is.EqualTo(boot.Session.TargetFps));
            Assert.That(Object.FindObjectsByType<EventSystem>(FindObjectsSortMode.None), Has.Length.EqualTo(1));
        }

        [UnityTest]
        public IEnumerator DeviceCheckOpensAndCloses()
        {
            var view = boot.GetComponent<LaunchView>();
            Assert.That(view.CheckButton.IsInteractable(), Is.True);
            Assert.That(boot.Session.DiagnosticsOpen, Is.False);
            view.CheckButton.onClick.Invoke();
            yield return null;
            Assert.That(boot.Session.DiagnosticsOpen, Is.True);
            view.CheckButton.onClick.Invoke();
            Assert.That(boot.Session.DiagnosticsOpen, Is.False);
        }

        [UnityTest]
        public IEnumerator OverlappingInterruptionsDoNotDoubleCount()
        {
            int before = boot.Session.Resumes;
            boot.SendMessage("OnApplicationFocus", false);
            boot.SendMessage("OnApplicationPause", true);
            boot.SendMessage("OnApplicationFocus", true);
            Assert.That(boot.Session.Suspended, Is.True);
            boot.SendMessage("OnApplicationPause", false);
            yield return null;
            Assert.That(boot.Session.Suspended, Is.False);
            Assert.That(boot.Session.Resumes, Is.EqualTo(before + 1));
        }
    }
}
