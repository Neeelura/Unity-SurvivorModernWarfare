using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace HotUpdate
{
    public static class Entry
    {
        private readonly struct MetadataProbeValue
        {
            public readonly int Value;

            public MetadataProbeValue(int value)
            {
                Value = value;
            }
        }

        public static void Run()
        {
            Boot.Instance.BeforeSceneLoad = () => UIManager.Instance.CloseAllPanels();

            var values = new List<MetadataProbeValue>
            {
                new MetadataProbeValue(10),
                new MetadataProbeValue(20),
                new MetadataProbeValue(30)
            };

            int sum = values
                .Where(item => item.Value >= 20)
                .Sum(item => item.Value);

            Debug.Log($"[HotUpdate] AOT metadata probe passed, sum={sum}");
        }
    }
}