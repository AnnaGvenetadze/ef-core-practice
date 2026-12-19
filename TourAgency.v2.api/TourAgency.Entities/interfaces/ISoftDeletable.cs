namespace TourAgency.Entities.interfaces;

public interface IUpdatable
{
    DateTime? UpdateDate { get; set; }
}

public interface ISoftDeletable : IUpdatable
{
    bool IsActive { get; set; }
}

/* ---------- რად გვინდოდა ISoftDeletable დაყოფა ორ ინტერფეისად ? (S, I)
    1. ISoftDeletable-ის არა კონტრაქტორი UpdateDate ვერ განაახლებს
    2. ეს რომ ISoftDeletable ყოფილიყო აიძულებ კონტრაქტორობას იმასაც რასაც არ სჭირდება
*/