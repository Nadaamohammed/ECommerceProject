using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerce.Domain.Common;

public enum ErrorType
{
    Validation = 1, // 400
    NotFound = 2, // 404
    Conflict = 3, // 409
    UnAuthorized = 4, // 401
    Forbidden = 5, // 403
    Failure = 6 // 500
}
