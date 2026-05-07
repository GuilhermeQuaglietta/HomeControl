using System;

namespace HomeControl.Core.Infrastructure.Repository
{
    [Serializable]
    public class EntityDifferentOwnerException : Exception
    {
        public EntityDifferentOwnerException(string message) : base(message)
        {
        }

        public EntityDifferentOwnerException(string message, Exception innerException)
            : base(message, innerException)
        {
        }

        public EntityDifferentOwnerException()
        {
        }
    }
}
