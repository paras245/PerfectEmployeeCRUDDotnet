namespace PerfectEmployeeCRUDDotnet.Models.Enums
{
    public enum AppStatusCode
    {
        Success = 200,
        Created = 201,
        Accepted = 202,
        NoContent = 204,
        BadRequest = 400,
        Unauthorized = 401,
        Forbidden = 403,
        NotFound = 404,
        ValidationError = 422,
        InternalServerError = 500
    }
}
