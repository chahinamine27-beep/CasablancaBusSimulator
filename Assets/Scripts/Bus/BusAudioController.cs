using UnityEngine;

namespace CasablancaBus.Bus
{
    /// <summary>
    /// Handles diesel engine RPM pitch modulation and pneumatic door/air-brake SFX.
    /// </summary>
    public class BusAudioController : MonoBehaviour
    {
        [SerializeField] private BusController bus;
        [SerializeField] private AudioSource engineLoopSource;
        [SerializeField] private AudioSource oneShotSource;
        [SerializeField] private AudioClip pneumaticDoorClip;
        [SerializeField] private AudioClip airBrakeClip;
        [SerializeField] private AudioClip radarFlashClip;

        private void Update()
        {
            if (bus == null || engineLoopSource == null) return;

            if (bus.EngineRunning && !engineLoopSource.isPlaying)
                engineLoopSource.Play();
            else if (!bus.EngineRunning && engineLoopSource.isPlaying)
                engineLoopSource.Stop();

            if (bus.EngineRunning)
            {
                float rpmNorm = Mathf.Clamp01((bus.EngineRPM - 650f) / 1950f);
                engineLoopSource.pitch = Mathf.Lerp(0.75f, 1.85f, rpmNorm);
                engineLoopSource.volume = Mathf.Lerp(0.35f, 0.85f, rpmNorm);
            }
        }

        public void PlayDoorPneumatic() => PlayClip(pneumaticDoorClip);
        public void PlayAirBrake() => PlayClip(airBrakeClip);
        public void PlayRadarFlash() => PlayClip(radarFlashClip);

        private void PlayClip(AudioClip clip)
        {
            if (oneShotSource != null && clip != null) oneShotSource.PlayOneShot(clip);
        }
    }
}
