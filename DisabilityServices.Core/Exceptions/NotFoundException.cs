using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DisabilityServices.Core.Exceptions
{
    public class NotFoundException : Exception
    {
        public NotFoundException() { }

        public NotFoundException(string message) : base(message) { }

        public NotFoundException(string entity, object key)
            : base($"{entity} with key '{key}' was not found") { }

        public NotFoundException(string message, Exception innerException)
            : base(message, innerException) { }
    }
}
