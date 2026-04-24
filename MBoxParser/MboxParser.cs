using MimeKit;
using MimeKit.IO;
using System.Text.RegularExpressions;

namespace MBoxParser
{
    public class MboxParser
    {
        private readonly ILogger _logger;
        private readonly string _inputPath;
        private readonly string _outputPath;

        public MboxParser(string inputPath, string outputPath, ILogger logger)
        {
            _inputPath = inputPath;
            _outputPath = outputPath;
            _logger = logger;
        }

        public async Task ParseAsync()
        {
            if (!File.Exists(_inputPath))
            {
                _logger.LogError($"Input file not found: {_inputPath}");
                return;
            }

            Directory.CreateDirectory(_outputPath);
            _logger.LogInfo($"Parsing mbox file: {_inputPath}");
            _logger.LogInfo($"Output directory: {_outputPath}");

            try
            {
                int messageCount = 0;
                using (var stream = File.OpenRead(_inputPath))
                {
                    var parser = new MimeParser(stream, MimeFormat.Mbox);
                    MimeMessage? message;
                    while ((message = parser.ParseMessage()) != null)
                    {
                        try
                        {
                            await ProcessMessageAsync(message, messageCount);
                            messageCount++;
                        }
                        catch (Exception ex)
                        {
                            _logger.LogError($"Error parsing message {messageCount}: {ex.Message}");
                        }
                    }
                }

                _logger.LogInfo($"Successfully processed {messageCount} messages");
            }
            catch (Exception ex)
            {
                _logger.LogError($"Fatal error during parsing: {ex.Message}");
            }
        }

        private async Task ProcessMessageAsync(MimeMessage message, int index)
        {
            string subject = GetSafeSubject(message.Subject ?? $"NoSubject_{index}");
            string uniqueId = $"{index:D6}_{Guid.NewGuid().ToString().Substring(0, 8)}";
            string messageDir = Path.Combine(_outputPath, $"{message.Date.Year}{Path.DirectorySeparatorChar}{message.Date.Month:00}{Path.DirectorySeparatorChar}{message.Date:dd-HHmmss}_{subject}_{uniqueId}");

            try
            {
                Directory.CreateDirectory(messageDir);
                _logger.LogInfo($"Processing message {index + 1}: {subject}");

                // Save email content
                await SaveEmailContentAsync(message, messageDir);

                // Extract attachments
                await ExtractAttachmentsAsync(message, messageDir);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error processing message {index}: {ex.Message}");
            }
        }

        private async Task SaveEmailContentAsync(MimeMessage message, string messageDir)
        {
            var contentPath = Path.Combine(messageDir, "email.txt");

            using (var writer = File.CreateText(contentPath))
            {
                await writer.WriteLineAsync($"From: {message.From}");
                await writer.WriteLineAsync($"To: {message.To}");
                await writer.WriteLineAsync($"Cc: {message.Cc}");
                await writer.WriteLineAsync($"Subject: {message.Subject}");
                await writer.WriteLineAsync($"Date: {message.Date}");
                await writer.WriteLineAsync(new string('-', 80));
                await writer.WriteLineAsync();

                if (message.TextBody != null)
                {
                    await writer.WriteAsync(message.TextBody);
                }
                else if (message.HtmlBody != null)
                {
                    await writer.WriteAsync(message.HtmlBody);
                }
            }

            _logger.LogInfo($"Saved email content to {contentPath}");
        }

        private async Task ExtractAttachmentsAsync(MimeMessage message, string messageDir)
        {
            var attachments = message.Attachments.OfType<MimePart>();
            var fileNameCounts = new Dictionary<string, int>();

            foreach (var attachment in attachments)
            {
                string fileName = attachment.FileName;
                if (string.IsNullOrEmpty(fileName))
                {
                    fileName = $"attachment_{Guid.NewGuid().ToString().Substring(0, 8)}";
                }

                // Handle filename conflicts with sequence numbers
                if (fileNameCounts.ContainsKey(fileName))
                {
                    fileNameCounts[fileName]++;
                    string nameWithoutExtension = Path.GetFileNameWithoutExtension(fileName);
                    string extension = Path.GetExtension(fileName);
                    fileName = $"{nameWithoutExtension}_{fileNameCounts[fileName]}{extension}";
                }
                else
                {
                    fileNameCounts[fileName] = 0;
                }

                string attachmentPath = Path.Combine(messageDir, fileName);

                try
                {
                    using (var stream = File.Create(attachmentPath))
                    {
                        await attachment.Content.DecodeToAsync(stream);
                    }

                    _logger.LogInfo($"Extracted attachment: {fileName}");
                }
                catch (Exception ex)
                {
                    _logger.LogError($"Failed to extract attachment {fileName}: {ex.Message}");
                }
            }
        }

        private string GetSafeSubject(string subject)
        {
            // Remove invalid filesystem characters
            string invalidChars = new string(Path.GetInvalidFileNameChars()) + new string(Path.GetInvalidPathChars());
            string pattern = $"[{Regex.Escape(invalidChars)}]";
            string safe = Regex.Replace(subject, pattern, "_");

            // Limit length to 100 chars for directory names
            if (safe.Length > 100)
            {
                safe = safe.Substring(0, 100);
            }

            return safe.Trim();
        }
    }
}
