using UnityEngine;

namespace CasablancaBus.Traffic
{
    public enum MoroccanSignType
    {
        Stop_Qif,             // قف / STOP
        SpeedLimit_40,
        SpeedLimit_60,
        SpeedLimit_80,
        Roundabout,
        NoEntry,
        BusStop_Mahatta,      // محطة الحافلة / Arrêt de Bus
        PedestrianCrossing,
        HighwayDirection      // الدار البيضاء - عين الذئاب / Casablanca - Ain Diab
    }

    [CreateAssetMenu(fileName = "MoroccanSign", menuName = "CasablancaBus/Moroccan Road Sign")]
    public class MoroccanSignageData : ScriptableObject
    {
        public MoroccanSignType signType;
        public string frenchLabel;
        public string arabicLabel;
        public float associatedSpeedLimitKmh;
        public Texture2D signTexture;
    }
}
