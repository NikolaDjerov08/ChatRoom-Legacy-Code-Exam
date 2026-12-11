namespace ChatRoom.Services.Models
{
    /// <summary>
    /// Outcome of a service operation that returns data on success.
    /// </summary>
    public sealed class OperationResult<T>
        where T : class
    {
        private OperationResult(OperationStatus status, T? value)
        {
            this.Status = status;
            this.Value = value;
        }

        public OperationStatus Status { get; }

        public T? Value { get; }

        public bool IsSuccess => this.Status == OperationStatus.Success;

        public static OperationResult<T> Success(T value)
            => new(OperationStatus.Success, value);

        public static OperationResult<T> Failure(OperationStatus status)
        {
            if (status == OperationStatus.Success)
            {
                throw new ArgumentException("A failure needs a non-success status.", nameof(status));
            }

            return new(status, null);
        }
    }
}
