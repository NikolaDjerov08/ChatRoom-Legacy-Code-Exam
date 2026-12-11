namespace ChatRoom.Services.Models
{
    /// <summary>
    /// Outcome of a service operation. Controllers translate it into an HTTP response.
    /// </summary>
    public enum OperationStatus
    {
        Success,
        RoomNotFound,
        UserNotFound,
        Forbidden,
        AlreadyMember,
        NotMember,
        CannotRemoveOwner,
    }
}
