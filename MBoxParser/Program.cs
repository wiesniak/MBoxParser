namespace MBoxParser
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            if (args.Length < 2)
            {
                Console.WriteLine("Usage: MBoxParser <input_mbox_file> <output_directory>");
                Console.WriteLine("  input_mbox_file: Path to the mbox file to parse");
                Console.WriteLine("  output_directory: Directory where emails will be extracted");
                return;
            }

            string inputFile = args[0];
            string outputDir = args[1];

            // Create composite logger (console + file)
            string logFile = Path.Combine(outputDir, "mbox_parser.log");
            ILogger logger = new CompositeLogger(
                new ConsoleLogger(),
                new FileLogger(logFile)
            );

            logger.LogInfo("MBox Parser started");
            logger.LogInfo($"Input: {inputFile}");
            logger.LogInfo($"Output: {outputDir}");

            var parser = new MboxParser(inputFile, outputDir, logger);
            await parser.ParseAsync();

            logger.LogInfo("MBox Parser completed");
        }
    }
}

