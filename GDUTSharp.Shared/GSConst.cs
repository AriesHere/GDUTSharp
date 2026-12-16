namespace GDUTSharp.Shared;

public static class GSConst
{
    /// <summary>本项目（GDUTSharp）的仓库地址</summary>
    public const string GDUTSharpRepo = "https://github.com/AriesHere/GDUTSharp";

    #region 统一认证中心

    public const string AuthServerLogin = "https://authserver.gdut.edu.cn/authserver/login?type=userNameLogin";

    /// <remarks>需要在末尾添加需要认证的服务地址</remarks>
    public const string AuthServerAuth = "https://authserver.gdut.edu.cn/authserver/login?service=";

    public const string AuthServerLogout = "https://authserver.gdut.edu.cn/authserver/logout";

    /// <remarks>需要在末尾添加学号</remarks>
    public const string AuthServerCheckCaptcha = "https://authserver.gdut.edu.cn/authserver/checkNeedCaptcha.htl?username=";

    public const string AuthServerGetCaptcha = "https://authserver.gdut.edu.cn/authserver/common/openSliderCaptcha.htl";

    public const string AuthServerVerifyCaptcha = "https://authserver.gdut.edu.cn/authserver/common/verifySliderCaptcha.htl";

    #endregion

    #region 教学服务系统（本科生）

    /// <remarks>用于检查登录状态</remarks>
    public const string AcademicAffairsWelcome = "https://jxfw.gdut.edu.cn/login!welcome.action";

    /// <summary>本科生教务系统自有登录</summary>
    public const string AcademicAffairsUnderSelfLogin = "https://jxfw.gdut.edu.cn/new/login";

    /// <summary>本科生获取验证码（用于自有登录）</summary>
    /// <remarks>在末尾补充 Unix 毫秒时间戳</remarks>
    public const string AcademicAffairsUnderCaptcha = "https://jxfw.gdut.edu.cn/yzm?d=";

    /// <summary>本科生获取重置密码验证码</summary>
    public const string AcademicAffairsUnderResetPWVertificationCode = "https://jxfw.gdut.edu.cn/new/fetchmm/sendShortMessage";

    /// <summary>本科生重置密码</summary>
    public const string AcademicAffairsUnderResetPassword = "https://jxfw.gdut.edu.cn/new/fetchmm";

    /// <summary>本科生获取学期代码</summary>
    public const string AcademicAffairsUnderTerm = "https://jxfw.gdut.edu.cn/xsksap!ksapList.action";

    /// <summary>本科生获取课程安排</summary>
    public const string AcademicAffairsUnderLessons = "https://jxfw.gdut.edu.cn/xsgrkbcx!getDataList.action";

    /// <summary>本科生获取考试安排</summary>
    public const string AcademicAffairsUnderExamSchedule = "https://jxfw.gdut.edu.cn/xsksap!getDataList.action";

    /// <summary>本科生获取课程成绩</summary>
    public const string AcademicAffairsUnderCourseScore = "https://jxfw.gdut.edu.cn/xskccjxx!getDataList.action";

    /// <summary>本科生获取课程成绩详情</summary>
    public const string AcademicAffairsUnderCourseScoreDetail = "https://jxfw.gdut.edu.cn/xscjsq!getCjDataList.action";

    /// <summary>本科生教学服务系统统一认证登录链接</summary>
    /// <remarks>需要拼在 <see cref="AuthServerAuth"/> 末尾</remarks>
    public const string AcademicAffairsUnderLogin = "https://jxfw.gdut.edu.cn/new/ssoLogin";

    /// <summary>本科生选课可选列表</summary>
    public const string AcademicAffairsUnderCourseSel = "https://jxfw.gdut.edu.cn/xsxklist!getDataList.action";

    /// <summary>本科生选课已选列表</summary>
    public const string AcademicAffairsUnderCourseSelected = "https://jxfw.gdut.edu.cn/xsxklist!getXzkcList.action";

    /// <summary>本科生获取课程任务</summary>
    public const string AcademicAffairsUnderCourseTask = "https://jxfw.gdut.edu.cn/xsxklist!getJxrlDataList.action";

    /// <summary>本科生获取考级成绩</summary>
    public const string AcademicAffairsUnderGradingExamScore = "https://jxfw.gdut.edu.cn/xskjcjxx!getDataList.action";

    /// <summary>本科生获取可用教学计划</summary>
    public const string AcademicAffairsUnderAvailableTeachingPlan = "https://jxfw.gdut.edu.cn/xsjxjhxx!getDataList1.action";

    /// <summary>本科生获取教学计划详情</summary>
    /// <remarks>在末尾补充教学计划代码</remarks>
    public const string AcademicAffairsUnderTeachingPlanDetail = "https://jxfw.gdut.edu.cn/xsjxjhxx!getKcDataList.action?jxjhdm=";

    /// <summary>本科生获取学期注册信息</summary>
    public const string AcademicAffairsUnderSemesterReg = "https://jxfw.gdut.edu.cn/xsxqzccx!getDataList.action";

    #endregion

    #region 图书馆

    /// <summary>图书馆统一认证中心登录链接</summary>
    public const string LibraryLogin = "https://opac.gdut.edu.cn/sso-cas/cas/index/gdut";

    /// <summary>图书馆借阅列表</summary>
    public const string LibraryLoanList = "https://opac.gdut.edu.cn/find/loanInfo/loanList";

    /// <summary>图书馆借阅列表</summary>
    public const string LibraryLoanHistory = "https://opac.gdut.edu.cn/find/loanInfo/loanHistoryList";

    /// <summary>图书馆每日推荐</summary>
    public const string LibraryDalyRecommend = "https://opac.gdut.edu.cn/find/subscribe/dailyRecommend?";

    #endregion

    #region 通知公文网

    public const string NoticeBase = "https://oas.gdut.edu.cn";

    public const string NoticeBeforeLogin = "https://oas.gdut.edu.cn/seeyon/main.do";

    /// <summary>分类数据</summary>
    public const string NoticeCategories = "https://oas.gdut.edu.cn/seeyon/ggIP.do?method=portalSeachIndex";

    /// <summary>某分类下的通知数据</summary>
    public const string NoticeGetCategories = "https://oas.gdut.edu.cn/seeyon/ajax.do?method=ajaxAction&managerName=newsDataManager";

    /// <summary>通知详情</summary>
    /// <remarks>在末尾补充通知的 id</remarks>
    public const string NoticeDetail = "https://oas.gdut.edu.cn/seeyon/newsData.do?method=newsView&newsId=";

    public const string NoticeQuery = "https://oas.gdut.edu.cn/seeyon/ajax.do?method=ajaxAction&managerName=ggManager";

    #endregion

    #region 体质测试平台

    public const string SportsTestLogin = "http://tzcs.gdut.edu.cn/Src/PlatForm/User/Login.aspx?Mode=2";

    public const string SportsTestGetCaptcha = "http://tzcs.gdut.edu.cn/Src/PlatForm/GetCheckCode.aspx";

    /// <summary>个人主页</summary>
    public const string SportsTestPersonal = "http://tzcs.gdut.edu.cn/Src/PlatForm/Personal/Index.aspx";

    /// <summary>历史成绩</summary>
    /// <remarks>在末尾补上年份，如“2026”</remarks>
    public const string SportsTestScore = "http://tzcs.gdut.edu.cn/Src/PlatForm/Personal/PHTest_StudentScore_H.aspx?DataYear=";

    #endregion

    #region 融合门户

    public const string EhallIndex = "https://ehall.gdut.edu.cn/index.html";

    public const string EhallLogin = "https://ehall.gdut.edu.cn/login?portalService=https%3A%2F%2Fehall.gdut.edu.cn%2Findex.html%23%2F";

    public const string EhallPageView = "https://ehall.gdut.edu.cn/getPageInfo";

    /// <summary>获取数据</summary>
    /// <remarks>将 {0} 替换为 cardWid </remarks>
    public const string EhallGetData = "https://ehall.gdut.edu.cn/execCardMethod/{0}/CUS_CARD_MYDATA";

    #endregion

    #region 教务处

    /// <remarks>用于检查登录状态</remarks>
    public const string TeachingAffairOfficeWelcome = "https://jwcwx.gdut.edu.cn/student";

    /// <summary>教务处统一认证中心登录</summary>
    public const string TeachingAffairOfficeLogin = "https://jwcwx.gdut.edu.cn/login/cas";

    /// <summary>教务处自有登录（使用与教学服务中心一致的账号密码）</summary>
    public const string TeachingAffairOfficeSelfLogin = "https://jwcwx.gdut.edu.cn/login/login";

    /// <remarks>在末尾补充 Unix 毫秒时间戳</remarks>
    public const string TeachingAffairOfficeGetCaptcha = "https://jwcwx.gdut.edu.cn/captcha?";

    /// <summary>教务处获取建筑信息（用于空教室查询）</summary>
    public const string TeachingAffairOfficeGetBuildings = "https://jwcwx.gdut.edu.cn/free-class-room/buildingData";

    /// <summary>教务处获取教室信息（用于空教室查询）</summary>
    /// <remarks>在末尾补充通过 <see cref="TeachingAffairOfficeGetBuildings"/> 获取的建筑代码</remarks>
    public const string TeachingAffairOfficeGetAllClassrooms = "https://jwcwx.gdut.edu.cn/free-class-room/classroom/";

    /// <summary>教务处获取某建筑当天教室占用信息（用于空教室查询）</summary>
    /// <remarks>在末尾补充通过 <see cref="TeachingAffairOfficeGetBuildings"/> 获取的建筑代码</remarks>
    public const string TeachingAffairOfficeGetTodayOccupiedClassrooms = "https://jwcwx.gdut.edu.cn/free-class-room/classroomUsedData?jzwdm=";

    /// <summary>教务处获取某建筑指定日期的教室占用信息（用于空教室查询）</summary>
    /// <remarks>将 {0} 替换为通过 <see cref="TeachingAffairOfficeGetBuildings"/> 获取的建筑代码，{1} 替换为日期（格式：yyyy-MM-dd）</remarks>
    public const string TeachingAffairOfficeGetOccupiedClassrooms = "https://jwcwx.gdut.edu.cn/free-class-room/classroomUsedData?jzwdm={0}&rq={1}";

    #endregion

    // =============== 以下均暂时未使用 ===============

    // 研究生登录链接
    public const string GRADUATE_EHALL_LOGIN = "https://authserver.gdut.edu.cn/authserver/login?service=https://yjsxt.gdut.edu.cn/gsapp/sys/yjsemaphome/portal/index.do";

    // 成绩登录授权
    public const string GRADUATE_EHALL_SCORE_LOGIN = "https://yjsxt.gdut.edu.cn/gsapp/sys/wdcjapp/*default/index.do#/wdcj";

    // 课表登录授权
    public const string GRADUATE_KB_LOGIN = "https://yjsxt.gdut.edu.cn/gsapp/sys/wdkbapp/*default/index.do";
    // 研究生学期信息
    public const string GRADUATE_SEMESTER = "https://yjsxt.gdut.edu.cn/gsapp/sys/wdkbapp/modules/xskcb/kfdxnxqcx.do";

    // 研究生课表接口，需要先拿到学期信息
    public const string GRADUATE_KB = "https://yjsxt.gdut.edu.cn/gsapp/sys/wdkbapp/modules/xskcb/xspkjgcx.do?XNXQDM=20221&*order=<*order>";
    // 考试成绩
    public const string GRADUATE_EXAM = "https://yjsxt.gdut.edu.cn/gsapp/sys/wdcjapp/modules/wdcj/xscjcx.do";

    // TODO： 图书馆图书检索
    public const string LIBRARY_SEARCH = "https://opac.gdut.edu.cn/find/unify/search";
}
