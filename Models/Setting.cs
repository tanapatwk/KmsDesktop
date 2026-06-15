using System;
using System.IO;
using System.Xml.Serialization;
using System.Collections.Generic;

namespace KmsDesktop.Models
{
    [XmlRoot(ElementName = "setting")]
    public class Setting
    {
        [XmlElement(ElementName = "eduYear")]
        public int EduYear { get; set; } = 2564;

        [XmlElement(ElementName = "showNullAdvClass")]
        public bool ShowNullAdvClass { get; set; } = false;

        [XmlElement(ElementName = "timeInterval")]
        public int TimeInterval { get; set; } = 1500;

        [XmlElement(ElementName = "creditProblemFileLocation")]
        public string CreditProblemFileLocation { get; set; } = @"csvFiles\creditProblem.csv";

        [XmlElement(ElementName = "studentLimitedFileLocation")]
        public string StudentLimitedFileLocation { get; set; } = @"csvFiles\studentLimited.csv";

        [XmlElement(ElementName = "askCreateReceiptable")]
        public bool AskCreateReceiptable { get; set; } = true;

        [XmlElement(ElementName = "account")]
        public string Account { get; set; } = "";

        [XmlElement(ElementName = "audit")]
        public string Audit { get; set; } = "";

        [XmlElement(ElementName = "manager")]
        public string Manager { get; set; } = "";

        [XmlArray(ElementName = "import-fields")]
        [XmlArrayItem(ElementName = "field-name")]
        public List<string> ImportFieldList { get; set; } = new List<string>();

        public void AddImportField(string fieldName)
        {
            ImportFieldList.Add(fieldName);
        }

        public string[] GetImportFields()
        {
            return ImportFieldList.ToArray();
        }

        public static void Save(Setting setting)
        {
            try
            {
                var serializer = new XmlSerializer(typeof(Setting));
                using (var writer = new StreamWriter("setting.xml"))
                {
                    serializer.Serialize(writer, setting);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error saving settings: " + ex.Message);
            }
        }

        public static Setting Read(string fileName)
        {
            if (File.Exists(fileName))
            {
                try
                {
                    var serializer = new XmlSerializer(typeof(Setting));
                    using (var reader = new StreamReader(fileName))
                    {
                        return (Setting)serializer.Deserialize(reader);
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error reading settings: " + ex.Message);
                }
            }
            return new Setting();
        }
    }
}
