using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Xml;

namespace ExcelUnlocker
{
    internal static class Unlocker
    {
        internal enum Result { OK, ErrorWrite, ErrorVba, ErrorZip }

        internal static Result Run(
            string filePath,
            bool overwrite,
            bool unlockVba,
            IProgress<int> progress)
        {
            string dir      = Path.GetDirectoryName(filePath)!;
            string name     = Path.GetFileName(filePath);
            string outName  = overwrite ? name : "unlocked_" + name;
            string outPath  = Path.Combine(dir, outName);

            string tmpDir   = Path.Combine(Path.GetTempPath(), "exunlock_" + Guid.NewGuid());
            string zipCopy  = Path.Combine(tmpDir, "wb.zip");
            string wbDir    = Path.Combine(tmpDir, "wb");
            string outZip   = Path.Combine(tmpDir, "wb_out.zip");

            try
            {
                Directory.CreateDirectory(tmpDir);
                progress.Report(5);

                File.Copy(filePath, zipCopy);
                progress.Report(10);

                ZipFile.ExtractToDirectory(zipCopy, wbDir);
                progress.Report(20);

                if (unlockVba)
                {
                    string vbaPath = Path.Combine(wbDir, "xl", "vbaProject.bin");
                    if (File.Exists(vbaPath) && !PatchVba(vbaPath))
                        return Result.ErrorVba;
                }
                progress.Report(35);

                string wbXml = Path.Combine(wbDir, "xl", "workbook.xml");
                if (File.Exists(wbXml))
                    RemoveXmlNodes(wbXml, "workbookProtection");
                progress.Report(50);

                string wsDir = Path.Combine(wbDir, "xl", "worksheets");
                if (Directory.Exists(wsDir))
                {
                    string[] sheets = Directory.GetFiles(wsDir);
                    int step = sheets.Length == 0 ? 0 : 30 / sheets.Length;
                    int prog = 50;
                    foreach (string sheet in sheets)
                    {
                        RemoveXmlNodes(sheet, "sheetProtection");
                        prog = Math.Min(prog + step, 80);
                        progress.Report(prog);
                    }
                }
                progress.Report(80);

                ZipFile.CreateFromDirectory(wbDir, outZip);
                progress.Report(90);

                if (overwrite && File.Exists(outPath))
                    File.Delete(outPath);

                File.Copy(outZip, outPath);
                progress.Report(100);

                return Result.OK;
            }
            catch (IOException)
            {
                return Result.ErrorWrite;
            }
            catch (InvalidDataException)
            {
                return Result.ErrorZip;
            }
            finally
            {
                if (Directory.Exists(tmpDir))
                    Directory.Delete(tmpDir, true);
            }
        }

        private static void RemoveXmlNodes(string xmlPath, string tagName)
        {
            var doc = new XmlDocument();
            doc.Load(xmlPath);

            var nodes = new List<XmlNode>();
            foreach (XmlNode n in doc.GetElementsByTagName(tagName))
                nodes.Add(n);

            foreach (XmlNode n in nodes)
                n.ParentNode?.RemoveChild(n);

            doc.Save(xmlPath);
        }

        private static bool PatchVba(string path)
        {
            try
            {
                byte[] data = File.ReadAllBytes(path);

                // Reemplaza "DPB" (0x44 0x50 0x42) por "DBx" (0x44 0x42 0x78)
                // Esto fuerza al editor VBA a pasar por recuperación y eliminar la protección
                for (int i = 0; i < data.Length - 2; i++)
                {
                    if (data[i] == 0x44 && data[i + 1] == 0x50 && data[i + 2] == 0x42)
                    {
                        data[i + 1] = 0x42;
                        data[i + 2] = 0x78;
                    }
                }

                File.WriteAllBytes(path, data);
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}
