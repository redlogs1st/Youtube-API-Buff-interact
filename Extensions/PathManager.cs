using Microsoft.Win32;
using System.IO;

namespace YoutubeAPI_CommentLike.Extensions
{
    public class PathManager
    {
        private static string _baseDirectory = string.Empty;

        // Constructor to initialize the root directory
        public PathManager(string baseDirectory)
        {
            if (string.IsNullOrEmpty(baseDirectory))
            {
                throw new ArgumentException("Base directory cannot be null or empty", nameof(baseDirectory));
            }

            _baseDirectory = baseDirectory;
        }

        public static string GetFullPath(string relativePath)
        {
            if (string.IsNullOrEmpty(relativePath))
            {
                throw new ArgumentException("Relative path cannot be null or empty", nameof(relativePath));
            }

            return Path.Combine(_baseDirectory, relativePath);
        }

        public static bool DirectoryExists(string relativeDirectoryPath)
        {
            string fullPath = GetFullPath(relativeDirectoryPath);
            return Directory.Exists(fullPath);
        }

  
        public static void CreateDirectory(string relativeDirectoryPath)
        {
            if (!Directory.Exists(relativeDirectoryPath))
            {
                Directory.CreateDirectory(relativeDirectoryPath);
            }
        }
        public string GetFileName(string relativeFilePath)
        {
            return Path.GetFileName(relativeFilePath);
        }


        public string GetFileExtension(string relativeFilePath)
        {
            return Path.GetExtension(relativeFilePath);
        }



        public string ChangeFileExtension(string relativeFilePath, string newExtension)
        {
            string fullPath = GetFullPath(relativeFilePath);
            return Path.ChangeExtension(fullPath, newExtension);
        }

        public static string? SelectFolder(string rememberPath)
        {
            var dialog = new System.Windows.Forms.FolderBrowserDialog();
            dialog.InitialDirectory = rememberPath;
            var result = dialog.ShowDialog();
            if (result == System.Windows.Forms.DialogResult.OK && !string.IsNullOrWhiteSpace(dialog.SelectedPath))
            {
                return dialog.SelectedPath;
            }
            return null;
        }

        public static string? GetFileName(string path, string filter = "All Files|*.*")
        {
            var openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = filter;
            openFileDialog.InitialDirectory = path;
            bool? result = openFileDialog.ShowDialog();
            if (result == true)
            {
                return openFileDialog.FileName;
            }
            return null;
        }

        public static string? GetDataFolder()
        {
            var path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "YoutubeServicesTool");
            if (!Directory.Exists(path))
            {
                CreateDirectory(path);
            }
            return path;
        }


    }
}
