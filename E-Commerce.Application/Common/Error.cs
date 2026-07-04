using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace E_Commerce.Application.Common
{
   
    public sealed record Error(string code, string description, ErrorType Type = ErrorType.Failure)
    {
                public static Error Failure(
        string code = "General.Failure",
        string description = "A General Failure Has Occurred")
        => new(code, description, ErrorType.Failure);

                public static Error Validation(
                    string code = "General.Validation",
                    string description = "A Validation Error Has Occurred")
                    => new(code, description, ErrorType.Validation);

                public static Error NotFound(
                    string code = "General.NotFound",
                    string description = "The Requested Resource Was Not Found")
                    => new(code, description, ErrorType.NotFound);

                public static Error Conflict(
                    string code = "General.Conflict",
                    string description = "A Conflict Has Occurred")
                    => new(code, description, ErrorType.Conflict);

                public static Error Unauthorized(
                    string code = "General.Unauthorized",
                    string description = "Unauthorized Access")
                    => new(code, description, ErrorType.Unauthorized);

                public static Error Forbidden(
                    string code = "General.Forbidden",
                    string description = "Access Is Forbidden")
                    => new(code, description, ErrorType.Forbidden);

            public static Error InvalidCredtials(
                    string code = "General.InvalidCredtials",
                    string description = "Access Is Forbidden")
                    => new(code, description, ErrorType.InvalidCredtials);

    }
}
