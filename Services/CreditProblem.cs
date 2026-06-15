using System;
using System.Collections.Generic;
using System.IO;

namespace KmsDesktop.Services
{
    public class CreditProblem
    {
        private readonly List<string[]> _crProbList = new List<string[]>();

        public CreditProblem(string csvFile)
        {
            try
            {
                if (File.Exists(csvFile))
                {
                    System.Text.Encoding.RegisterProvider(System.Text.CodePagesEncodingProvider.Instance);
                    var encoding = System.Text.Encoding.GetEncoding(874);

                    using (var reader = new StreamReader(csvFile, encoding))
                    {
                        string line;
                        while ((line = reader.ReadLine()) != null)
                        {
                            if (string.IsNullOrWhiteSpace(line)) continue;
                            var parts = line.Split(',');
                            if (parts.Length >= 2)
                            {
                                _crProbList.Add(new[] { parts[0].Trim(), parts[1].Trim() });
                            }
                        }
                    }
                }
                else
                {
                    Console.WriteLine($"Warning: creditProblem.csv not found at: {csvFile}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error reading CreditProblem: " + ex.Message);
            }
        }

        public string CheckCredit(int stdId)
        {
            foreach (var crp in _crProbList)
            {
                if (int.TryParse(crp[0], out int id) && id == stdId)
                {
                    return crp[1];
                }
            }
            return null;
        }
    }
}
