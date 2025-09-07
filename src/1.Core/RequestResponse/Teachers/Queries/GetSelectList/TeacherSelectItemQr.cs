namespace testi.Core.RequestResponse.Teachers.Queries.GetSelectList;

public sealed class TeacherSelectItemQr
{
    public int Id { get; set; }
    public string FullName { get; set; }
    public string Skill { get; set; }
    public string Descirption { get; set; }
    public string? CoverImage { get; set; }
    public string? CreatedByUserId { get; set; }
    public DateTime? CreatedDateTime { get; set; }
    public string? ModifiedByUserId { get; set; }
    public DateTime? ModifiedDateTime { get; set; }
}