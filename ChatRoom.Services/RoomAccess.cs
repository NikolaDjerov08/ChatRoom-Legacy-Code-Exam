using ChatRoom.Services.Models;

namespace ChatRoom.Services
{
    internal static class RoomAccess
    {
        /// <summary>Checks that the room exists and that the user owns it.</summary>
        public static OperationStatus CheckOwnership(Data.ChatRoom? room, string userId)
        {
            if (room is null)
            {
                return OperationStatus.RoomNotFound;
            }

            return room.OwnerId == userId ? OperationStatus.Success : OperationStatus.Forbidden;
        }
    }
}
