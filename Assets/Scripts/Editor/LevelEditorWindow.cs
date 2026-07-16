using System;
using System.Collections.Generic;
using Definitions;
using SO;
using UnityEditor;
using UnityEngine;

namespace ColorBlockCrush.Editor
{
    public sealed class LevelEditorWindow : EditorWindow
    {
        private const int MinBlockColumns = 1;
        private const int MaxBlockColumns = 12;
        private const int MinShooterColumns = 1;
        private const int MaxShooterColumns = 8;
        private const int MinLayers = 1;
        private const int MaxLayers = 6;
        private const int MinCharges = 1;
        private const int MaxCharges = 50;
        private const float ColumnCardWidth = 260f;
        private const float ShooterColumnCardWidth = 250f;
        private const float SwatchSize = 18f;

        private static readonly GUIContent MoveLeftContent = new(
            "Move Left",
            "Move this column one slot left.");

        private static readonly GUIContent MoveRightContent = new(
            "Move Right",
            "Move this column one slot right.");

        private static readonly GUIContent MoveForwardContent = new(
            "Move Forward",
            "Move this item closer to the front.");

        private static readonly GUIContent MoveBackwardContent = new(
            "Move Backward",
            "Move this item farther from the front.");

        private static readonly GUIContent MoveUpContent = new(
            "Move Up",
            "Move this layer closer to the top.");

        private static readonly GUIContent MoveDownContent = new(
            "Move Down",
            "Move this layer closer to the bottom.");

        private static readonly GUIContent DuplicateContent = new(
            "Duplicate",
            "Duplicate this item.");

        private static readonly GUIContent DeleteContent = new(
            "Delete",
            "Delete this item.");

        private enum EditorTab
        {
            Board,
            Shooters,
            Validation
        }

        private LevelDefinition level;
        private SerializedObject serializedLevel;

        private SerializedProperty levelNumberProperty;
        private SerializedProperty blockColumnsProperty;
        private SerializedProperty shooterColumnsProperty;

        private int desiredBlockColumnCount = 1;
        private int desiredShooterColumnCount = 1;

        private EditorTab selectedTab;
        private Vector2 scrollPosition;
        private Vector2 boardHorizontalScroll;
        private Vector2 shooterHorizontalScroll;

        [MenuItem("Tools/Color Block Crush/Level Editor")]
        public static void Open()
        {
            var window = GetWindow<LevelEditorWindow>();

            window.titleContent = new GUIContent("Level Editor");
            window.minSize = new Vector2(700f, 500f);
            window.Show();
        }

        private void OnEnable()
        {
            Undo.undoRedoPerformed += OnUndoRedoPerformed;

            if (Selection.activeObject is LevelDefinition selectedLevel)
            {
                Bind(selectedLevel);
            }
        }

        private void OnDisable()
        {
            Undo.undoRedoPerformed -= OnUndoRedoPerformed;
        }

        private void OnSelectionChange()
        {
            if (Selection.activeObject is LevelDefinition selectedLevel)
            {
                Bind(selectedLevel);
                Repaint();
            }
        }

        private void OnGUI()
        {
            DrawToolbar();

            if (level == null)
            {
                DrawNoLevelSelected();
                return;
            }

            serializedLevel.Update();

            DrawLevelHeader();
            DrawTabs();

            EditorGUILayout.Space(6f);

            scrollPosition = EditorGUILayout.BeginScrollView(scrollPosition);

            switch (selectedTab)
            {
                case EditorTab.Board:
                    DrawBoardTab();
                    break;

                case EditorTab.Shooters:
                    DrawShootersTab();
                    break;

                case EditorTab.Validation:
                    DrawValidationTab();
                    break;
            }

            EditorGUILayout.EndScrollView();

            if (serializedLevel.ApplyModifiedProperties())
            {
                EditorUtility.SetDirty(level);
            }
        }

        private void DrawToolbar()
        {
            using (new EditorGUILayout.HorizontalScope(EditorStyles.toolbar))
            {
                LevelDefinition selected =
                    (LevelDefinition)EditorGUILayout.ObjectField(
                        level,
                        typeof(LevelDefinition),
                        false,
                        GUILayout.Width(240f));

                if (selected != level)
                {
                    Bind(selected);
                    GUIUtility.ExitGUI();
                }

                GUILayout.FlexibleSpace();

                if (GUILayout.Button("Create", EditorStyles.toolbarButton))
                {
                    CreateLevel();
                }

                using (new EditorGUI.DisabledScope(level == null))
                {
                    if (GUILayout.Button("Duplicate", EditorStyles.toolbarButton))
                    {
                        DuplicateLevel();
                    }

                    if (GUILayout.Button("Ping", EditorStyles.toolbarButton))
                    {
                        EditorGUIUtility.PingObject(level);
                    }
                }
            }
        }

        private void DrawNoLevelSelected()
        {
            EditorGUILayout.HelpBox(
                "Select a LevelDefinition asset or create a new one.",
                MessageType.Info);

            GUILayout.FlexibleSpace();

            using (new EditorGUILayout.HorizontalScope())
            {
                GUILayout.FlexibleSpace();

                if (GUILayout.Button(
                        "Create Level",
                        GUILayout.Width(160f),
                        GUILayout.Height(32f)))
                {
                    CreateLevel();
                }

                GUILayout.FlexibleSpace();
            }

            GUILayout.FlexibleSpace();
        }

        private void DrawLevelHeader()
        {
            EditorGUILayout.Space(6f);

            using (new EditorGUILayout.VerticalScope(EditorStyles.helpBox))
            {
                EditorGUILayout.PropertyField(
                    levelNumberProperty,
                    new GUIContent("Level Number"));

                EditorGUILayout.LabelField(
                    "Asset",
                    AssetDatabase.GetAssetPath(level));
            }
        }

        private void DrawTabs()
        {
            selectedTab = (EditorTab)GUILayout.Toolbar(
                (int)selectedTab,
                new[] { "Board", "Shooters", "Validation" });
        }

        private void DrawBoardTab()
        {
            EditorGUILayout.LabelField("Block Board", EditorStyles.boldLabel);
            EditorGUILayout.HelpBox(
                "Columns are left-to-right. Positions are top-to-bottom front-to-back. Layers are top-to-bottom.",
                MessageType.None);

            using (new EditorGUILayout.VerticalScope(EditorStyles.helpBox))
            {
                desiredBlockColumnCount = EditorGUILayout.IntSlider(
                    "Desired Block Columns",
                    desiredBlockColumnCount,
                    MinBlockColumns,
                    MaxBlockColumns);

                using (new EditorGUI.DisabledScope(
                           desiredBlockColumnCount == blockColumnsProperty.arraySize))
                {
                    if (GUILayout.Button("Apply Block Column Count"))
                    {
                        ResizeBlockColumns(desiredBlockColumnCount);
                    }
                }
            }

            EditorGUILayout.Space(6f);

            boardHorizontalScroll = EditorGUILayout.BeginScrollView(
                boardHorizontalScroll,
                true,
                false,
                GUILayout.MinHeight(240f));

            using (new EditorGUILayout.HorizontalScope())
            {
                for (int index = 0; index < blockColumnsProperty.arraySize; index++)
                {
                    DrawBlockColumnCard(index);
                }
            }

            EditorGUILayout.EndScrollView();
        }

        private void DrawBlockColumnCard(int columnIndex)
        {
            SerializedProperty column =
                blockColumnsProperty.GetArrayElementAtIndex(columnIndex);

            SerializedProperty blocks =
                column.FindPropertyRelative("blocksFrontToBack");

            using (new EditorGUILayout.VerticalScope(
                       EditorStyles.helpBox,
                       GUILayout.Width(ColumnCardWidth)))
            {
                using (new EditorGUILayout.HorizontalScope())
                {
                    EditorGUILayout.LabelField(
                        $"Column {columnIndex}",
                        EditorStyles.boldLabel);

                    using (new EditorGUI.DisabledScope(columnIndex == 0))
                    {
                        if (GUILayout.Button(MoveLeftContent, GUILayout.Width(72f)))
                        {
                            MoveArrayElement(
                                blockColumnsProperty,
                                columnIndex,
                                columnIndex - 1,
                                "Move Block Column");
                        }
                    }

                    using (new EditorGUI.DisabledScope(
                               columnIndex >= blockColumnsProperty.arraySize - 1))
                    {
                        if (GUILayout.Button(MoveRightContent, GUILayout.Width(78f)))
                        {
                            MoveArrayElement(
                                blockColumnsProperty,
                                columnIndex,
                                columnIndex + 1,
                                "Move Block Column");
                        }
                    }
                }

                EditorGUILayout.LabelField(
                    $"Positions: {blocks.arraySize}",
                    EditorStyles.miniLabel);

                if (GUILayout.Button("Add Position", GUILayout.Height(24f)))
                {
                    AddBlockPosition(blocks);
                }

                if (blocks.arraySize == 0)
                {
                    EditorGUILayout.HelpBox(
                        "Empty column. Add at least one block position.",
                        MessageType.Warning);
                }

                for (int positionIndex = 0;
                     positionIndex < blocks.arraySize;
                     positionIndex++)
                {
                    DrawBlockPositionCard(blocks, positionIndex);
                }
            }
        }

        private void DrawBlockPositionCard(
            SerializedProperty blocks,
            int positionIndex)
        {
            SerializedProperty block = blocks.GetArrayElementAtIndex(positionIndex);
            SerializedProperty layers =
                block.FindPropertyRelative("layersTopToBottom");

            using (new EditorGUILayout.VerticalScope(EditorStyles.helpBox))
            {
                string positionLabel = positionIndex == 0
                    ? "Position 0 - FRONT"
                    : $"Position {positionIndex}";

                EditorGUILayout.LabelField(positionLabel, EditorStyles.boldLabel);

                using (new EditorGUILayout.HorizontalScope())
                {
                    using (new EditorGUI.DisabledScope(positionIndex == 0))
                    {
                        if (GUILayout.Button(MoveForwardContent))
                        {
                            MoveArrayElement(
                                blocks,
                                positionIndex,
                                positionIndex - 1,
                                "Move Block Position");
                        }
                    }

                    using (new EditorGUI.DisabledScope(
                               positionIndex >= blocks.arraySize - 1))
                    {
                        if (GUILayout.Button(MoveBackwardContent))
                        {
                            MoveArrayElement(
                                blocks,
                                positionIndex,
                                positionIndex + 1,
                                "Move Block Position");
                        }
                    }
                }

                using (new EditorGUILayout.HorizontalScope())
                {
                    if (GUILayout.Button(DuplicateContent))
                    {
                        DuplicateArrayElement(
                            blocks,
                            positionIndex,
                            "Duplicate Block Position");
                    }

                    if (GUILayout.Button(DeleteContent))
                    {
                        DeleteArrayElement(
                            blocks,
                            positionIndex,
                            "Delete Block Position");
                    }
                }

                int displayedLayerCount = Mathf.Clamp(
                    layers.arraySize,
                    MinLayers,
                    MaxLayers);

                EditorGUI.BeginChangeCheck();

                int newLayerCount = EditorGUILayout.IntSlider(
                    "Layer Count",
                    displayedLayerCount,
                    MinLayers,
                    MaxLayers);

                if (EditorGUI.EndChangeCheck() &&
                    newLayerCount != layers.arraySize)
                {
                    ResizeLayers(layers, newLayerCount);
                }

                for (int layerIndex = 0;
                     layerIndex < layers.arraySize;
                     layerIndex++)
                {
                    DrawLayerRow(layers, layerIndex);
                }
            }
        }

        private void DrawLayerRow(SerializedProperty layers, int layerIndex)
        {
            SerializedProperty colorProperty =
                layers.GetArrayElementAtIndex(layerIndex);

            using (new EditorGUILayout.HorizontalScope())
            {
                EditorGUILayout.LabelField(
                    GetLayerLabel(layerIndex, layers.arraySize),
                    GUILayout.Width(82f));

                DrawColorSwatch((BlockColor)colorProperty.enumValueIndex);
                EditorGUILayout.PropertyField(
                    colorProperty,
                    GUIContent.none,
                    GUILayout.MinWidth(92f));

                using (new EditorGUI.DisabledScope(layerIndex == 0))
                {
                    if (GUILayout.Button(MoveUpContent, GUILayout.Width(62f)))
                    {
                        MoveArrayElement(
                            layers,
                            layerIndex,
                            layerIndex - 1,
                            "Move Layer Up");
                    }
                }

                using (new EditorGUI.DisabledScope(
                           layerIndex >= layers.arraySize - 1))
                {
                    if (GUILayout.Button(MoveDownContent, GUILayout.Width(72f)))
                    {
                        MoveArrayElement(
                            layers,
                            layerIndex,
                            layerIndex + 1,
                            "Move Layer Down");
                    }
                }
            }
        }

        private void DrawShootersTab()
        {
            EditorGUILayout.LabelField("Shooter Queues", EditorStyles.boldLabel);
            EditorGUILayout.HelpBox(
                "Queue columns are left-to-right. Shooters are top-to-bottom front-to-back; the first shooter is selectable.",
                MessageType.None);

            using (new EditorGUILayout.VerticalScope(EditorStyles.helpBox))
            {
                desiredShooterColumnCount = EditorGUILayout.IntSlider(
                    "Desired Shooter Columns",
                    desiredShooterColumnCount,
                    MinShooterColumns,
                    MaxShooterColumns);

                using (new EditorGUI.DisabledScope(
                           desiredShooterColumnCount == shooterColumnsProperty.arraySize))
                {
                    if (GUILayout.Button("Apply Shooter Column Count"))
                    {
                        ResizeShooterColumns(desiredShooterColumnCount);
                    }
                }
            }

            EditorGUILayout.Space(6f);

            shooterHorizontalScroll = EditorGUILayout.BeginScrollView(
                shooterHorizontalScroll,
                true,
                false,
                GUILayout.MinHeight(240f));

            using (new EditorGUILayout.HorizontalScope())
            {
                for (int index = 0;
                     index < shooterColumnsProperty.arraySize;
                     index++)
                {
                    DrawShooterColumnCard(index);
                }
            }

            EditorGUILayout.EndScrollView();
        }

        private void DrawShooterColumnCard(int columnIndex)
        {
            SerializedProperty column =
                shooterColumnsProperty.GetArrayElementAtIndex(columnIndex);

            SerializedProperty shooters =
                column.FindPropertyRelative("shootersFrontToBack");

            using (new EditorGUILayout.VerticalScope(
                       EditorStyles.helpBox,
                       GUILayout.Width(ShooterColumnCardWidth)))
            {
                using (new EditorGUILayout.HorizontalScope())
                {
                    EditorGUILayout.LabelField(
                        $"Queue {columnIndex}",
                        EditorStyles.boldLabel);

                    using (new EditorGUI.DisabledScope(columnIndex == 0))
                    {
                        if (GUILayout.Button(MoveLeftContent, GUILayout.Width(72f)))
                        {
                            MoveArrayElement(
                                shooterColumnsProperty,
                                columnIndex,
                                columnIndex - 1,
                                "Move Shooter Column");
                        }
                    }

                    using (new EditorGUI.DisabledScope(
                               columnIndex >= shooterColumnsProperty.arraySize - 1))
                    {
                        if (GUILayout.Button(MoveRightContent, GUILayout.Width(78f)))
                        {
                            MoveArrayElement(
                                shooterColumnsProperty,
                                columnIndex,
                                columnIndex + 1,
                                "Move Shooter Column");
                        }
                    }
                }

                EditorGUILayout.LabelField(
                    $"Shooters: {shooters.arraySize}",
                    EditorStyles.miniLabel);

                if (GUILayout.Button("Add Shooter", GUILayout.Height(24f)))
                {
                    AddShooter(shooters);
                }

                if (shooters.arraySize == 0)
                {
                    EditorGUILayout.HelpBox(
                        "Empty queue. Add at least one shooter.",
                        MessageType.Warning);
                }

                for (int shooterIndex = 0;
                     shooterIndex < shooters.arraySize;
                     shooterIndex++)
                {
                    DrawShooterCard(shooters, shooterIndex);
                }
            }
        }

        private void DrawShooterCard(
            SerializedProperty shooters,
            int shooterIndex)
        {
            SerializedProperty shooter =
                shooters.GetArrayElementAtIndex(shooterIndex);

            SerializedProperty colorProperty =
                shooter.FindPropertyRelative("color");

            SerializedProperty chargesProperty =
                shooter.FindPropertyRelative("charges");

            using (new EditorGUILayout.VerticalScope(EditorStyles.helpBox))
            {
                string label = shooterIndex == 0
                    ? "Shooter 0 - FRONT/SELECTABLE"
                    : $"Shooter {shooterIndex}";

                EditorGUILayout.LabelField(label, EditorStyles.boldLabel);

                using (new EditorGUILayout.HorizontalScope())
                {
                    using (new EditorGUI.DisabledScope(shooterIndex == 0))
                    {
                        if (GUILayout.Button(MoveForwardContent))
                        {
                            MoveArrayElement(
                                shooters,
                                shooterIndex,
                                shooterIndex - 1,
                                "Move Shooter Forward");
                        }
                    }

                    using (new EditorGUI.DisabledScope(
                               shooterIndex >= shooters.arraySize - 1))
                    {
                        if (GUILayout.Button(MoveBackwardContent))
                        {
                            MoveArrayElement(
                                shooters,
                                shooterIndex,
                                shooterIndex + 1,
                                "Move Shooter Backward");
                        }
                    }
                }

                using (new EditorGUILayout.HorizontalScope())
                {
                    if (GUILayout.Button(DuplicateContent))
                    {
                        DuplicateArrayElement(
                            shooters,
                            shooterIndex,
                            "Duplicate Shooter");
                    }

                    if (GUILayout.Button(DeleteContent))
                    {
                        DeleteArrayElement(
                            shooters,
                            shooterIndex,
                            "Delete Shooter");
                    }
                }

                using (new EditorGUILayout.HorizontalScope())
                {
                    EditorGUILayout.LabelField("Color", GUILayout.Width(50f));
                    DrawColorSwatch((BlockColor)colorProperty.enumValueIndex);
                    EditorGUILayout.PropertyField(colorProperty, GUIContent.none);
                }

                int displayedCharges = Mathf.Clamp(
                    chargesProperty.intValue,
                    MinCharges,
                    MaxCharges);

                EditorGUI.BeginChangeCheck();

                int newCharges = EditorGUILayout.IntSlider(
                    "Charges",
                    displayedCharges,
                    MinCharges,
                    MaxCharges);

                if (EditorGUI.EndChangeCheck())
                {
                    chargesProperty.intValue = newCharges;
                }
            }
        }

        private void DrawValidationTab()
        {
            ValidationSummary summary = BuildValidationSummary();

            EditorGUILayout.LabelField("Level Validation", EditorStyles.boldLabel);

            MessageType statusType = summary.Errors.Count > 0
                ? MessageType.Error
                : summary.Warnings.Count > 0
                    ? MessageType.Warning
                    : MessageType.Info;

            string status = summary.Errors.Count > 0
                ? "Invalid"
                : summary.Warnings.Count > 0
                    ? "Valid with warnings"
                    : "Valid";

            EditorGUILayout.HelpBox(status, statusType);

            using (new EditorGUILayout.VerticalScope(EditorStyles.helpBox))
            {
                EditorGUILayout.LabelField("Totals", EditorStyles.boldLabel);
                EditorGUILayout.LabelField("Total Blocks", summary.TotalBlocks.ToString());
                EditorGUILayout.LabelField("Total Shooters", summary.TotalShooters.ToString());
            }

            DrawColorCounts("Block Count Per Color", summary.BlocksByColor);
            DrawColorCounts("Total Charges Per Color", summary.ChargesByColor);
            DrawMessages("Errors", summary.Errors, MessageType.Error);
            DrawMessages("Warnings", summary.Warnings, MessageType.Warning);
        }

        private static void DrawColorCounts(
            string title,
            IReadOnlyDictionary<BlockColor, int> counts)
        {
            using (new EditorGUILayout.VerticalScope(EditorStyles.helpBox))
            {
                EditorGUILayout.LabelField(title, EditorStyles.boldLabel);

                foreach (BlockColor color in Enum.GetValues(typeof(BlockColor)))
                {
                    counts.TryGetValue(color, out int count);

                    using (new EditorGUILayout.HorizontalScope())
                    {
                        DrawColorSwatch(color);
                        EditorGUILayout.LabelField(color.ToString(), GUILayout.Width(90f));
                        EditorGUILayout.LabelField(count.ToString());
                    }
                }
            }
        }

        private static void DrawMessages(
            string title,
            IReadOnlyList<string> messages,
            MessageType type)
        {
            using (new EditorGUILayout.VerticalScope(EditorStyles.helpBox))
            {
                EditorGUILayout.LabelField(title, EditorStyles.boldLabel);

                if (messages.Count == 0)
                {
                    EditorGUILayout.LabelField("None");
                    return;
                }

                foreach (string message in messages)
                {
                    EditorGUILayout.HelpBox(message, type);
                }
            }
        }

        private ValidationSummary BuildValidationSummary()
        {
            var summary = new ValidationSummary();

            for (int columnIndex = 0;
                 columnIndex < blockColumnsProperty.arraySize;
                 columnIndex++)
            {
                SerializedProperty column =
                    blockColumnsProperty.GetArrayElementAtIndex(columnIndex);

                SerializedProperty blocks =
                    column.FindPropertyRelative("blocksFrontToBack");

                if (blocks.arraySize == 0)
                {
                    summary.Errors.Add($"Block column {columnIndex} is empty.");
                }

                for (int positionIndex = 0;
                     positionIndex < blocks.arraySize;
                     positionIndex++)
                {
                    SerializedProperty block =
                        blocks.GetArrayElementAtIndex(positionIndex);

                    SerializedProperty layers =
                        block.FindPropertyRelative("layersTopToBottom");

                    if (layers.arraySize == 0)
                    {
                        summary.Errors.Add(
                            $"Block column {columnIndex}, position {positionIndex} has zero layers.");
                    }

                    if (layers.arraySize > 2)
                    {
                        summary.Warnings.Add(
                            $"Block column {columnIndex}, position {positionIndex} uses {layers.arraySize} layers; configured test levels should use no more than two.");
                    }

                    for (int layerIndex = 0;
                         layerIndex < layers.arraySize;
                         layerIndex++)
                    {
                        var color = (BlockColor)layers
                            .GetArrayElementAtIndex(layerIndex)
                            .enumValueIndex;

                        AddCount(summary.BlocksByColor, color, 1);
                        summary.TotalBlocks++;
                    }
                }
            }

            for (int columnIndex = 0;
                 columnIndex < shooterColumnsProperty.arraySize;
                 columnIndex++)
            {
                SerializedProperty column =
                    shooterColumnsProperty.GetArrayElementAtIndex(columnIndex);

                SerializedProperty shooters =
                    column.FindPropertyRelative("shootersFrontToBack");

                if (shooters.arraySize == 0)
                {
                    summary.Errors.Add($"Shooter queue {columnIndex} is empty.");
                }

                for (int shooterIndex = 0;
                     shooterIndex < shooters.arraySize;
                     shooterIndex++)
                {
                    SerializedProperty shooter =
                        shooters.GetArrayElementAtIndex(shooterIndex);

                    SerializedProperty colorProperty =
                        shooter.FindPropertyRelative("color");

                    SerializedProperty chargesProperty =
                        shooter.FindPropertyRelative("charges");

                    var color = (BlockColor)colorProperty.enumValueIndex;
                    int charges = chargesProperty.intValue;

                    if (charges <= 0)
                    {
                        summary.Errors.Add(
                            $"Shooter queue {columnIndex}, shooter {shooterIndex} has zero or negative charges.");
                    }

                    AddCount(summary.ChargesByColor, color, charges);
                    summary.TotalShooters++;
                }
            }

            foreach (BlockColor color in Enum.GetValues(typeof(BlockColor)))
            {
                summary.BlocksByColor.TryGetValue(color, out int blocks);
                summary.ChargesByColor.TryGetValue(color, out int charges);

                if (blocks > 0 && charges < blocks)
                {
                    summary.Warnings.Add(
                        $"{color}: {blocks} blocks but only {charges} charges.");
                }
            }

            return summary;
        }

        private void ResizeBlockColumns(int targetCount)
        {
            if (!ConfirmReduction(
                    "block columns",
                    blockColumnsProperty.arraySize,
                    targetCount))
            {
                desiredBlockColumnCount = blockColumnsProperty.arraySize;
                return;
            }

            Undo.RecordObject(level, "Resize Block Columns");

            int previousCount = blockColumnsProperty.arraySize;
            blockColumnsProperty.arraySize = targetCount;
            InitializeNewBlockColumns(previousCount, targetCount);

            ApplyStructuralChanges();
        }

        private void ResizeShooterColumns(int targetCount)
        {
            if (!ConfirmReduction(
                    "shooter columns",
                    shooterColumnsProperty.arraySize,
                    targetCount))
            {
                desiredShooterColumnCount = shooterColumnsProperty.arraySize;
                return;
            }

            Undo.RecordObject(level, "Resize Shooter Columns");

            int previousCount = shooterColumnsProperty.arraySize;
            shooterColumnsProperty.arraySize = targetCount;
            InitializeNewShooterColumns(previousCount, targetCount);

            ApplyStructuralChanges();
        }

        private void InitializeNewBlockColumns(int previousCount, int targetCount)
        {
            for (int index = previousCount; index < targetCount; index++)
            {
                ResetBlockColumn(blockColumnsProperty.GetArrayElementAtIndex(index));
            }
        }

        private void InitializeNewShooterColumns(int previousCount, int targetCount)
        {
            for (int index = previousCount; index < targetCount; index++)
            {
                ResetShooterColumn(
                    shooterColumnsProperty.GetArrayElementAtIndex(index));
            }
        }

        private void AddBlockPosition(SerializedProperty blocks)
        {
            Undo.RecordObject(level, "Add Block Position");
            int index = blocks.arraySize;
            blocks.InsertArrayElementAtIndex(index);
            ResetBlockPosition(blocks.GetArrayElementAtIndex(index));
            ApplyStructuralChanges();
        }

        private void AddShooter(SerializedProperty shooters)
        {
            Undo.RecordObject(level, "Add Shooter");
            int index = shooters.arraySize;
            shooters.InsertArrayElementAtIndex(index);
            ResetShooter(shooters.GetArrayElementAtIndex(index));
            ApplyStructuralChanges();
        }

        private void ResizeLayers(SerializedProperty layers, int targetCount)
        {
            Undo.RecordObject(level, "Resize Block Layers");

            int previousCount = layers.arraySize;
            layers.arraySize = targetCount;

            for (int index = previousCount; index < targetCount; index++)
            {
                ResetLayer(layers.GetArrayElementAtIndex(index));
            }

            ApplyStructuralChanges();
        }

        private void MoveArrayElement(
            SerializedProperty array,
            int fromIndex,
            int toIndex,
            string undoName)
        {
            Undo.RecordObject(level, undoName);
            array.MoveArrayElement(fromIndex, toIndex);
            ApplyStructuralChanges();
        }

        private void DuplicateArrayElement(
            SerializedProperty array,
            int index,
            string undoName)
        {
            Undo.RecordObject(level, undoName);
            array.InsertArrayElementAtIndex(index);
            ApplyStructuralChanges();
        }

        private void DeleteArrayElement(
            SerializedProperty array,
            int index,
            string undoName)
        {
            Undo.RecordObject(level, undoName);
            array.DeleteArrayElementAtIndex(index);
            ApplyStructuralChanges();
        }

        private void ResetBlockColumn(SerializedProperty column)
        {
            SerializedProperty blocks =
                column.FindPropertyRelative("blocksFrontToBack");

            blocks.arraySize = 0;
        }

        private void ResetBlockPosition(SerializedProperty block)
        {
            SerializedProperty layers =
                block.FindPropertyRelative("layersTopToBottom");

            layers.arraySize = 1;
            ResetLayer(layers.GetArrayElementAtIndex(0));
        }

        private void ResetShooterColumn(SerializedProperty column)
        {
            SerializedProperty shooters =
                column.FindPropertyRelative("shootersFrontToBack");

            shooters.arraySize = 0;
        }

        private static void ResetShooter(SerializedProperty shooter)
        {
            SerializedProperty color = shooter.FindPropertyRelative("color");
            SerializedProperty charges = shooter.FindPropertyRelative("charges");

            color.enumValueIndex = 0;
            charges.intValue = MinCharges;
        }

        private static void ResetLayer(SerializedProperty layer)
        {
            layer.enumValueIndex = 0;
        }

        private void ApplyStructuralChanges()
        {
            serializedLevel.ApplyModifiedProperties();
            EditorUtility.SetDirty(level);
            GUIUtility.ExitGUI();
        }

        private static bool ConfirmReduction(
            string elementName,
            int currentCount,
            int targetCount)
        {
            if (targetCount >= currentCount)
                return true;

            return EditorUtility.DisplayDialog(
                "Remove data?",
                $"Reducing from {currentCount} to {targetCount} {elementName} will permanently remove the last {currentCount - targetCount}.",
                "Remove",
                "Cancel");
        }

        private void Bind(LevelDefinition selectedLevel)
        {
            level = selectedLevel;
            serializedLevel = null;

            if (level == null)
                return;

            serializedLevel = new SerializedObject(level);
            levelNumberProperty = serializedLevel.FindProperty("levelNumber");
            blockColumnsProperty = serializedLevel.FindProperty("blockColumns");
            shooterColumnsProperty = serializedLevel.FindProperty("shooterColumns");

            desiredBlockColumnCount = Mathf.Clamp(
                blockColumnsProperty.arraySize,
                MinBlockColumns,
                MaxBlockColumns);

            desiredShooterColumnCount = Mathf.Clamp(
                shooterColumnsProperty.arraySize,
                MinShooterColumns,
                MaxShooterColumns);
        }

        private void CreateLevel()
        {
            string path = EditorUtility.SaveFilePanelInProject(
                "Create Level",
                "Level_01",
                "asset",
                "Choose where to save the level.");

            if (string.IsNullOrWhiteSpace(path))
                return;

            var createdLevel = CreateInstance<LevelDefinition>();

            AssetDatabase.CreateAsset(createdLevel, path);
            AssetDatabase.SaveAssets();

            Selection.activeObject = createdLevel;
            Bind(createdLevel);
        }

        private void DuplicateLevel()
        {
            string sourcePath = AssetDatabase.GetAssetPath(level);
            string directory = System.IO.Path.GetDirectoryName(sourcePath);
            string sourceName =
                System.IO.Path.GetFileNameWithoutExtension(sourcePath);

            string targetPath = AssetDatabase.GenerateUniqueAssetPath(
                $"{directory}/{sourceName}_Copy.asset");

            AssetDatabase.CopyAsset(sourcePath, targetPath);
            AssetDatabase.SaveAssets();

            LevelDefinition duplicate =
                AssetDatabase.LoadAssetAtPath<LevelDefinition>(targetPath);

            Selection.activeObject = duplicate;
            Bind(duplicate);
        }

        private void OnUndoRedoPerformed()
        {
            if (level == null)
                return;

            serializedLevel?.Update();

            desiredBlockColumnCount = Mathf.Clamp(
                blockColumnsProperty.arraySize,
                MinBlockColumns,
                MaxBlockColumns);

            desiredShooterColumnCount = Mathf.Clamp(
                shooterColumnsProperty.arraySize,
                MinShooterColumns,
                MaxShooterColumns);

            Repaint();
        }

        private static string GetLayerLabel(int layerIndex, int layerCount)
        {
            if (layerIndex == 0)
                return "Top";

            if (layerIndex == layerCount - 1)
                return "Bottom";

            return $"Layer {layerIndex}";
        }

        private static void DrawColorSwatch(BlockColor color)
        {
            Rect rect = GUILayoutUtility.GetRect(
                SwatchSize,
                SwatchSize,
                GUILayout.Width(SwatchSize),
                GUILayout.Height(SwatchSize));

            EditorGUI.DrawRect(rect, ToUnityColor(color));
            EditorGUI.DrawRect(new Rect(rect.x, rect.y, rect.width, 1f), Color.black);
            EditorGUI.DrawRect(new Rect(rect.x, rect.yMax - 1f, rect.width, 1f), Color.black);
            EditorGUI.DrawRect(new Rect(rect.x, rect.y, 1f, rect.height), Color.black);
            EditorGUI.DrawRect(new Rect(rect.xMax - 1f, rect.y, 1f, rect.height), Color.black);
        }

        private static Color ToUnityColor(BlockColor color)
        {
            switch (color)
            {
                case BlockColor.Red:
                    return new Color(0.86f, 0.18f, 0.16f);

                case BlockColor.Blue:
                    return new Color(0.16f, 0.38f, 0.86f);

                case BlockColor.Green:
                    return new Color(0.18f, 0.65f, 0.24f);

                case BlockColor.Yellow:
                    return new Color(0.95f, 0.78f, 0.18f);

                case BlockColor.Purple:
                    return new Color(0.55f, 0.28f, 0.75f);

                default:
                    return Color.gray;
            }
        }

        private static void AddCount(
            IDictionary<BlockColor, int> counts,
            BlockColor color,
            int amount)
        {
            counts.TryGetValue(color, out int current);
            counts[color] = current + amount;
        }

        private sealed class ValidationSummary
        {
            public int TotalBlocks;
            public int TotalShooters;
            public readonly Dictionary<BlockColor, int> BlocksByColor = new();
            public readonly Dictionary<BlockColor, int> ChargesByColor = new();
            public readonly List<string> Errors = new();
            public readonly List<string> Warnings = new();
        }
    }
}
