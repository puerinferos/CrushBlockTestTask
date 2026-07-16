using System.Collections.Generic;
using Definitions;
using DG.Tweening;
using Runtime;
using SO;
using UnityEngine;

namespace Presentation.Board
{
    public sealed class BoardView : MonoBehaviour
    {
        [SerializeField]
        private BlockView blockPrefab;

        [SerializeField]
        private ColorPaletteDefinition palette;

        [Header("Layout")]
        [SerializeField]
        private float columnSpacing = 1f;

        [SerializeField]
        private float positionSpacing = 0.8f;

        [SerializeField]
        private float layerSpacing = 0.2f;
        
        [Header("Auto Scale")]
        [Min(0f)]
        [SerializeField]
        private float maxLayoutLength = 0f;

        private readonly Dictionary<BlockAddress, BlockView>
            blockViews = new();
        
        private Vector3 defaultLocalScale;
        private bool hasDefaultLocalScale;

        private void Awake()
        {
            CacheDefaultScale();
        }

        public void Build(LevelDefinition definition)
        {
            CacheDefaultScale();
            Clear();

            int columnCount = definition.BlockColumns.Count;
            float horizontalCenter = (columnCount - 1) * 0.5f;

            for (int columnIndex = 0;
                 columnIndex < columnCount;
                 columnIndex++)
            {
                BlockColumnDefinition column =
                    definition.BlockColumns[columnIndex];

                for (int positionIndex = 0;
                     positionIndex <
                     column.BlocksFrontToBack.Count;
                     positionIndex++)
                {
                    BlockStackDefinition stack =
                        column.BlocksFrontToBack[positionIndex];

                    CreateStack(
                        stack,
                        columnIndex,
                        positionIndex,
                        horizontalCenter);
                }
            }
            
            ApplyAutoScale(definition);
        }

        public BlockView GetBlockView(BlockAddress address)
        {
            if (!blockViews.TryGetValue(
                    address,
                    out BlockView blockView))
            {
                throw new KeyNotFoundException(
                    $"Block view not found for {address}.");
            }

            return blockView;
        }
        
        public void DestroyBlock(BlockAddress address)
        {
            if (!blockViews.Remove(
                    address,
                    out BlockView view))
            {
                throw new KeyNotFoundException(
                    $"Block view not found for {address}.");
            }

            view.DestroyView();
        }
        
        public Tween CollapseColumn(
            int columnIndex,
            float duration)
        {
            Sequence sequence = duration > 0f
                ? DOTween.Sequence()
                : null;

            Vector3 movement = new Vector3(0f, 0f, -positionSpacing);

            foreach (KeyValuePair<BlockAddress, BlockView> pair in blockViews)
            {
                if (pair.Key.ColumnIndex != columnIndex || pair.Value == null)
                    continue;

                Transform blockTransform = pair.Value.transform;
                Vector3 targetPosition =
                    blockTransform.localPosition + movement;

                if (sequence == null)
                {
                    blockTransform.localPosition = targetPosition;
                    continue;
                }

                sequence.Join(
                    blockTransform
                        .DOLocalMove(targetPosition, duration)
                        .SetEase(Ease.InOutSine));
            }

            return sequence;
        }

        private void CreateStack(
            BlockStackDefinition stack,
            int columnIndex,
            int positionIndex,
            float horizontalCenter)
        {
            int layerCount = stack.LayersTopToBottom.Count;

            for (int layerIndex = 0;
                 layerIndex < layerCount;
                 layerIndex++)
            {
                var address = new BlockAddress(
                    columnIndex,
                    positionIndex,
                    layerIndex);

                BlockColor color =
                    stack.LayersTopToBottom[layerIndex];

                BlockView view = Instantiate(
                    blockPrefab,
                    transform);

                view.name =
                    $"Block_C{columnIndex}" +
                    $"_P{positionIndex}" +
                    $"_L{layerIndex}_{color}";

                float x =
                    (columnIndex - horizontalCenter) *
                    columnSpacing;

                float y =
                    (layerCount - 1 - layerIndex) *
                    layerSpacing;

                float z =
                    positionIndex * positionSpacing;

                view.transform.localPosition =
                    new Vector3(x, y, z);

                view.Initialize(
                    address,
                    palette.GetMaterial(color));

                blockViews.Add(address, view);
            }
        }

        private void Clear()
        {
            blockViews.Clear();
            transform.localScale = defaultLocalScale;

            for (int index = transform.childCount - 1;
                 index >= 0;
                 index--)
            {
                Destroy(transform.GetChild(index).gameObject);
            }
        }

        private void ApplyAutoScale(LevelDefinition definition)
        {
            if (maxLayoutLength <= 0f)
                return;

            float layoutLength = GetMaxLayoutLength(definition);
            if (layoutLength <= maxLayoutLength)
                return;

            float scale = maxLayoutLength / layoutLength;
            transform.localScale = defaultLocalScale * scale;
        }

        private float GetMaxLayoutLength(LevelDefinition definition)
        {
            int columnCount = definition.BlockColumns.Count;
            int maxPositionCount = 0;

            for (int columnIndex = 0;
                 columnIndex < columnCount;
                 columnIndex++)
            {
                BlockColumnDefinition column =
                    definition.BlockColumns[columnIndex];

                if (column == null)
                    continue;

                maxPositionCount = Mathf.Max(
                    maxPositionCount,
                    column.BlocksFrontToBack.Count);
            }

            float horizontalLength =
                Mathf.Max(0, columnCount - 1) * columnSpacing;

            float depthLength =
                Mathf.Max(0, maxPositionCount - 1) * positionSpacing;

            return Mathf.Max(horizontalLength, depthLength);
        }

        private void CacheDefaultScale()
        {
            if (hasDefaultLocalScale)
                return;

            defaultLocalScale = transform.localScale;
            hasDefaultLocalScale = true;
        }
    }
}

