namespace Lab02.Services;

public interface ITimeService
{
    DateTime GetTimeForTomorrow();
}

public sealed class SimpleTimeService : ITimeService
{
    public DateTime GetTimeForTomorrow() => DateTime.Now.AddDays(1);
}
