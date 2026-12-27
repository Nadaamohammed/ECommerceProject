using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerce.Domain.Common;

public class Result
{
    public Result(bool isSuccess, Error? error)
    {
        if (isSuccess && error is not null)
            throw new InvalidOperationException("Success result cannot have an error.");
        if(!isSuccess && error is null)
            throw new InvalidOperationException("Failure result must have an error.");
        IsSuccess = isSuccess;
        Error = error;
    }

    protected Result() { }
    public bool IsSuccess { get;  }
    public Error? Error { get; }
    public bool IsFailure => !IsSuccess;

    public static Result Success() 
        => new(true, null);
    public static Result Failure(Error error) 
        => new(false, error);
}

public class Result<TValue> : Result
{
    private Result(TValue value, bool isSuccess, Error? error)
        : base(isSuccess, error)
    { 

        Value = value;
    }
    public TValue? Value { get; }

    public static Result<TValue> Success(TValue value)
        => new(value, true, null);
    public new static Result<TValue> Failure(Error error)
        => new(default, false, error);
}
