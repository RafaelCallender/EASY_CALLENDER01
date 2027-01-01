using System.Diagnostics;
using EASYPROJECT01.EASY_CALLENDER01.SERVICES.LINUX.LINUX_HELPER;

namespace EASYPROJECT01.EASY_CALLENDER01.SERVICES.LINUX.LINUX_MANAGER
{
    public class Linux_Manager01
    {

        private static Linux_Helper01 Linux_H01 = new Linux_Helper01();
        private static string[] output = new string[100];
        private static string[] error = new string[100];
        private static bool DeleteRemoteFolderbool_ = Linux_H01.RunCommand(Linux_Helper01.linux_OneDrive_array[(int)Linux_Helper01.linux_OneDrive01_index.DeleteRemoteFolder], out output[0], out error[0]);
        private static bool MakeRemoteFolderbool_ = Linux_H01.RunCommand(Linux_Helper01.linux_OneDrive_array[(int)Linux_Helper01.linux_OneDrive01_index.MakeRemoteFolder], out output[1], out error[1]);
        private static bool UploadToOneDrivebool_ = Linux_H01.RunCommand(Linux_Helper01.linux_OneDrive_array[(int)Linux_Helper01.linux_OneDrive01_index.UploadToOneDrive], out output[2], out error[2]);
        public static bool DeleteRemoteFolderbool = DeleteRemoteFolderbool_;
        public static bool MakeRemoteFolderbool = MakeRemoteFolderbool_;
        public static bool UploadToOneDrivebool = UploadToOneDrivebool_;
        public static string  DeleteRemoteFolderoutput = output[0];
        public static string MakeRemoteFolderoutput = output[1];
        public static string UploadToOneDriveoutput = output[2];
        public static string DeleteRemoteFoldererror = error[0];
        public static string MakeRemoteFoldererror = error[1];
        public static string UploadToOneDriveoerror = error[2];










    }
}