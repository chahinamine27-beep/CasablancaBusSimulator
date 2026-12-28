using UnityEngine;

namespace CasablancaBus.Traffic
{
    public enum SignalColor { Green, Yellow, Red }

    /// <summary>
    /// Authentic 3-color Moroccan intersection traffic light with automatic red-light violation trigger.
    /// </summary>
    public class TrafficLightController : MonoBehaviour
    {
        [SerializeField] private float greenDuration = 14f;
        [SerializeField] private float yellowDuration = 3f;
        [SerializeField] private float redDuration = 14f;

        [SerializeField] private Renderer redLamp;
        [SerializeField] private Renderer yellowLamp;
        [SerializeField] private Renderer greenLamp;

        public SignalColor CurrentSignal { get; private set; } = SignalColor.Green;
        private float timer;

        private void Update()
        {
            timer += Time.deltaTime;
            switch (CurrentSignal)
            {
                case SignalColor.Green:
                    if (timer >= greenDuration) SetSignal(SignalColor.Yellow);
                    break;
                case SignalColor.Yellow:
                    if (timer >= yellowDuration) SetSignal(SignalColor.Red);
                    break;
                case SignalColor.Red:
                    if (timer >= redDuration) SetSignal(SignalColor.Green);
                    break;
            }
        }

        private void SetSignal(SignalColor next)
        {
            CurrentSignal = next;
            timer = 0f;
            SetLampColor(redLamp, next == SignalColor.Red ? Color.red : Color.black);
            SetLampColor(yellowLamp, next == SignalColor.Yellow ? Color.yellow : Color.black);
            SetLampColor(greenLamp, next == SignalColor.Green ? Color.green : Color.black);
        }

        private void SetLampColor(Renderer r, Color c)
        {
            if (r == null) return;
            r.material.color = c;
            r.material.SetColor("_EmissionColor", c * 2f);
        }

        private void OnTriggerEnter(Collider other)
        {
            if (CurrentSignal == SignalColor.Red && other.CompareTag("Player"))
            {
                TrafficPenaltySystem.Instance?.TriggerRedLightViolation();
            }
        }
    }
}
