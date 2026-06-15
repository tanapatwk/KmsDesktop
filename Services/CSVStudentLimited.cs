using System;
using System.Collections.Generic;
using System.IO;

namespace KmsDesktop.Services
{
    public class CSVStudentLimited
    {
        private class StdInClass
        {
            public string ClassName { get; set; }
            public int MaxStd { get; set; }
        }

        private readonly List<StdInClass> _stdInClassList = new List<StdInClass>();

        public CSVStudentLimited(string studentLimitedFile)
        {
            try
            {
                if (File.Exists(studentLimitedFile))
                {
                    _stdInClassList.Clear();
                    
                    // Register CodePagesEncodingProvider to support Windows-874 / TIS-620 encoding
                    System.Text.Encoding.RegisterProvider(System.Text.CodePagesEncodingProvider.Instance);
                    var encoding = System.Text.Encoding.GetEncoding(874);
                    
                    using (var reader = new StreamReader(studentLimitedFile, encoding))
                    {
                        string line;
                        while ((line = reader.ReadLine()) != null)
                        {
                            if (string.IsNullOrWhiteSpace(line)) continue;
                            var parts = line.Split(',');
                            if (parts.Length >= 2)
                            {
                                if (int.TryParse(parts[1], out int max))
                                {
                                    _stdInClassList.Add(new StdInClass
                                    {
                                        ClassName = parts[0].Trim(),
                                        MaxStd = max
                                    });
                                }
                            }
                        }
                    }
                }
                else
                {
                    Console.WriteLine($"Warning: studentLimited.csv not found at: {studentLimitedFile}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error reading CSVStudentLimited: " + ex.Message);
            }
        }

        public int GetMaxStudentInClass(string className)
        {
            foreach (var sic in _stdInClassList)
            {
                if (sic.ClassName.Equals(className, StringComparison.OrdinalIgnoreCase))
                {
                    return sic.MaxStd;
                }
            }
            return 999;
        }
    }
}
