using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Exceptions
{
    public class ConflictException(string message) : Exception(message)
    {
    }
}
