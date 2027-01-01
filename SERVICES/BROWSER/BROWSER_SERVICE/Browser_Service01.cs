using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using System.Net.Http;
using System.Threading.Tasks;
using EASYPROJECT01.EASY_CALLENDER01.SERVICES.BROWSER.BROWSER_MANGER;
using Microsoft.Playwright;
using System;
using System.Diagnostics;
using System.IO;
using EASYPROJECT01.EASY_CALLENDER01.SERVICES.FILES.FILE_HELPER;

namespace EASYPROJECT01.EASY_CALLENDER01.SERVICES.BROWSER.BROWSER_SERVICE
{
    public class Browser_Service01
    {

        private static Browser_Manager Browser_M01 = new Browser_Manager();
        public static async Task<string> open_turboscribe01(string youtubeUrl)
        {
            using var playwright = await Playwright.CreateAsync();

            await using var browser = await playwright.Chromium.LaunchAsync(
                new BrowserTypeLaunchOptions
                {
                    Headless = false
                });

            var page = await browser.NewPageAsync();

            await page.GotoAsync(
                "https://turboscribe.ai/downloader/youtube/video/free");

            // Locate the YouTube URL input.
            var urlInput = page.Locator("input").First;

            await urlInput.FillAsync(youtubeUrl);

            // Locate and click Download.
            await page.GetByRole(
                AriaRole.Button,
                new PageGetByRoleOptions { Name = "Download" }
            ).ClickAsync();

            return "TurboScribe opened and download request submitted.";
        }



        public async Task<string> download_video01(string input)
        {
            try
            {
                // 1. Validate input
                if (string.IsNullOrWhiteSpace(input))
                    return "ERROR: YouTube URL or video ID is empty.";

                input = input.Trim();

                bool isUrl = input.StartsWith("http://", StringComparison.OrdinalIgnoreCase) ||
                             input.StartsWith("https://", StringComparison.OrdinalIgnoreCase);
                if (!isUrl && (input.Length != 11 ||
                               input.Any(character =>
                                   !char.IsAsciiLetterOrDigit(character) &&
                                   character != '_' &&
                                   character != '-')))
                {
                    return "ERROR: Enter a YouTube URL or an 11-character video ID.";
                }

                string url = isUrl
                    ? input
                    : $"https://www.youtube.com/watch?v={Uri.EscapeDataString(input)}";

                if (!Uri.TryCreate(url, UriKind.Absolute, out Uri? uri))
                    return "ERROR: Invalid URL.";

                string host = uri.Host.ToLowerInvariant();

                if (host != "youtube.com" &&
                    host != "www.youtube.com" &&
                    host != "m.youtube.com" &&
                    host != "youtu.be" &&
                    host != "www.youtube.com")
                {
                    return "ERROR: This is not a supported YouTube URL.";
                }

                // 2. Create download folder
                string downloadFolder =File_Helper01.MoviesDirectory01_LocalApplicationData
                ;

                Directory.CreateDirectory(downloadFolder);

                // 3. Configure yt-dlp
                ProcessStartInfo startInfo = new ProcessStartInfo
                {
                    FileName = "yt-dlp",
                    WorkingDirectory = downloadFolder,
                    UseShellExecute = false,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    CreateNoWindow = true
                };

                string userLocalBin = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
                    ".local",
                    "bin");
                if (Directory.Exists(userLocalBin))
                {
                    string currentPath = startInfo.Environment["PATH"] ?? string.Empty;
                    string[] pathEntries = currentPath.Split(Path.PathSeparator);
                    if (!pathEntries.Contains(userLocalBin, StringComparer.Ordinal))
                    {
                        startInfo.Environment["PATH"] = string.IsNullOrEmpty(currentPath)
                            ? userLocalBin
                            : $"{userLocalBin}{Path.PathSeparator}{currentPath}";
                    }
                }

                startInfo.ArgumentList.Add("-f");
                startInfo.ArgumentList.Add("bestvideo+bestaudio/best");

                startInfo.ArgumentList.Add("--merge-output-format");
                startInfo.ArgumentList.Add("mp4");

                startInfo.ArgumentList.Add("-o");
                startInfo.ArgumentList.Add(
                    Path.Combine(downloadFolder, "%(title)s.%(ext)s")
                );

                startInfo.ArgumentList.Add("--no-playlist");

                // Print the actual downloaded file path
                startInfo.ArgumentList.Add("--print");
                startInfo.ArgumentList.Add("after_move:filepath");

                startInfo.ArgumentList.Add(uri.ToString());

                // 4. Start download
                using Process process = new Process
                {
                    StartInfo = startInfo
                };

                process.Start();

                Task<string> outputTask =
                    process.StandardOutput.ReadToEndAsync();

                Task<string> errorTask =
                    process.StandardError.ReadToEndAsync();

                await process.WaitForExitAsync();

                string output = await outputTask;
                string error = await errorTask;

                // 5. Check process result
                if (process.ExitCode != 0)
                {
                    return
                        $"DOWNLOAD FAILED!\n" +
                        $"Exit Code: {process.ExitCode}\n" +
                        $"Error: {error}\n" +
                        $"Output: {output}";
                }

                // 6. Find downloaded file
                string? downloadedFile = output
                    .Split('\n', StringSplitOptions.RemoveEmptyEntries)
                    .Select(x => x.Trim())
                    .LastOrDefault(x => File.Exists(x));

                if (string.IsNullOrEmpty(downloadedFile))
                {
                    return
                        "ERROR: yt-dlp finished, but the downloaded file " +
                        "could not be located.\n" + output;
                }

                // 7. Verify file
                FileInfo fileInfo = new FileInfo(downloadedFile);

                if (fileInfo.Length == 0)
                    return "ERROR: Downloaded file is empty.";

                // 8. Return success
                return
                    "SUCCESS: VIDEO DOWNLOADED!\n\n" +
                    $"File Name: {fileInfo.Name}\n" +
                    $"Location: {fileInfo.FullName}\n" +
                    $"Size: {fileInfo.Length / 1024.0 / 1024.0:F2} MB";

            }
            catch (Exception ex)
            {
                return
                    $"DOWNLOAD ERROR: {ex.GetType().Name}\n" +
                    ex.Message;
            }
        }
    }
}

