using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace ZkUtils;

[StackTraceHidden]
public static class Validate
{
    /// <summary>
    /// Throws an <see cref="ArgumentException"/> when <paramref name="condition"/> is false.
    /// </summary>
    /// <param name="condition">The condition that must evaluate to true.</param>
    /// <param name="memberName">The caller member name.</param>
    /// <param name="filePath">The caller source file path.</param>
    /// <param name="lineNumber">The caller source line number.</param>
    /// <param name="argExp">The expression passed to <paramref name="condition"/>.</param>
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

    /// <summary>
    /// Throws an <see cref="ArgumentException"/> with a custom message when <paramref name="condition"/> is false.
    /// </summary>
    /// <param name="condition">The condition that must evaluate to true.</param>
    /// <param name="messageFunc">Creates the additional exception message.</param>
    /// <param name="memberName">The caller member name.</param>
    /// <param name="filePath">The caller source file path.</param>
    /// <param name="lineNumber">The caller source line number.</param>
    /// <param name="argExp">The expression passed to <paramref name="condition"/>.</param>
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

    /// <summary>
    /// Throws an <see cref="ArgumentOutOfRangeException"/> when <paramref name="condition"/> is false.
    /// </summary>
    /// <param name="condition">The range condition that must evaluate to true.</param>
    /// <param name="memberName">The caller member name.</param>
    /// <param name="filePath">The caller source file path.</param>
    /// <param name="lineNumber">The caller source line number.</param>
    /// <param name="argExp">The expression passed to <paramref name="condition"/>.</param>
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

    /// <summary>
    /// Throws an <see cref="ArgumentOutOfRangeException"/> with a custom message when <paramref name="condition"/> is false.
    /// </summary>
    /// <param name="condition">The range condition that must evaluate to true.</param>
    /// <param name="messageFunc">Creates the additional exception message.</param>
    /// <param name="memberName">The caller member name.</param>
    /// <param name="filePath">The caller source file path.</param>
    /// <param name="lineNumber">The caller source line number.</param>
    /// <param name="argExp">The expression passed to <paramref name="condition"/>.</param>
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

    /// <summary>
    /// Throws an <see cref="InvalidOperationException"/> when <paramref name="condition"/> is false.
    /// </summary>
    /// <param name="condition">The state condition that must evaluate to true.</param>
    /// <param name="memberName">The caller member name.</param>
    /// <param name="filePath">The caller source file path.</param>
    /// <param name="lineNumber">The caller source line number.</param>
    /// <param name="argExp">The expression passed to <paramref name="condition"/>.</param>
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

    /// <summary>
    /// Throws an <see cref="InvalidOperationException"/> with a custom message when <paramref name="condition"/> is false.
    /// </summary>
    /// <param name="condition">The state condition that must evaluate to true.</param>
    /// <param name="messageFunc">Creates the additional exception message.</param>
    /// <param name="memberName">The caller member name.</param>
    /// <param name="filePath">The caller source file path.</param>
    /// <param name="lineNumber">The caller source line number.</param>
    /// <param name="argExp">The expression passed to <paramref name="condition"/>.</param>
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
