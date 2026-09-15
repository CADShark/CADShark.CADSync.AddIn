namespace CADShark.CADSync;

public static class CommandIds
{
    public static readonly int[] CommandGroupIds =
    [
        AssemblyManager.Group,
        PartManager.Group,
        DrawingManager.Group
    ];

    public static class AssemblyManager
    {
        public const int Group = 1101;
        public const int StructureTree = 110101;
        public const int DocumentCard = 110102;
    }

    public static class PartManager
    {
        public const int Group = 1201;
        public const int StructureTree = 120101;
        public const int DocumentCard = 120102;
    }

    public static class DrawingManager
    {
        public const int Group = 1301;
        public const int Format = 130101;
        public const int DocumentCard = 130102;
        public const int Roughness = 130103;
        public const int UnspecifiedRoughness = 130104;
        public const int TechnicalRequirements = 130105;
    }
}
