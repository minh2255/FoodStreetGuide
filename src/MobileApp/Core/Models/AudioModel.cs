namespace MobileApp.Core.Models;

public class AudioModel
{
    public string PoiID
    {
        get;
        set;
    } = "";
    public string Language 
    {
        get;
        set;
    } = "vi";
    public string LocalPath
    {
        get;
        set;
    }
    public double RemoteURL
    {
        get;
        set;
    }
    public double CachedAt
    {
        get;
        set;
    }
}