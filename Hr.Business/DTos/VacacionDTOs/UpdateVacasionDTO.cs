namespace Hr.Business.DTos.VacacionDTOs;

public class UpdateVacasionDTO
{
    public string Name { get; set; } = null!;
    public bool? IsActive { get; set; } = true;
    public DateTime? CreateDate { get; set; } = DateTime.Now;
}
