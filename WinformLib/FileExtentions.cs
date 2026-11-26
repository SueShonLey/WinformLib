using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WinformLib
{
    public class FileExtentions
    {
        /// <summary>
        /// 弹出文件夹选择框
        /// </summary>
        /// <returns></returns>
        public static string PopUpFolder()
        {
            using (var dialog = new FolderBrowserDialog())
            {
                DialogResult result = dialog.ShowDialog();
                if (result == DialogResult.OK && !string.IsNullOrWhiteSpace(dialog.SelectedPath))
                {
                    // 用户选择了一个有效的文件夹路径
                    string path = dialog.SelectedPath;
                    return path;

                }
                return string.Empty;
            }
        }

        /// <summary>
        /// 弹出文件选择框（单选）
        /// </summary>
        /// <returns></returns>
        public static FileInfoEntity PopUpFile(string limit = "")//例如"PDF Files (*.pdf)|*.pdf"
        {
            return PopUpMutiFile(limit, false).FirstOrDefault() ?? new FileInfoEntity();
        }

        /// <summary>
        /// 弹出文件选择框（多选）
        /// </summary>
        /// <returns></returns>
        public static List<FileInfoEntity> PopUpMutiFile(string limit = "", bool isMultiSelect = true)
        {
            using (var dialog = new OpenFileDialog())
            {
                // 设置为允许多选 （如果是单选则注释掉下面的代码）
                dialog.Multiselect = isMultiSelect;

                if (!string.IsNullOrEmpty(limit))
                {
                    // 设置过滤器，只显示 .pdf 文件
                    dialog.Filter = limit;//例如"PDF Files (*.pdf)|*.pdf"
                }


                // 显示文件选择对话框
                DialogResult result = dialog.ShowDialog();

                // 如果用户选择了文件并点击了“确定”
                List<FileInfoEntity> data = new List<FileInfoEntity>();
                if (result == DialogResult.OK)
                {
                    // 获取用户选择的所有文件路径
                    string[] selectedFiles = dialog.FileNames;

                    // 遍历并处理每个选择的文件
                    foreach (var file in selectedFiles)
                    {
                        var fileDetail = SplitFileName(file);
                        data.Add(new FileInfoEntity
                        {
                            AllPath = file,
                            DirectoryName = fileDetail.DirectoryName,
                            FileExtension = fileDetail.FileExtension,
                            FileName = fileDetail.FileName,
                            FullFileName = fileDetail.FullFileName
                        });
                    }
                }
                return data;
            }
        }


        /// <summary>
        /// 输入文件夹路径（绝对路径），打开文件夹
        /// </summary>
        public static void OpenFolder(string FolderPath)
        {
            if (File.Exists(FolderPath))//假设这是一个文件
            {
                FolderPath = Path.GetDirectoryName(FolderPath);
            }
            if (Directory.Exists(FolderPath))
            {
                Process.Start(Environment.GetEnvironmentVariable("WINDIR") + @"\explorer.exe", FolderPath);
            }
            else
            {
                throw new FileNotFoundException("指定的文件夹路径不存在！");
            }
        }

        /// <summary>
        /// 输入文件路径，打开文件
        /// </summary>
        public static void OpenFile(string filePath)
        {
            // exe真正所在目录，不受工作目录改变影响
            string exeDir = AppContext.BaseDirectory;
            string absolutePath;

            if (Path.IsPathRooted(filePath))
            {
                // 传入是绝对路径，直接使用
                absolutePath = filePath;
            }
            else
            {
                // 传入相对路径，拼接exe目录
                absolutePath = Path.Combine(exeDir, filePath);
            }

            if (!File.Exists(absolutePath))
            {
                MessageBox.Show($"指定的文件不存在：{absolutePath}");
                return;
            }

            try
            {
                Process.Start(new ProcessStartInfo
                {
                    FileName = absolutePath,
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show($"打开文件失败：{ex.Message}");
            }
        }

        /// <summary>
        /// 保存文件
        /// </summary>
        /// <param name="filePath">路径</param>
        /// <param name="content">保存内容</param>
        /// <returns></returns>
        public static bool SaveFile(string filePath, string content)
        {
            try
            {
                // exe真正所在目录，不受工作目录改变影响
                string exeDir = AppContext.BaseDirectory;
                string absolutePath;

                if (Path.IsPathRooted(filePath))
                {
                    // 传入是绝对路径，直接使用
                    absolutePath = filePath;
                }
                else
                {
                    // 传入相对路径，拼接exe目录
                    absolutePath = Path.Combine(exeDir, filePath);
                }
                File.WriteAllText(absolutePath, content);
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        /// <summary>
        /// 将文件的完整路径拆分为文件夹路径、文件全称（文件名+扩展名）、文件名、扩展名
        /// </summary>
        /// <returns></returns>
        public static (string DirectoryName, string FullFileName, string FileName, string FileExtension) SplitFileName(string filepath)
        {
            try
            {
                string directoryName = string.Empty;
                string fullFileName = string.Empty;
                string fileName = string.Empty;
                string fileExtension = string.Empty;

                if (File.Exists(filepath))
                {
                    directoryName = Path.GetDirectoryName(filepath);
                    fullFileName = Path.GetFileName(filepath);
                    fileName = Path.GetFileNameWithoutExtension(filepath);
                    fileExtension = Path.GetExtension(filepath);
                }

                return (directoryName, fullFileName, fileName, fileExtension);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }


        /// <summary>
        /// 【读文件】读取当前程序目录下的文件
        /// </summary>
        /// <param name="relativePath">相对路径，例如demo.txt、Doc\demo.txt，不要以\开头</param>
        /// <returns>返回文件文本，若文件不存在返回空字符串</returns>
        public static string ReadCurrentDirFile(string relativePath)
        {
            var baseDir = AppDomain.CurrentDomain.BaseDirectory;
            // 清理开头斜杠，规避Path.Combine抛弃基路径的bug
            relativePath = relativePath.TrimStart('\\', '/');
            var fullPath = Path.Combine(baseDir, relativePath);

            if (!File.Exists(fullPath))
                return string.Empty;
            return File.ReadAllText(fullPath, System.Text.Encoding.UTF8);
        }

        /// <summary>
        /// 【写文件】写入当前程序目录下某个文件，自动创建文件夹
        /// </summary>
        /// <param name="relativePath">相对路径，例如demo.txt、Doc\demo.txt，不要以\开头</param>
        /// <param name="content">文件内容</param>
        /// <returns>true成功</returns>
        public static bool WriteCurrentDirFile(string relativePath, string content)
        {
            var baseDir = AppDomain.CurrentDomain.BaseDirectory;
            relativePath = relativePath.TrimStart('\\', '/');
            var fullPath = Path.Combine(baseDir, relativePath);
            var dir = Path.GetDirectoryName(fullPath);
            if (!Directory.Exists(dir))
            {
                Directory.CreateDirectory(dir);
            }
            File.WriteAllText(fullPath, content, System.Text.Encoding.UTF8);
            return true;
        }

        /// <summary>
        /// 【获取路径】获取当前目录路径
        /// </summary>
        /// <returns></returns>
        public static string GetCurrentDir()
        {
            return AppDomain.CurrentDomain.BaseDirectory;
        }
    }

    public class FileInfoEntity
    {
        /// <summary>
        /// 文件夹
        /// </summary>
        public string DirectoryName { get; set; }
        /// <summary>
        /// 文件名（带后缀）
        /// </summary>
        public string FullFileName { get; set; }
        /// <summary>
        /// 文件名（不带后缀）
        /// </summary>
        public string FileName { get; set; }
        /// <summary>
        /// 文件后缀
        /// </summary>
        public string FileExtension { get; set; }
        /// <summary>
        /// 完整的文件路径
        /// </summary>
        public string AllPath { get; set; }
    }

}
