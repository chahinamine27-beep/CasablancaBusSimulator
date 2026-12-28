using System.Collections.Generic;
using UnityEngine;

namespace CasablancaBus.World
{
    /// <summary>
    /// Streams Casablanca city blocks (Hassan II Mosque, Ain Diab, Twin Center,
    /// Blvd Mohammed V, Casa-Port) based on player distance to keep RAM usage minimal.
    /// </summary>
    public class ChunkStreamer : MonoBehaviour
    {
        [System.Serializable]
        public class MapChunk
        {
            public string chunkName;
            public Vector3 centerPosition;
            public GameObject chunkRoot;
            public float activateRadius = 260f;
            public float deactivateRadius = 310f;
        }

        [SerializeField] private Transform playerTarget;
        [SerializeField] private float checkInterval = 0.5f;
        [SerializeField] private List<MapChunk> chunks = new List<MapChunk>();

        private float timer;

        private void Update()
        {
            if (playerTarget == null) return;
            timer += Time.deltaTime;
            if (timer < checkInterval) return;
            timer = 0f;

            Vector3 p = playerTarget.position;
            for (int i = 0; i < chunks.Count; i++)
            {
                var c = chunks[i];
                if (c.chunkRoot == null) continue;
                float sqrDist = (c.centerPosition - p).sqrMagnitude;
                bool active = c.chunkRoot.activeSelf;

                if (!active && sqrDist <= c.activateRadius * c.activateRadius)
                    c.chunkRoot.SetActive(true);
                else if (active && sqrDist >= c.deactivateRadius * c.deactivateRadius)
                    c.chunkRoot.SetActive(false);
            }
        }
    }
}
