using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ContactsDataAccessLayer
{
    public class clsCountryDataAccess
    {
        public static bool GetCountryInfoByID(int CountryID, ref string CountryName,ref string Code,ref string PhoneCode)
        {

            bool isFound = false;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = "select*from Countries where CountryID=@CountryID";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@CountryID", CountryID);


            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();



                if (reader.Read())
                {

                    isFound = true;
                    CountryName = (string)reader["CountryName"];



                    if (reader["Code"]!=DBNull.Value)
                    {
                        Code = (string)reader["Code"];
                    }
                    else
                    {
                        Code = "";
                    }


                    if (reader["PhoneCode"]!=DBNull.Value)
                    {
                        PhoneCode = (string)reader["PhoneCode"];
                    }

                    else
                    {
                        PhoneCode = "";
                    }

                }

                else
                {
                    isFound = false;
                }
                reader.Close();
            }


            catch (Exception ex)
            {
                isFound = false;
            }



            finally
            {
                connection.Close();
            }

            return isFound;

        }


        public static bool GetCountryInfoByName(ref int CountryID, string CountryName,string Code,string PhoneCode)
        {

            bool isFound = false;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = "select*from Countries where CountryName=@CountryName";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@CountryName", CountryName);



            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {

                    isFound = true;
                    CountryID = (int)reader["CountryID"];




                    if (reader["Code"] != DBNull.Value)
                    {
                        Code = (string)reader["Code"];
                    }
                    else
                    {
                        Code = "";
                    }


                    if (reader["PhoneCode"] != DBNull.Value)
                    {
                        PhoneCode = (string)reader["PhoneCode"];
                    }

                    else
                    {
                        PhoneCode = "";
                    }

                }

                else
                {
                    isFound = false;
                }
                reader.Close();
            }


            catch (Exception ex)
            {
                isFound = false;
            }



            finally
            {
                connection.Close();
            }

            return isFound;




        }


        public static int AddNewCountry(string CountryName, string Code, string PhoneCode)
        {


            int CountryID = -1;// if it fails to return data from database -1 will be returned

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"Insert into Countries(CountryName,Code,PhoneCode) Values
                  (@CountryName,@Code,@PhoneCode); Select Scope_IDENTITY();";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@CountryName", CountryName);

            if (Code != null)
                command.Parameters.AddWithValue("@Code", Code);
            else
                command.Parameters.AddWithValue("@Code",System.DBNull.Value);


            if (PhoneCode != null)
                command.Parameters.AddWithValue("@PhoneCode", PhoneCode);
            else
                command.Parameters.AddWithValue("@PhoneCode", System.DBNull.Value);

            try
            {
                connection.Open();
                object result = command.ExecuteScalar();

                if (result != null && int.TryParse(result.ToString(), out int insertedID))
                {
                    CountryID = insertedID;

                }

            }

            catch (Exception ex)
            {

            }



            finally
            {
                connection.Close();

            }

            return CountryID;

        }

        public static bool UpdateCountry(int CountryID, string CountryName,string Code,string PhoneCode)
        {

            int RowsAffected = 0;
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"Update Countries set CountryName=@CountryName, Code=@Code,PhoneCode=@PhoneCode where CountryID=@CountryID";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@CountryID", CountryID);

            command.Parameters.AddWithValue("@CountryName", CountryName);


            if (Code != null)
                command.Parameters.AddWithValue("@Code", Code);
            else
                command.Parameters.AddWithValue("@Code", System.DBNull.Value);


            if (PhoneCode != null)
                command.Parameters.AddWithValue("@PhoneCode", PhoneCode);
            else
                command.Parameters.AddWithValue("@PhoneCode", System.DBNull.Value);



            try
            {

                connection.Open();
                RowsAffected = command.ExecuteNonQuery();

            }

            catch (Exception ex)
            {
                return false;
            }


            finally
            {
                connection.Close();
            }

            return (RowsAffected > 0);


        }


        public static bool isCountrytExist(int CountryID)
        {
            bool isFound = false;


            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = "select Found=1 from Countries where CountryID=@CountryID";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@CountryID", CountryID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                isFound = reader.HasRows;
                reader.Close();
            }

            catch (Exception ex)
            {
                isFound = false;
            }

            finally
            {
                connection.Close();
            }

            return isFound;


        }
        public static bool isCountrytExist(string CountryName)
        {
            bool isFound = false;


            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = "select Found=1 from Countries where CountryName=@CountryName";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@CountryName", CountryName);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                isFound = reader.HasRows;
                reader.Close();
            }

            catch (Exception ex)
            {
                isFound = false;
            }

            finally
            {
                connection.Close();
            }

            return isFound;

        }


        public static bool DeleteCountry(int CountryID)
        {

            int RowsAffected = 0;
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"Delete Countries where CountryID=@CountryID";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@CountryID", CountryID);

            try
            {
                connection.Open();
                RowsAffected = command.ExecuteNonQuery();

            }

            catch (Exception ex)
            {
                return false;

            }

            finally
            {
                connection.Close();
            }

            return (RowsAffected > 0);

        }


        public static DataTable GetAllCountries()
        {

            DataTable dt = new DataTable();

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);


            string query = "select *from Countries order by CountryName ";

            SqlCommand command = new SqlCommand(query, connection);

            try
            {

                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if (reader.HasRows)
                {
                    dt.Load(reader);
                }
                reader.Close();

            }


            catch (Exception ex)
            {

            }

            finally
            {
                connection.Close();
            }

            return dt;

        }

    }
}
