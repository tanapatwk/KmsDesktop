using System;
using System.Collections.Generic;
using System.Data;
using KmsDesktop.Models;

namespace KmsDesktop.Services
{
    public class PrefixDBFactory
    {
        private readonly IDbConnection _conn;

        public PrefixDBFactory(IDbConnection conn)
        {
            _conn = conn;
        }

        public Prefix ByCode(int code)
        {
            Prefix pf = null;
            try
            {
                using (var cmd = _conn.CreateCommand())
                {
                    cmd.CommandText = "select * from ref_prefix where prefixcode = ?";
                    var p = cmd.CreateParameter();
                    p.Value = code;
                    cmd.Parameters.Add(p);

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            string prefixShort = reader["prefixShort"].ToString();
                            string prefixText = reader["prefixText"].ToString();
                            pf = new Prefix(code, prefixShort, prefixText);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error in PrefixDBFactory.ByCode: " + ex.Message);
            }
            return pf;
        }

        public Prefix ByShortThai(string shortThai)
        {
            Prefix pf = null;
            try
            {
                using (var cmd = _conn.CreateCommand())
                {
                    cmd.CommandText = "select * from ref_prefix where prefixShort = ?";
                    var p = cmd.CreateParameter();
                    p.Value = shortThai;
                    cmd.Parameters.Add(p);

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            int code = Convert.ToInt32(reader["prefixCode"]);
                            string prefixText = reader["prefixText"].ToString();
                            pf = new Prefix(code, shortThai, prefixText);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error in PrefixDBFactory.ByShortThai: " + ex.Message);
            }
            return pf;
        }

        public Prefix ByFullText(string fullPrefix)
        {
            Prefix pf = null;
            try
            {
                using (var cmd = _conn.CreateCommand())
                {
                    cmd.CommandText = "select * from ref_prefix where prefixText = ?";
                    var p = cmd.CreateParameter();
                    p.Value = fullPrefix;
                    cmd.Parameters.Add(p);

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            int code = Convert.ToInt32(reader["prefixCode"]);
                            string shortText = reader["prefixShort"].ToString();
                            pf = new Prefix(code, shortText, fullPrefix);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error in PrefixDBFactory.ByFullText: " + ex.Message);
            }
            return pf;
        }

        public Prefix[] ToArray()
        {
            var pfList = new List<Prefix>();
            try
            {
                using (var cmd = _conn.CreateCommand())
                {
                    cmd.CommandText = "select * from ref_prefix";
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            int code = Convert.ToInt32(reader["prefixCode"]);
                            string shortThai = reader["prefixShort"].ToString();
                            string prefixText = reader["prefixText"].ToString();
                            pfList.Add(new Prefix(code, shortThai, prefixText));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error in PrefixDBFactory.ToArray: " + ex.Message);
            }
            return pfList.ToArray();
        }
    }
}
