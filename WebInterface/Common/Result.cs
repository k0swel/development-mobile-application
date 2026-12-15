using System;

namespace Common;

public record Result<ErrorE> where ErrorE : struct, Enum
{
	public ErrorE? Error { get; init; }
	private Result(ErrorE? error = null)
	{
		Error = error;
	}
	public static Result<ErrorE> Success()
	{
		return new();
	}
	public static Result<ErrorE> Failure(ErrorE reason)
	{
		return new(reason);
	}
}
