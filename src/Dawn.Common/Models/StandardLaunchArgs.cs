namespace Dawn.Common.Models;

public record StandardLaunchArgs
{
    public StandardLaunchArgs(IReadOnlyList<string> args, bool checkEnv)
    {
        RawArgs = args;
        CommandLine = string.Join(" ", args);
        CheckEnvironment = checkEnv;
        
        ExtendedLogging = Contains("Extended Logging");
        NoFileLogging = Contains("No File Logging");

        CustomSeqUrl = ExtractArgumentValue("SEQ URL");
        HasCustomSeqUrl = Uri.TryCreate(CustomSeqUrl, UriKind.Absolute, out _);

        if (!int.TryParse(ExtractArgumentValue("Bind To"), out var pid)) 
            return;
        
        ProcessBinding = pid;
        HasProcessBinding = true;
    }

    public IReadOnlyList<string> RawArgs { get; }
    public string CommandLine { get; init; }
    protected bool CheckEnvironment { get; }
    
    // Args
    
    /// Whether to log to a .log file in the App folder
    public bool NoFileLogging { get; }
    public bool ExtendedLogging { get; init; } // More verbose logging
    
    /// The target Url for Seq to send logs to
    public bool HasCustomSeqUrl { get; }
    public string CustomSeqUrl { get; }
    
    /// The process to bind to that when the bound pid exits, so does this process
    public bool HasProcessBinding { get; }
    public int ProcessBinding { get; }
    
    // Inversion
    public bool FileLogging => !NoFileLogging;
    
    // Methods

    protected string ExtractArgumentValue(string key) => ExtractArgumentValue(key, RawArgs, CheckEnvironment);
    protected bool Contains(string key) => Contains(key, RawArgs, CheckEnvironment);
    
    public static string ExtractArgumentValue(string argumentKey, IReadOnlyList<string> args, bool checkEnv = false)
    {
        argumentKey = ToKebabCase(argumentKey);
        var prefix = $"--{argumentKey}=";
        var rawArgument = args.FirstOrDefault(x => x.StartsWith(prefix, StringComparison.InvariantCultureIgnoreCase));

        if (checkEnv && string.IsNullOrWhiteSpace(rawArgument))
            return Environment.GetEnvironmentVariable(argumentKey) ?? string.Empty;

        var keyValue = rawArgument != null 
            ? rawArgument[prefix.Length..] 
            : string.Empty;

        return keyValue.Length > 1 ? keyValue : string.Empty;
    }

    public static bool Contains(string key, IReadOnlyList<string> cliArgs, bool checkEnv = false) => cliArgs.Contains($"--{key = ToKebabCase(key)}", StringComparer.InvariantCultureIgnoreCase) || (checkEnv && Environment.GetEnvironmentVariable(key) is not null);

    public static string ToKebabCase(string str) => str.ToLowerInvariant().Replace(' ', '-');
}