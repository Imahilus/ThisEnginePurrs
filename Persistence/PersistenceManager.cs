using System;
using System.IO;
using System.IO.IsolatedStorage;
using Engine.Log;

namespace Engine.Persistence;

public class PersistenceManager
{
    private readonly IsolatedStorageFile _storage;
    private readonly Logger _logger = new Logger();
    
    
    public PersistenceManager()
    {
        _storage = IsolatedStorageFile.GetUserStoreForApplication();
        _logger.PushContext("PersistenceManager");
    }

    
    public void Store(string filePath, string content)
    {
        //todo: fix, doing a straight return to avoid log exceptions 
        return;
        try
        {
            if (filePath.Contains('/'))
            {
                int index = filePath.LastIndexOf('/');
                string directoryPath = filePath.Substring(0, index);
                _storage.CreateDirectory(directoryPath);
            }
            IsolatedStorageFileStream fileStream = _storage.OpenFile(filePath, FileMode.OpenOrCreate, FileAccess.Write, FileShare.None);
            StreamWriter writer = new StreamWriter(fileStream);
            writer.Write(content);
            writer.Flush();
            _storage.CreateFile(filePath);
            fileStream.Close();
        }
        catch (Exception exception)
        {
            _logger.Log(Logger.Level.FATAL ,"Exception trying to Store '" + filePath + "'; exception was: '"+ exception + "'.");
        }
    }


    public string Load(string filePath)
    {
        try
        {
            IsolatedStorageFileStream fileStream = _storage.OpenFile(filePath, FileMode.Open, FileAccess.Read, FileShare.None);
            StreamReader reader = new StreamReader(fileStream);
            string content = reader.ReadToEnd();
            fileStream.Close();
            return content;
        }
        catch (Exception exception)
        {
            _logger.Log(Logger.Level.FATAL, "Exception trying to Load '" + filePath + "'; exception was: '" + exception + "'.");
        }
        return "";
    }
}