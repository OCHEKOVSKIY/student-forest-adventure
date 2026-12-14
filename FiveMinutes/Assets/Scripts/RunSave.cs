using System;
using System.IO;
using System.Collections.Generic;
using System.Security.Cryptography;

public class RunSave
{
    readonly List<byte> history = new List<byte>();
    public Battle Game { get; }
    public RunSave(int seed)
    {
        history.Add((byte)seed);
        Game=new Battle((byte)seed);
    }

    public bool Send(int command)
    {
        if (!Game.Input(command)) return false;
        history.Add((byte)command);
        return true;
    }

    // Правила детерминированы. Повтор команд восстанавливает и память врагов.
    string Encode()
    {
        byte[] data = history.ToArray();
        using (var hash = SHA256.Create())
            return "FM3:" + Convert.ToBase64String(hash.ComputeHash(data)) + ":" + Convert.ToBase64String(data);
    }

    public void Write(string path)
    {
        File.WriteAllText(path + ".tmp", Encode());
        if (File.Exists(path)) File.Replace(path + ".tmp",path,path + ".bak");
        else File.Move(path + ".tmp",path);
    }

    public static RunSave Read(string path)
    {
        string raw = File.ReadAllText(path);
        string[] parts = raw.Split(':');
        if (parts.Length != 3 || parts[0] != "FM3") throw new InvalidDataException();
        var data=Convert.FromBase64String(parts[2]);
        var run = new RunSave(data[0]);
        for (int i=1;i<data.Length;i++)
            if (!run.Send(data[i])) throw new InvalidDataException();
        if (run.Encode() != raw) throw new InvalidDataException();
        return run;
    }
}
