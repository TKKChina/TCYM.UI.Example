namespace Page.Charts.Map;

/// <summary>从 Example 程序集读取地图，不依赖当前工作目录或网络。</summary>
internal static class MapChartAssets
{
    internal static string ReadGeoJson(string fileName) => Read("Assets.Map." + fileName);
    internal static string ReadSvg(string fileName) => Read("Page.Charts.Map.Assets." + fileName);

    private static string Read(string relativeName)
    {
        var name = "TCYM.UI.Example." + relativeName;
        using var stream = typeof(MapChartAssets).Assembly.GetManifestResourceStream(name)
            ?? throw new InvalidOperationException($"缺少嵌入地图资源：{name}");
        using var reader = new StreamReader(stream);
        return reader.ReadToEnd();
    }
}
