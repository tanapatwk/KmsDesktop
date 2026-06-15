using System;
using System.Collections.Generic;
using System.Data;
using KmsDesktop.Models;

namespace KmsDesktop.Services
{
    public class ThAddressDBFactory
    {
        private readonly IDbConnection _conn;

        public ThAddressDBFactory(IDbConnection conn)
        {
            _conn = conn;
        }

        private ThAddress[] GetAddressList(string sql, string addrFieldName, string addrCodeName)
        {
            var addrList = new List<ThAddress>();
            try
            {
                using (var cmd = _conn.CreateCommand())
                {
                    cmd.CommandText = sql;
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string addrName = reader[addrFieldName].ToString();
                            int addrCode = Convert.ToInt32(reader[addrCodeName]);
                            addrList.Add(new ThAddress(addrName, addrCode));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in ThAddressDBFactory.GetAddressList ({sql}): " + ex.Message);
            }
            return addrList.ToArray();
        }

        public ThAddress[] GetProvinceList()
        {
            return GetAddressList("call GetProvinceList();", "province_name", "province_code");
        }

        public ThAddress[] GetAmphurList()
        {
            return GetAddressList("call GetAmphurList();", "amphur_name", "amphur_code");
        }

        public ThAddress[] GetDistrictList()
        {
            return GetAddressList("call GetDistrictList();", "district_name", "district_code");
        }

        public ThAddress ProvinceByName(string provinceName)
        {
            ThAddress addr = null;
            try
            {
                using (var cmd = _conn.CreateCommand())
                {
                    cmd.CommandText = "call GetProvinceByName(@name);";
                    
                    var p = cmd.CreateParameter();
                    p.ParameterName = "@name";
                    p.Value = provinceName;
                    cmd.Parameters.Add(p);

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            int provCode = Convert.ToInt32(reader["province_code"]);
                            addr = new ThAddress(provinceName, provCode);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error in ThAddressDBFactory.ProvinceByName: " + ex.Message);
            }
            return addr;
        }

        public ThAddress[] AmphurByProvinceName(string provinceName)
        {
            var ampList = new List<ThAddress>();
            try
            {
                using (var cmd = _conn.CreateCommand())
                {
                    cmd.CommandText = "Call GetAmphurByProvinceName(@provName);";
                    
                    var p = cmd.CreateParameter();
                    p.ParameterName = "@provName";
                    p.Value = provinceName;
                    cmd.Parameters.Add(p);

                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string ampName = reader["amphur_name"].ToString();
                            int ampCode = Convert.ToInt32(reader["amphur_code"]);
                            ampList.Add(new ThAddress(ampName, ampCode));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error in ThAddressDBFactory.AmphurByProvinceName: " + ex.Message);
            }
            return ampList.ToArray();
        }

        public ThAddress AmphurByName(string amphurName, string provinceName)
        {
            ThAddress addr = null;
            try
            {
                using (var cmd = _conn.CreateCommand())
                {
                    cmd.CommandText = "call GetAmphurByName(@ampName, @provName);";
                    
                    var p1 = cmd.CreateParameter();
                    p1.ParameterName = "@ampName";
                    p1.Value = amphurName;
                    cmd.Parameters.Add(p1);

                    var p2 = cmd.CreateParameter();
                    p2.ParameterName = "@provName";
                    p2.Value = provinceName;
                    cmd.Parameters.Add(p2);

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            string ampName = reader["amphur_name"].ToString();
                            int ampCode = Convert.ToInt32(reader["amphur_code"]);
                            addr = new ThAddress(ampName, ampCode);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error in ThAddressDBFactory.AmphurByName: " + ex.Message);
            }
            return addr;
        }

        public ThAddress DistrictByName(string districtName, string amphurName, string provinceName)
        {
            ThAddress addr = null;
            try
            {
                using (var cmd = _conn.CreateCommand())
                {
                    cmd.CommandText = "call GetDistrictMyName(@distName, @ampName, @provName);";
                    
                    var p1 = cmd.CreateParameter();
                    p1.ParameterName = "@distName";
                    p1.Value = districtName;
                    cmd.Parameters.Add(p1);

                    var p2 = cmd.CreateParameter();
                    p2.ParameterName = "@ampName";
                    p2.Value = amphurName;
                    cmd.Parameters.Add(p2);

                    var p3 = cmd.CreateParameter();
                    p3.ParameterName = "@provName";
                    p3.Value = provinceName;
                    cmd.Parameters.Add(p3);

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            string distName = reader["district_name"].ToString();
                            int distCode = Convert.ToInt32(reader["district_code"]);
                            addr = new ThAddress(distName, distCode);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error in ThAddressDBFactory.DistrictByName: " + ex.Message);
            }
            return addr;
        }

        public List<string[]> AmphurListByDistrictName(string districtName)
        {
            var amphurList = new List<string[]>();
            try
            {
                using (var cmd = _conn.CreateCommand())
                {
                    cmd.CommandText = "call GetAmphurListByDistrictName(@distName);";
                    
                    var p = cmd.CreateParameter();
                    p.ParameterName = "@distName";
                    p.Value = districtName;
                    cmd.Parameters.Add(p);

                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string amphurName = reader["amphur_name"].ToString();
                            string provinceName = reader["province_name"].ToString();
                            amphurList.Add(new[] { amphurName, provinceName });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error in ThAddressDBFactory.AmphurListByDistrictName: " + ex.Message);
            }
            return amphurList;
        }

        public ThAddress AddressByCode(int code)
        {
            ThAddress addr = null;
            try
            {
                using (var cmd = _conn.CreateCommand())
                {
                    cmd.CommandText = "call GetAddressNameByCode(@code);";
                    
                    var p = cmd.CreateParameter();
                    p.ParameterName = "@code";
                    p.Value = code;
                    cmd.Parameters.Add(p);

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            string addrName = reader["address_name"].ToString();
                            addr = new ThAddress(addrName, code);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error in ThAddressDBFactory.AddressByCode: " + ex.Message);
            }
            return addr;
        }

        public string ZipCode(int districtCode)
        {
            string zipcode = null;
            try
            {
                using (var cmd = _conn.CreateCommand())
                {
                    cmd.CommandText = "call GetZipCode(@code);";
                    
                    var p = cmd.CreateParameter();
                    p.ParameterName = "@code";
                    p.Value = districtCode;
                    cmd.Parameters.Add(p);

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            zipcode = reader["zipcode"].ToString();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error in ThAddressDBFactory.ZipCode: " + ex.Message);
            }
            return zipcode;
        }

        public ThAddress[] DistrictAmphurProvinceByCode(int code)
        {
            ThAddress district = AddressByCode(code);
            ThAddress amphur = AddressByCode(code / 100);
            ThAddress province = AddressByCode(code / 10000);
            return new[] { district, amphur, province };
        }
    }
}
