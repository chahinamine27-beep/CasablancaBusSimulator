using UnityEngine;

namespace CasablancaBus.World
{
    /// <summary>
    /// Configures aggressive 3-tier LODs for Casablanca palm and ficus trees:
    /// LOD0: Low-poly trunk + alpha-tested frond cards
    /// LOD1: Simplified trunk + reduced cards
    /// LOD2: Cross-billboard imposter
    /// Culled beyond threshold for smooth mobile framerate.
    /// </summary>
    [RequireComponent(typeof(LODGroup))]
    public class FoliageLODSetup : MonoBehaviour
    {
        [SerializeField] private Renderer[] lod0Renderers;
        [SerializeField] private Renderer[] lod1Renderers;
        [SerializeField] private Renderer[] lod2BillboardRenderers;

        public void ApplyMobileLODs()
        {
            var group = GetComponent<LODGroup>();
            var lods = new LOD[3];
            lods[0] = new LOD(0.35f, lod0Renderers);
            lods[1] = new LOD(0.14f, lod1Renderers);
            lods[2] = new LOD(0.04f, lod2BillboardRenderers);
            group.SetLODs(lods);
            group.RecalculateBounds();
        }
    }
}
