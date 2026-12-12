namespace GDUTSharp.Shared.Exceptions;

public class CrossSiteException(Uri? source, Uri? target) : Exception($"检测到跨域重定向 {source} -> {target}")
{
    public Uri? SourceUri { get; } = source;

    public Uri? TargetUri { get; } = target;
}
