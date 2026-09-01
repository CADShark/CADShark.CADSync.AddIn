using SolidWorks.Interop.swconst;
using System.Collections.Generic;

namespace CADShark.CADSync;

public static class CommandUiDefinitionFactory
{
    public static IEnumerable<CommandTabDefinition> Create()
    {
        return
        [
            new CommandTabDefinition
            {
                UserId = CommandIds.AssemblyManager.Group,
                Title = "Менеджер складання",
                ToolTip = "Менеджер складання",
                Hint = "Менеджер складання",
                DocumentTypes = {(int)swDocumentTypes_e.swDocASSEMBLY},
                Icons = new CommandGroupIcons
                {
                    Toolbar20 = IconPaths.Get("Part.png"),
                    Toolbar32 = IconPaths.Get("Part.png"),
                },
                Commands =
                {
                    new CommandDefinition
                    {
                        Name = "Дерево структури",
                        Position = 0,
                        HintString = "Показати дерево структури",
                        ToolTip = "Показати дерево структури",
                        ImageListIndex = 0,
                        CallbackFunction = nameof(CadSyncAddIn.OnStructureTreeClicked),
                        CommandId = CommandIds.AssemblyManager.StructureTree,
                        TextDisplay = swCommandTabButtonTextDisplay_e.swCommandTabButton_TextHorizontal
                    },
                    new CommandDefinition
                    {
                        Name = "Карточка документа",
                        Position = 1,
                        HintString = "Карточка документа",
                        ToolTip = "Карточка документа",
                        ImageListIndex = 1,
                        CallbackFunction = nameof(CadSyncAddIn.OnDocumentCardClicked),
                        CommandId = CommandIds.AssemblyManager.DocumentCard,
                        TextDisplay = swCommandTabButtonTextDisplay_e.swCommandTabButton_TextHorizontal
                    }
                }
            },

            new CommandTabDefinition
            {
                UserId = CommandIds.PartManager.Group,
                Title = "Менеджер деталі",
                ToolTip = "Менеджер деталі",
                Hint = "Менеджер деталі",
                DocumentTypes = {(int)swDocumentTypes_e.swDocPART},
                Icons = new CommandGroupIcons
                {
                    Toolbar20 = IconPaths.Get("Part.png"),
                    Toolbar32 = IconPaths.Get("Part.png"),
                },
                Commands =
                {
                    new CommandDefinition
                    {
                        Name = "Дерево структури",
                        Position = 0,
                        HintString = "Показати Дерево структури",
                        ToolTip = "Показати Дерево структури",
                        ImageListIndex = 0,
                        CallbackFunction = nameof(CadSyncAddIn.OnStructureTreeClicked),
                        CommandId = CommandIds.PartManager.StructureTree,
                        TextDisplay = swCommandTabButtonTextDisplay_e.swCommandTabButton_TextHorizontal
                    },
                    new CommandDefinition
                    {
                        Name = "Карточка документа",
                        Position = 1,
                        HintString = "Карточка документа",
                        ToolTip = "Карточка документа",
                        ImageListIndex = 1,
                        CallbackFunction = nameof(CadSyncAddIn.OnDocumentCardClicked),
                        CommandId = CommandIds.PartManager.DocumentCard,
                        TextDisplay = swCommandTabButtonTextDisplay_e.swCommandTabButton_TextHorizontal
                    }
                }
            },

            new CommandTabDefinition
            {
                UserId = CommandIds.DrawingManager.Group,
                Title = "Оформлення",
                ToolTip = "Оформлення",
                Hint = "Оформлення",
                DocumentTypes = {(int)swDocumentTypes_e.swDocDRAWING},
                Icons = new CommandGroupIcons
                {
                    Toolbar20 = IconPaths.Get("Drawing.png"),
                    Toolbar32 = IconPaths.Get("Drawing.png"),
                },
                Commands =
                {
                    new CommandDefinition
                    {
                        Name = "Формат",
                        Position = 0,
                        HintString = "Формат",
                        ToolTip = "Формат",
                        ImageListIndex = 0,
                        CallbackFunction = nameof(CadSyncAddIn.OnFormatClicked),
                        CommandId = CommandIds.DrawingManager.Format,
                        TextDisplay = swCommandTabButtonTextDisplay_e.swCommandTabButton_TextHorizontal
                    },
                    new CommandDefinition
                    {
                        Name = "Карточка документа",
                        Position = 1,
                        HintString = "Карточка документа",
                        ToolTip = "Карточка документа",
                        ImageListIndex = 1,
                        CallbackFunction = nameof(CadSyncAddIn.OnDocumentCardClicked),
                        CommandId = CommandIds.DrawingManager.DocumentCard,
                        TextDisplay = swCommandTabButtonTextDisplay_e.swCommandTabButton_TextHorizontal
                    },
                    new CommandDefinition
                    {
                        Name = "Шорсткість",
                        Position = 2,
                        HintString = "Шорсткість",
                        ToolTip = "Шорсткість",
                        ImageListIndex = 2,
                        CallbackFunction = nameof(CadSyncAddIn.OnRoughnessClicked),
                        CommandId = CommandIds.DrawingManager.Roughness,
                        TextDisplay = swCommandTabButtonTextDisplay_e.swCommandTabButton_TextHorizontal
                    },
                    new CommandDefinition
                    {
                        Name = "Шорсткість невказаних",
                        Position = 3,
                        HintString = "Шорсткість невказаних",
                        ToolTip = "Шорсткість невказаних",
                        ImageListIndex = 3,
                        CallbackFunction = nameof(CadSyncAddIn.OnUnspecifiedRoughnessClicked),
                        CommandId = CommandIds.DrawingManager.UnspecifiedRoughness,
                        TextDisplay = swCommandTabButtonTextDisplay_e.swCommandTabButton_TextHorizontal
                    }
                }
            }
        ];
    }
}
