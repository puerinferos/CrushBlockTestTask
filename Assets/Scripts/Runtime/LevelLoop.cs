using System;
using System.Collections.Generic;
using SO;
using UnityEngine;

namespace Runtime
{
    public sealed class LevelLoop
    {
        private readonly List<LevelDefinition> levels;
        private readonly int randomStartIndex;

        public LevelDefinition CurrentLevel => levels[CurrentIndex];
        public int CurrentIndex { get; private set; }

        public LevelLoop(
            IReadOnlyList<LevelDefinition> levels,
            int randomStartIndex)
        {
            if (levels == null)
                throw new ArgumentNullException(nameof(levels));

            this.levels = new List<LevelDefinition>();

            foreach (LevelDefinition level in levels)
            {
                if (level != null)
                    this.levels.Add(level);
            }

            if (this.levels.Count == 0)
            {
                throw new ArgumentException(
                    "At least one level is required.",
                    nameof(levels));
            }

            this.randomStartIndex = Mathf.Clamp(
                randomStartIndex,
                0,
                this.levels.Count - 1);
        }

        public void MoveNext()
        {
            if (CurrentIndex < levels.Count - 1)
            {
                CurrentIndex++;
                return;
            }

            CurrentIndex = UnityEngine.Random.Range(
                randomStartIndex,
                levels.Count);
        }
    }
}
