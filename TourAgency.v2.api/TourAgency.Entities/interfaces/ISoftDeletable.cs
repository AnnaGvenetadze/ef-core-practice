namespace TourAgency.Entities.interfaces;

public interface IUpdatable
{
    DateTime? UpdateDate { get; set; }
}

public interface ISoftDeletable : IUpdatable
{
    bool IsActive { get; set; }
}