using Aurora.Logger.Models;
using Microsoft.Extensions.Logging;
using Serilog.Context;
using System.Runtime.CompilerServices;
using Aurora.Logger.Helpers;

namespace Aurora.Logger.Services;


public class AuroraLogger(
    ILogger<AuroraLogger> logger,
    AuroraLogSettings options) : IAuroraLogger
{
    // متد کمکی برای اجرای منطق اصلی لاگ (فقط یک بار نوشته می‌شود)
    private void LogInternal(
        LogLevel level,
        string message,
        Exception exception = null,
        [CallerFilePath] string filePath = "",
        [CallerLineNumber] int lineNumber = 0,
        [CallerMemberName] string memberName = "")
    {

        if (!options.IsEnabled || !logger.IsEnabled(level)) return;

        var className = Path.GetFileNameWithoutExtension(filePath);

        using var sourceScope = new SourceInfoScope(
            LogContext.PushProperty("SourceClass", className),
            LogContext.PushProperty("SourceLine", lineNumber),
            LogContext.PushProperty("SourceMember", memberName)
        );

        logger.Log(level, exception, "{Message}", message);

    }

    // متد کمکی برای اجرای منطق اصلی لاگ (فقط یک بار نوشته می‌شود)
    private void LogInternal<TLogModel>(
        LogLevel level,
        string message,
        TLogModel log = default,
        Exception exception = null,
        [CallerFilePath] string filePath = "",
        [CallerLineNumber] int lineNumber = 0,
        [CallerMemberName] string memberName = "")
    {
        if (!options.IsEnabled || !logger.IsEnabled(level)) return;

        var className = Path.GetFileNameWithoutExtension(filePath);

        using var sourceScope = new SourceInfoScope(
            LogContext.PushProperty("SourceClass", className),
            LogContext.PushProperty("SourceLine", lineNumber),
            LogContext.PushProperty("SourceMember", memberName)
        );

        // اگر مدل داده وجود داشته باشد، Propertyهای آن را اضافه کن
        using (log.PushProperties())
        {
            logger.Log(level, exception, "{Message}", message);
        }
    }

    // --- متدهای جنریک با مدل اختیاری ---
    public void LogTrace<TLogModel>(string message, TLogModel log = default, [CallerFilePath] string filePath = "", [CallerLineNumber] int lineNumber = 0, [CallerMemberName] string memberName = "")
        => LogInternal(LogLevel.Trace, message, log, filePath: filePath, lineNumber: lineNumber, memberName: memberName);

    public void LogDebug<TLogModel>(string message, TLogModel log = default, [CallerFilePath] string filePath = "", [CallerLineNumber] int lineNumber = 0, [CallerMemberName] string memberName = "")
        => LogInternal(LogLevel.Debug, message, log, filePath: filePath, lineNumber: lineNumber, memberName: memberName);

    public void LogInfo<TLogModel>(string message, TLogModel log = default, [CallerFilePath] string filePath = "", [CallerLineNumber] int lineNumber = 0, [CallerMemberName] string memberName = "")
        => LogInternal(LogLevel.Information, message, log, filePath: filePath, lineNumber: lineNumber, memberName: memberName);

    public void LogWarning<TLogModel>(string message, TLogModel log = default, [CallerFilePath] string filePath = "", [CallerLineNumber] int lineNumber = 0, [CallerMemberName] string memberName = "")
        => LogInternal(LogLevel.Warning, message, log, filePath: filePath, lineNumber: lineNumber, memberName: memberName);

    public void LogError<TLogModel>(string message, TLogModel log = default, Exception exception = null, [CallerFilePath] string filePath = "", [CallerLineNumber] int lineNumber = 0, [CallerMemberName] string memberName = "")
        => LogInternal(LogLevel.Error, message, log, exception, filePath, lineNumber, memberName);

    public void LogCritical<TLogModel>(string message, TLogModel log = default, Exception exception = null, [CallerFilePath] string filePath = "", [CallerLineNumber] int lineNumber = 0, [CallerMemberName] string memberName = "")
        => LogInternal(LogLevel.Critical, message, log, exception, filePath, lineNumber, memberName);

    // --- متدهای Overload شده (فقط پیام/استثنا) ---
    public void LogTrace(string message, [CallerFilePath] string filePath = "", [CallerLineNumber] int lineNumber = 0, [CallerMemberName] string memberName = "")
        => LogInternal(LogLevel.Trace, message, filePath: filePath, lineNumber: lineNumber, memberName: memberName);

    public void LogDebug(string message, [CallerFilePath] string filePath = "", [CallerLineNumber] int lineNumber = 0, [CallerMemberName] string memberName = "")
        => LogInternal(LogLevel.Debug, message, filePath: filePath, lineNumber: lineNumber, memberName: memberName);

    public void LogInfo(string message, [CallerFilePath] string filePath = "", [CallerLineNumber] int lineNumber = 0, [CallerMemberName] string memberName = "")
        => LogInternal(LogLevel.Information, message, filePath: filePath, lineNumber: lineNumber, memberName: memberName);

    public void LogWarning(string message, [CallerFilePath] string filePath = "", [CallerLineNumber] int lineNumber = 0, [CallerMemberName] string memberName = "")
        => LogInternal(LogLevel.Warning, message, filePath: filePath, lineNumber: lineNumber, memberName: memberName);

    public void LogError(string message, Exception exception = null, [CallerFilePath] string filePath = "", [CallerLineNumber] int lineNumber = 0, [CallerMemberName] string memberName = "")
        => LogInternal(LogLevel.Error, message, exception: exception, filePath: filePath, lineNumber: lineNumber, memberName: memberName);

    public void LogCritical(string message, Exception exception = null, [CallerFilePath] string filePath = "", [CallerLineNumber] int lineNumber = 0, [CallerMemberName] string memberName = "")
        => LogInternal(LogLevel.Critical, message, exception: exception, filePath: filePath, lineNumber: lineNumber, memberName: memberName);


}