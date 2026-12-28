using System.Net;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Unicode;
using GDUTSharp.Shared.Type;
using GDUTSharp.Shared.Type.DTO;

namespace GDUTSharp.Shared.Json;

[JsonSourceGenerationOptions()]
[JsonSerializable(typeof(List<int>))]
[JsonSerializable(typeof(List<string>))]
[JsonSerializable(typeof(List<Cookie>))]
[JsonSerializable(typeof(Term))]

[JsonSerializable(typeof(Lesson))]
[JsonSerializable(typeof(LessonDto))]
[JsonSerializable(typeof(LessonDtoCollection))]
[JsonSerializable(typeof(LessonTeachingAffairsOfficeDtoCollection))]
[JsonSerializable(typeof(List<Lesson>))]

[JsonSerializable(typeof(ExamSchedule))]
[JsonSerializable(typeof(ExamScheduleDto))]
[JsonSerializable(typeof(ExamScheduleDtoCollection))]
[JsonSerializable(typeof(List<ExamSchedule>))]

[JsonSerializable(typeof(CourseScore))]
[JsonSerializable(typeof(CourseScoreDto))]
[JsonSerializable(typeof(CourseScoreDtoCollection))]
[JsonSerializable(typeof(List<CourseScore>))]

[JsonSerializable(typeof(CourseScoreDetail))]
[JsonSerializable(typeof(CourseScoreDetailDto))]
[JsonSerializable(typeof(CourseScoreDetailDtoCollection))]
[JsonSerializable(typeof(List<CourseScoreDetail>))]

[JsonSerializable(typeof(CourseSel))]
[JsonSerializable(typeof(CourseSelDto))]
[JsonSerializable(typeof(CourseSelDtoCollection))]
[JsonSerializable(typeof(List<CourseSel>))]

[JsonSerializable(typeof(GradingExamScore))]
[JsonSerializable(typeof(GradingExamScoreDto))]
[JsonSerializable(typeof(GradingExamScoreDtoCollection))]
[JsonSerializable(typeof(List<GradingExamScore>))]

[JsonSerializable(typeof(TeachingPlan))]
[JsonSerializable(typeof(TeachingPlanDto))]
[JsonSerializable(typeof(TeachingPlanDtoCollection))]
[JsonSerializable(typeof(List<TeachingPlan>))]
[JsonSerializable(typeof(AvaliableTeachingPlan))]
[JsonSerializable(typeof(AvaliableTeachingPlanDto))]
[JsonSerializable(typeof(AvaliableTeachingPlanDtoCollection))]
[JsonSerializable(typeof(List<AvaliableTeachingPlan>))]

[JsonSerializable(typeof(SemesterReg))]
[JsonSerializable(typeof(SemesterRegDto))]
[JsonSerializable(typeof(SemesterRegDtoCollection))]
[JsonSerializable(typeof(List<SemesterReg>))]

[JsonSerializable(typeof(BookInfo))]
[JsonSerializable(typeof(BookInfoDto))]
[JsonSerializable(typeof(BorrowedBookDtoData))]
[JsonSerializable(typeof(BorrowedBookDtoCollection))]
[JsonSerializable(typeof(DailyRecommandDtoCollection))]
[JsonSerializable(typeof(List<BookInfo>))]

[JsonSerializable(typeof(Notice))]
[JsonSerializable(typeof(NoticeDto))]
[JsonSerializable(typeof(NoticeDtoCollection))]
[JsonSerializable(typeof(NoticeCollection))]
[JsonSerializable(typeof(List<Notice>))]

[JsonSerializable(typeof(Building))]
[JsonSerializable(typeof(BuildingDto))]
[JsonSerializable(typeof(BuildingDtoCollection))]
[JsonSerializable(typeof(List<Building>))]

[JsonSerializable(typeof(AuthServerCaptcha))]
[JsonSerializable(typeof(SliderTrackDto))]
[JsonSerializable(typeof(SliderPayloadDto))]
public partial class AppJsonContext : JsonSerializerContext
{
    public static readonly JsonSerializerOptions DefaultOptions = new()
    {
        Encoder = JavaScriptEncoder.Create(
            UnicodeRanges.BasicLatin,
            UnicodeRanges.CjkUnifiedIdeographs,
            UnicodeRanges.CjkSymbolsandPunctuation,
            UnicodeRanges.HalfwidthandFullwidthForms),
    };

    public static AppJsonContext Context { get; } = new(DefaultOptions);
}
