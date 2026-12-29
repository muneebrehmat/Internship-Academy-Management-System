namespace IAMS.Web;

public static class StatusBadges
{
    public static string Css(string? status)
    {
        return status switch
        {
            "Pending" or "Submitted" => "text-bg-warning",
            "Approved" or "Accepted" or "Active" or "Completed" => "text-bg-success",
            "Rejected" => "text-bg-danger",
            "Dropped" => "text-bg-secondary",
            "Assigned" => "text-bg-info",
            _ => "text-bg-light"
        };
    }
}
