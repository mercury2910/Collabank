using System;

namespace Collateral.gAMSPro.Utils
{
    public sealed record Error(string Code, string? Description = null)
    {
        public static readonly Error None = new(string.Empty);
    }

    public class ResultDto : ResultBase
    {
        public string Id { get; set; }
        public string Ids { get; set; }
    }

    public class Result : ResultDto
    {
        private Result(bool isSuccess, Error error, int? id, string ids)
        {
            // Validate the error state.
            if (isSuccess && error != Error.None || !isSuccess && error == Error.None)
            {
                throw new ArgumentException("Invalid error", nameof(error));
            }

            // Set the Result and Ids properties based on the success state.
            if (!isSuccess)
            {
                Result = "-1";
                ErrorDesc = error.Description;
            }
            else
            {
                Id = id?.ToString() ?? Id;
                Ids = !string.IsNullOrEmpty(ids.ToString()) ? ids : Ids;
                Result = "0";
            }
        }

        private Error Error { get; }
        public static Result Success(int? id = null, string ids = "") => new(true, Error.None, id, ids);
        public static Result Failure(Error error) => new(false, error, null, null);
    }



}
