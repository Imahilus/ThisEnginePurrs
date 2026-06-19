using System;

namespace Engine.Log;

public class LogWriter
{
    public static LogWriter Instance;


    public LogWriter(string fileName)
    {
        Instance = this;
    }


    public void Open()
    {
        
    }


    public void Close()
    {
        
    }


    public void WriteLine(string message)
    {
        Console.WriteLine(message);
    }
}