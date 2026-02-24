internal class Program
{
    private static void Main(string[] args)
    {
        // Uncomment one at a time to see different approaches
        // BasicFileUsage();
        FileStreams();
    }

    private static void FileStreams()
    {
        // AppContext.BaseDirectory = the folder where the app is currently running
        // In development, this is usually: bin/Debug/netX.X/
        var folderPath = Path.Combine(AppContext.BaseDirectory, "logs");

        // Always ensure the folder exists before writing files
        // CreateDirectory does nothing if the folder already exists
        Directory.CreateDirectory(folderPath);

        var fullPath = Path.Combine(folderPath, "logs.txt");

        // FileStream = low-level connection to a file (works with bytes)
        // FileMode.Append = open the file if it exists, otherwise create it,
        // and write new content at the end
        using var stream = new FileStream(fullPath, FileMode.Append);

        // StreamWriter = converts text into bytes and writes to the stream
        using var writer = new StreamWriter(stream);

        // Write 100 lines into the file
        for (int i = 0; i < 100; i++)
        {
            writer.WriteLine(i);
        }

        // "using" ensures the file is properly closed after writing.
        // This prevents file locks and resource leaks.
    }

    private static void BasicFileUsage()
    {
        // Shows where the app is running from
        Console.WriteLine("BaseDirectory: " + AppContext.BaseDirectory);
        Console.WriteLine("CurrentDirectory: " + Environment.CurrentDirectory);

        // -------------------------------
        // HIGH-LEVEL FILE METHODS
        // -------------------------------

        // Writing directly using the File class (simple approach)

        var basePath = AppContext.BaseDirectory;
        var fileName = "text.txt";
        var binPath = Path.Combine(basePath, fileName);

        // WriteAllText = creates or replaces the file
        File.WriteAllText(binPath, "Hello");

        var lines = new List<string>()
        {
            "Hello",
            "World"
        };

        // WriteAllLines = replaces file and writes multiple lines
        File.WriteAllLines(binPath, lines);

        // AppendAllText = adds text to the end of an existing file
        File.AppendAllText(binPath, "Bob!");

        // ReadAllText = reads entire file content as a string
        var readText = File.ReadAllText(binPath);

        Console.WriteLine(readText);

        // -------------------------------
        // WRITING TO A USER FOLDER
        // -------------------------------

        // SpecialFolder gives OS-defined locations (like Documents)
        var myDocsPath = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);

        var folderName = "nicks-logs";
        var file = "logs.txt";

        // Combine paths safely (avoids manual string slashes)
        var logsFolder = Path.Combine(myDocsPath, folderName);

        // Ensure folder exists
        Directory.CreateDirectory(logsFolder);

        var fullPath = Path.Combine(logsFolder, file);
        Console.WriteLine("Writing to: " + fullPath);

        // Append a line into the user's Documents folder
        File.AppendAllText(fullPath, "Hello World\n");

        var text = File.ReadAllText(fullPath);
        Console.WriteLine(text);

        // -------------------------------
        // READING DIRECTORY CONTENT
        // -------------------------------

        // DirectoryInfo represents a folder on disk
        var foldersInMyDocs = new DirectoryInfo(myDocsPath).GetDirectories();

        // Loop through all subfolders in Documents
        foreach (var folder in foldersInMyDocs)
        {
            File.AppendAllText(fullPath, folder.Name + "\n");
        }
    }
}