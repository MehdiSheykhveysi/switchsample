namespace Sharedkernel.Common.Configurations;

public class ConnectionSetting
{
    public int MCITopUpTimeout { get; set; }
    public string ShaparkAddress { get; set; } = string.Empty;
    public int ShaparkPort { get; set; }
}
