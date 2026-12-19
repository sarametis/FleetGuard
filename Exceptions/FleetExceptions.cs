namespace FleetGuard.Exceptions;

public class FleetException : Exception
{
    public FleetException(string message) : base(message) { }
    public FleetException(string message, Exception inner) : base(message, inner) { }
}

public class DuplicatePlateException : FleetException
{
    public DuplicatePlateException(string plate)
        : base($"'{plate}' plakalı bir araç zaten kayıtlı.") { }
}

public class DuplicateOwnerException : FleetException
{
    public DuplicateOwnerException(string nationalId)
        : base($"{nationalId} T.C. kimlik numaralı bir üye zaten kayıtlı.") { }
}

public class InvalidMileageException : FleetException
{
    public InvalidMileageException(string message) : base(message) { }
}

public class InvalidStatusChangeException : FleetException
{
    public InvalidStatusChangeException(string message) : base(message) { }
}

public class DatabaseException : FleetException
{
    public DatabaseException(string message, Exception inner) : base(message, inner) { }
}