using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using ContactManagementMVC.Models;

namespace ContactManagementMVC.DAL
{
    public class ContactRepository
    {
        private readonly string _conString;

        public ContactRepository()
        {
            _conString = System.Configuration.ConfigurationManager.ConnectionStrings["con"].ConnectionString;
        }

        // GetCountries()
        public List<Country> GetCountries()
        {
            List<Country> list = new List<Country>();

            using (SqlConnection con = new SqlConnection(_conString))
            using (SqlCommand cmd = new SqlCommand("spGetCountries", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                con.Open();

                SqlDataReader rdr = cmd.ExecuteReader();
                while (rdr.Read())
                {
                    list.Add(new Country
                    {
                        CountryID = Convert.ToInt32(rdr["CountryID"]),
                        CountryName = rdr["Country"].ToString()
                    });
                }
            }
            return list;
        }

        // GetContacts()
        public List<Contact> GetContacts()
        {
            List<Contact> list = new List<Contact>();

            using (SqlConnection con = new SqlConnection(_conString))
            using (SqlCommand cmd = new SqlCommand("spGetContacts", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                con.Open();

                SqlDataReader rdr = cmd.ExecuteReader();
                while (rdr.Read())
                {
                    list.Add(new Contact
                    {
                        ContactID = Convert.ToInt32(rdr["ContactID"]),
                        Name = rdr["Name"].ToString(),
                        Address = rdr["Address"].ToString(),
                        Tel = rdr["Tel"].ToString(),
                        Mobile = rdr["Mobile"].ToString(),
                        Email = rdr["Email"].ToString(),
                        CountryID = Convert.ToInt32(rdr["CountryID"]),
                        Status = rdr["Status"].ToString(),
                        LastUpdated = Convert.ToDateTime(rdr["LastUpdated"]),
                        CountryName = rdr["CountryName"].ToString()
                    });
                }
            }
            return list;
        }

        // GetContactById()
        public Contact GetContactById(int id)
        {
            Contact c = null;

            using (SqlConnection con = new SqlConnection(_conString))
            using (SqlCommand cmd = new SqlCommand("spGetContactById", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@ContactID", id);

                con.Open();
                SqlDataReader rdr = cmd.ExecuteReader();

                if (rdr.Read())
                {
                    c = new Contact
                    {
                        ContactID = Convert.ToInt32(rdr["ContactID"]),
                        Name = rdr["Name"].ToString(),
                        Address = rdr["Address"].ToString(),
                        Tel = rdr["Tel"].ToString(),
                        Mobile = rdr["Mobile"].ToString(),
                        Email = rdr["Email"].ToString(),
                        CountryID = Convert.ToInt32(rdr["CountryID"]),
                        Status = rdr["Status"].ToString(),
                        LastUpdated = Convert.ToDateTime(rdr["LastUpdated"])
                    };
                }
            }
            return c;
        }

        // InsertContact()
        public OperationResult InsertContact(Contact c)
        {
            OperationResult result = new OperationResult();

            using (SqlConnection con = new SqlConnection(_conString))
            using (SqlCommand cmd = new SqlCommand("spInsertContact", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Name", c.Name);
                cmd.Parameters.AddWithValue("@Address", c.Address ?? "");
                cmd.Parameters.AddWithValue("@Tel", c.Tel ?? "");
                cmd.Parameters.AddWithValue("@Mobile", c.Mobile);
                cmd.Parameters.AddWithValue("@Email", c.Email ?? "");
                cmd.Parameters.AddWithValue("@CountryID", c.CountryID);

                con.Open();
                string spResult = (string)cmd.ExecuteScalar();

                if (spResult == "Duplicate")
                    result.Duplicate = true;
                else
                    result.Success = true;
            }

            return result;
        }

        // UpdateContact()
        public OperationResult UpdateContact(Contact c)
        {
            OperationResult result = new OperationResult();

            using (SqlConnection con = new SqlConnection(_conString))
            using (SqlCommand cmd = new SqlCommand("spUpdateContact", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@ContactID", c.ContactID);
                cmd.Parameters.AddWithValue("@Name", c.Name);
                cmd.Parameters.AddWithValue("@Address", c.Address ?? "");
                cmd.Parameters.AddWithValue("@Tel", c.Tel ?? "");
                cmd.Parameters.AddWithValue("@Mobile", c.Mobile);
                cmd.Parameters.AddWithValue("@Email", c.Email ?? "");
                cmd.Parameters.AddWithValue("@CountryID", c.CountryID);
                cmd.Parameters.AddWithValue("@Status", c.Status);
                cmd.Parameters.AddWithValue("@LastUpdatedOriginal", c.LastUpdated);

                con.Open();
                string res = (string)cmd.ExecuteScalar();

                if (res == "Conflict")
                    result.Conflict = true;
                else if (res == "Duplicate")
                    result.Duplicate = true;
                else
                    result.Success = true;
            }

            return result;
        }

        // SoftDeleteContact()
        public OperationResult SoftDeleteContact(int id, DateTime lastUpdated)
        {
            OperationResult result = new OperationResult();

            using (SqlConnection con = new SqlConnection(_conString))
            using (SqlCommand cmd = new SqlCommand("spSoftDeleteContact", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@ContactID", id);
                cmd.Parameters.AddWithValue("@LastUpdatedOriginal", lastUpdated);

                con.Open();
                string res = (string)cmd.ExecuteScalar();

                if (res == "Conflict")
                    result.Conflict = true;
                else
                    result.Success = true;
            }

            return result;
        }
    }
}
