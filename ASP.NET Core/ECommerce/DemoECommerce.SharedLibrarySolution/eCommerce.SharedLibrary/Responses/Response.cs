using System;
using System.Collections.Generic;
using System.Text;

namespace eCommerce.SharedLibrary.Responses
{
    public record Response(bool Flag = false, string Message = null!);
}
