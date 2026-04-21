using PerfectEmployeeCRUDDotnet.Models.Enums;

namespace PerfectEmployeeCRUDDotnet.Models
{
    public class ApiResponse<T>
    {
        public AppStatusCode StatusCode { get; set; }
        public string Description { get; set; } = string.Empty;
        public T? Data { get; set; }

        public ApiResponse(AppStatusCode statusCode, string description, T? data = default)
        {
            StatusCode = statusCode;
            Description = description;
            Data = data;
        }

        public static ApiResponse<T> Success(T data, string description = "Success") 
            => new ApiResponse<T>(AppStatusCode.Success, description, data);

        public static ApiResponse<T> Error(AppStatusCode statusCode, string description) 
            => new ApiResponse<T>(statusCode, description);
    }
}
