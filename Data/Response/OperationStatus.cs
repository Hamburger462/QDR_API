namespace QDR_Server.Data.Response
{
    public enum OperationStatus
    {
        Success,
        Unauthencicated,
        NotEnoughPermissions,
    }

    public enum UserOperationStatus
    {
        Success,
        Failure,
        UserNotFound,
        EmailTaken,
    }

    public enum OrgOperationStatus
    {
        Success,
        Failure,
        OrganizationNotFound,
    }

    public enum EventOperationStatus
    {
        Success,
        Failure,
        EventNotFound,
        UserNotFound,
        OrganizationNotFound,
    }
}
