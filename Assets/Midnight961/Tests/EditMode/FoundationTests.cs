using System;
using Midnight961.Editor;
using Midnight961.Flow;
using Midnight961.Rules;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Midnight961.EditMode
{
    public sealed class FoundationTests
    {
        [Test]
        public void ProjectHasItsRuntimeDependencies() => Foundation.Validate();

        [TestCase(0, 30)]
        [TestCase(1, 60)]
        public void DisplayTargetDoesNotChangePhysics(int tier, int expected)
        {
            var state = new LaunchSession(tier);
            Assert.That(state.TargetFps, Is.EqualTo(expected));
            Assert.That(MobileBudget.StepSeconds, Is.EqualTo(1.0 / 60).Within(0.000001));
            Assert.That(QualitySettings.names[tier], Is.EqualTo($"Coast {expected}"));
        }

        [TestCase(-1)]
        [TestCase(2)]
        public void UnknownTierIsRejected(int index) =>
            Assert.Throws<ArgumentOutOfRangeException>(() => new LaunchSession(index));

        [Test]
        public void DiagnosticsOnlyObserveActiveTouches()
        {
            var session = new LaunchSession(1);
            session.ObserveTouches(5);
            Assert.That(session.PeakTouches, Is.Zero);
            session.ToggleDiagnostics();
            session.ObserveTouches(3);
            session.ObserveTouches(1);
            session.SetSuspended(true);
            session.ObserveTouches(4);
            session.ToggleDiagnostics();
            Assert.That(session.PeakTouches, Is.EqualTo(3));
            Assert.That(session.DiagnosticsOpen, Is.True);
        }

        [Test]
        public void ResumeIsCountedOncePerSuspension()
        {
            var state = new LaunchSession(0);
            state.SetSuspended(false);
            Assert.That(state.Resumes, Is.Zero);
            state.SetSuspended(true);
            state.SetSuspended(true);
            state.SetSuspended(false);
            state.SetSuspended(false);
            Assert.That(state.Resumes, Is.EqualTo(1));
        }

        [Test]
        public void BothPlatformsUseTheTestIdentifierAndIl2Cpp()
        {
            foreach (var target in new[] { UnityEditor.Build.NamedBuildTarget.Android, UnityEditor.Build.NamedBuildTarget.iOS })
            {
                Assert.That(PlayerSettings.GetApplicationIdentifier(target), Is.EqualTo("com.midnight961.foundation"));
                Assert.That(PlayerSettings.GetScriptingBackend(target), Is.EqualTo(ScriptingImplementation.IL2CPP));
            }
        }
    }
}
