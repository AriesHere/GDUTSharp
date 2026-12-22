namespace GDUTSharp.Shared.Type;

public enum LoginType
{
    /// <summary>通过统一认证中心</summary>
    AuthServer,

    /// <summary>通过自有的登录方式</summary>
    Self,
}

/// <summary>支持统一认证中心认证的服务</summary>
public enum AuthServices
{
    /// <summary>统一认证中心</summary>
    AuthServer,
    /// <summary>教学服务系统</summary>
    AcademicAffairs,
    /// <summary>教务处</summary>
    TeachingAffairsOffice,
    /// <summary>图书馆</summary>
    Library,
    /// <summary>融合门户</summary>
    Ehall,
}

/// <summary>从教学管理系统导出的课程数据文件类型</summary>
public enum LessonsFileType
{
    AutoDetect,
    // 以下四种是教学管理系统上显示的支持导出的格式，
    // 然而实际上 XLS 和 DOC 选项均导出相同文件，
    // CSV 和 TEXT 选项也导出相同文件。
    XLS,
    DOC,
    CSV,
    TEXT,
}

/// <summary>图书馆借阅查询类型</summary>
/// <remarks>仅用于查询当前借阅和借阅历史</remarks>
public enum LoanSearchType
{
    Title = 1,
    Author = 2,
    ISBN = 3,
}
