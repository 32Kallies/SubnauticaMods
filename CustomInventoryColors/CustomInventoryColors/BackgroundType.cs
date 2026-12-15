namespace CustomInventoryColors;

// alternative to CraftData.BackgroundType that allows custom ones to be defined outside the enum
internal struct BackgroundType
{
    public readonly CraftData.BackgroundType EnumValue;
    public readonly string StringValue;

    public Mode Type { get; }

    public enum Mode
    {
        Enum,
        String
    }

    public BackgroundType(string stringValue)
    {
        StringValue = stringValue;

        EnumValue = CraftData.BackgroundType.Normal;

        Type = Mode.String;
    }

    public BackgroundType(CraftData.BackgroundType enumValue)
    {
        StringValue = null;

        EnumValue = enumValue;

        Type = Mode.Enum;
    }

    public bool UseEnum => Type == Mode.Enum;

    public bool UseString => Type == Mode.String;

    public bool VanillaBackground => UseEnum && (int)EnumValue <= 6;

    public BackgroundData GetData()
    {
        return BackgroundDataManager.GetBackgroundData(this);
    }

    public bool Equals(BackgroundType other)
    {
        if (Type == Mode.String && other.Type == Mode.String)
        {
            return StringValue.Equals(other.StringValue);
        }

        if (Type == Mode.Enum && other.Type == Mode.Enum)
        {
            return EnumValue == other.EnumValue;
        }
        
        return false;
    }
}