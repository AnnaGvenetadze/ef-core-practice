namespace TourAgency.Repositories.UOF;

internal sealed class UnitOfWorkState
{
    public bool IsDisposed { get; private set; }

    public void MarkAsDisposed()
    {
        IsDisposed = true;
    }

    public void ThrowIfDisposed()
    {
        if (IsDisposed)
            throw new ObjectDisposedException("UnitOfWork is already disposed.");
    }
}

/* ---------------  რად გვინდა UnitOfWorkState ?
var repository = unitOfWork.CityRepository;

unitOfWork.Dispose();

repository.GetById(); // პრობლემა: შენახული რეფერენსით რეპოს ისევ მივწვდებით
// ანუ: ამ unitOfWork-ით შექმნილი ყველა რეპო ვეღარ უნდა მივწვდეთ -> ObjectDisposedException
--------------- */