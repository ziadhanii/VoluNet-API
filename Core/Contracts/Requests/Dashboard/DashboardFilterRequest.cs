namespace Core.Contracts.Requests.Dashboard;

public class DashboardFilterRequest
{
    private int days = 30;

    public int Days
    {
        get => days;
        set => days = value is > 0 and <= 365 ? value : 30;
    }
}
