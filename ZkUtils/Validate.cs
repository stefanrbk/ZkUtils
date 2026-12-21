using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace ZkUtils;

[StackTraceHidden]
public static class Validate
{
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void Argument(
        [DoesNotReturnIf(false)] bool condition,
        [CallerMemberName] string memberName = "",
        [CallerFilePath] string filePath = "",
        [CallerLineNumber] int lineNumber = 0,
        [CallerArgumentExpression("condition")] string argExp = "")
    {
        if (!condition)
            throw new ArgumentException($"`{argExp}` was false. {memberName}, line {lineNumber} in file {filePath}");
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void Argument(
        [DoesNotReturnIf(false)] bool condition,
        Func<string> messageFunc,
        [CallerMemberName] string memberName = "",
        [CallerFilePath] string filePath = "",
        [CallerLineNumber] int lineNumber = 0,
        [CallerArgumentExpression("condition")] string argExp = "")
    {
        if (!condition)
            throw new ArgumentException($"`{argExp}` was false. {memberName}, line {lineNumber} in file {filePath}: {messageFunc()}");
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void ArgumentRange(
        [DoesNotReturnIf(false)] bool condition,
        [CallerMemberName] string memberName = "",
        [CallerFilePath] string filePath = "",
        [CallerLineNumber] int lineNumber = 0,
        [CallerArgumentExpression("condition")] string argExp = "")
    {
        if (!condition)
            throw new ArgumentOutOfRangeException($"`{argExp}` was false. {memberName}, line {lineNumber} in file {filePath}");
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void ArgumentRange(
        [DoesNotReturnIf(false)] bool condition,
        Func<string> messageFunc,
        [CallerMemberName] string memberName = "",
        [CallerFilePath] string filePath = "",
        [CallerLineNumber] int lineNumber = 0,
        [CallerArgumentExpression("condition")] string argExp = "")
    {
        if (!condition)
            throw new ArgumentOutOfRangeException($"`{argExp}` was false. {memberName}, line {lineNumber} in file {filePath}: {messageFunc()}");
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void State(
        [DoesNotReturnIf(false)] bool condition,
        [CallerMemberName] string memberName = "",
        [CallerFilePath] string filePath = "",
        [CallerLineNumber] int lineNumber = 0,
        [CallerArgumentExpression("condition")] string argExp = "")
    {
        if (!condition)
            throw new InvalidOperationException($"`{argExp}` was false. {memberName}, line {lineNumber} in file {filePath}");
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void State(
        [DoesNotReturnIf(false)] bool condition,
        Func<string> messageFunc,
        [CallerMemberName] string memberName = "",
        [CallerFilePath] string filePath = "",
        [CallerLineNumber] int lineNumber = 0,
        [CallerArgumentExpression("condition")] string argExp = "")
    {
        if (!condition)
            throw new InvalidOperationException($"`{argExp}` was false. {memberName}, line {lineNumber} in file {filePath}: {messageFunc()}");
    }
}
