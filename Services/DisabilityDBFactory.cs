using System;
using System.Collections.Generic;
using System.Data;
using KmsDesktop.Models;

namespace KmsDesktop.Services
{
    public class DisabilityDBFactory
    {
        private readonly List<Disability> _disabilityList = new List<Disability>();

        public DisabilityDBFactory(IDbConnection conn)
        {
            try
            {
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = "SELECT * FROM ref_disability";
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            int disCode = Convert.ToInt32(reader["disCode"]);
                            string disName = reader["disText"].ToString();
                            _disabilityList.Add(new Disability(disCode, disName));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error in DisabilityDBFactory constructor: " + ex.Message);
            }
        }

        public Disability ByCode(int disabilityCode)
        {
            foreach (var item in _disabilityList)
            {
                if (item.Code == disabilityCode)
                {
                    return item;
                }
            }
            return null;
        }

        public Disability ByText(string disabilityName)
        {
            foreach (var item in _disabilityList)
            {
                if (item.Name.Equals(disabilityName, StringComparison.OrdinalIgnoreCase))
                {
                    return item;
                }
            }
            return null;
        }

        public Disability[] ToArray()
        {
            return _disabilityList.ToArray();
        }
    }
}
