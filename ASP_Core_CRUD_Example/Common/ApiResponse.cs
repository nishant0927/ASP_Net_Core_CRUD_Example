namespace ASP_Core_CRUD_Example.Common
{
    public class ApiResponse<T>
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; } = string.Empty;
        public List<string> ErrorMessage { get; set; } = new();
        public T? Result { get; set; }
    }
}
