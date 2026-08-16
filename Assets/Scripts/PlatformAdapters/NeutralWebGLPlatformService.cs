#if CHAOS_PLATFORM_NEUTRAL
using ChaosArena.Platform;
using UnityEngine;

namespace ChaosArena.PlatformAdapters
{
    public sealed class NeutralWebGLPlatformService : GamePlatformServiceBase
    {
        public override string ProfileId => "neutral-webgl";
        public override GamePlatformCapabilities Capabilities => default;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Bootstrap()
        {
            var serviceObject = new GameObject(nameof(NeutralWebGLPlatformService));
            serviceObject.AddComponent<NeutralWebGLPlatformService>();
            DontDestroyOnLoad(serviceObject);
        }

        protected override void BeginInitialization() =>
            CompleteInitialization(LocalizationLanguagePolicy.FromSystemLanguage(Application.systemLanguage));
    }
}
#endif
