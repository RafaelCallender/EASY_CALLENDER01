using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using EASYPROJECT01.EASY_CALLENDER01.SERVICES.FILES.FILE_MANAGER;
using EASYPROJECT01.EASY_CALLENDER01.SERVICES.FILES.FILE_HELPER;
using EASYPROJECT01.EASY_CALLENDER01.SERVICES.FILES.FILE_SERVICES;

namespace EASYPROJECT01.EASY_CALLENDER01.SERVICES.VIDEO.VIDEO_SERVICES
{
    public class Video_Services01
    {
        private static string fileName = string.Empty;
        public void play_web_video(IUrlHelper urlHelper, string input, string title, string Name, string videourl, string label, out string output)
        {
            fileName = input.Trim();
            title = Path.GetFileNameWithoutExtension(fileName);
            Name = Path.GetFileName(fileName);
            label = title;
            videourl = urlHelper.Page(
                pageName: null,
                pageHandler: "Video",
                values: new { fileName })
                ?? throw new InvalidOperationException("Could not generate the video URL.");
            output = $"Video ready: {Name}";


        }
        public IActionResult OnGetVideo(string? fileName)
        {
            string contentType = GetVideoContentType(fileName.Trim());
            string videoPath = Path.Combine(File_Helper01.movieDirectory, fileName.Trim());
            return new PhysicalFileResult(videoPath, contentType)
            {
                EnableRangeProcessing = true
            };
        }
        private static string GetVideoContentType(string fileName)
        {
            return Path.GetExtension(fileName).ToLowerInvariant() switch
            {
                ".mp4" => "video/mp4",
                ".webm" => "video/webm",
                ".ogg" => "video/ogg",
                _ => ""
            };
        }

    }
}
