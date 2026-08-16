using System;
using NUnit.Framework;

namespace ChaosArena.Platform.Tests
{
    public sealed class GamePlatformFacadeTests
    {
        [Test]
        public void FacadeForwardsLateSafeLanguageAndNaturalBreakAd()
        {
            var fake = new FakePlatform { IsReady = true, LanguageCode = "tr" };
            GamePlatform.Install(fake);
            string observed = null;
            Action<string> listener = language => observed = language;
            GamePlatform.LanguageReady += listener;

            var continued = false;
            Assert.That(GamePlatform.RequestInterstitialBefore(
                PlatformAdBreak.RunEnd,
                () => continued = true), Is.True);

            Assert.That(observed, Is.EqualTo("tr"));
            Assert.That(fake.LastBreak, Is.EqualTo(PlatformAdBreak.RunEnd));
            Assert.That(continued, Is.True);

            GamePlatform.LanguageReady -= listener;
            GamePlatform.Uninstall(fake);
        }

        [Test]
        public void FallbackFailsOpenWhenNoAdapterIsInstalled()
        {
            var continued = false;
            Assert.That(GamePlatform.RequestInterstitialBefore(
                PlatformAdBreak.RunEnd,
                () => continued = true), Is.True);
            Assert.That(continued, Is.True);
        }

        private sealed class FakePlatform : IGamePlatform
        {
            public string ProfileId => "fake";
            public GamePlatformCapabilities Capabilities => default;
            public bool IsReady { get; set; }
            public string LanguageCode { get; set; } = "en";
            public bool IsTouchDevice => false;
            public bool IsTouchDeviceKnown => true;
            public PlatformAdBreak LastBreak { get; private set; }
            public event Action<string> LanguageReady;
            public event Action<bool> TouchDeviceReady;
            public void NotifyMainMenuInteractive() { }
            public void SetGameplayIntent(bool active) { }
            public void SetLocalPause(bool paused) { }
            public bool RequestInterstitialBefore(PlatformAdBreak adBreak, Action continuation)
            {
                LastBreak = adBreak;
                continuation();
                return true;
            }
            public bool CancelPendingInterstitialRequest() => false;
        }
    }
}
