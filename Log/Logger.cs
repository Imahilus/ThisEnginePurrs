using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

namespace Engine.Log;

public class Logger
{
    public enum Level
    {
        ALL, DEBUG, INFO, WARN, ERROR, FATAL
    }

    public const Level LogLevel = Level.ALL;

    private readonly Stack<string> _context = [];

    public void Log(Level level, string message)
    {
        if (level >= LogLevel)
        {
            LogWriter.Instance?.WriteLine(level + " - " + string.Join(" -> ", _context));
            LogWriter.Instance?.WriteLine("    " + message);
        }
    }


    public static void LogStatically(Level level, string message)
    {
        if (level >= LogLevel)
        {
            LogWriter.Instance?.WriteLine(level + " - No context");
            LogWriter.Instance?.WriteLine("    " + message);
        }
    }

    
    public void PushContext(string context)
    {
        _context.Push(context);
    }

    
    public void PopContext()
    {
        _context.Pop();
    }
    
    public void ClearContext()
    {
        _context.Clear();
    }
}