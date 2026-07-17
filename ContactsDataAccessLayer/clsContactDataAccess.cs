using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Net;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace ContactsDataAccessLayer
{
    public class clsContactDataAccess
    {

        public static bool GetContactInfoByID(int ID,ref string FirstName,ref string LastName,ref string Email,ref string Phone,ref string Address,ref DateTime DateOfBirth,ref int CountryID,ref string ImagePaht)
        {

            bool isFound = false;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = "Select *From Contacts where ContactID=@ContactID";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@ContactID", ID);

            try
            {

                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if(reader.Read())
                {
                    isFound = true;
                    FirstName = (string)reader["FirstName"];
                    LastName = (string)reader["LastName"];
                    Email = (string)reader["Email"];
                    Phone = (string)reader["Phone"];
                    Address = (string)reader["Address"];
                    DateOfBirth = (DateTime)reader["DateOfBirth"];
                    CountryID = (int)reader["CountryID"];

                    if (reader["ImagePath"] != DBNull.Value)
                    {
                        ImagePaht = (string)reader["ImagePath"];
                    }

                    else
                    {
                        ImagePaht = "";
                    }
                }

                else
                {
                    isFound = false;
                }

                reader.Close();
            }

            catch(Exception ex)
            {
                isFound = false;
            }

            finally
            {
                connection.Close();
            }


            return isFound;
        }
        




        public static int AddNewContact(string FirstName,string LastName,string Email,string Phone,string Address,DateTime DateOfBirth,int CountryID,string ImagePath)
        {

            int ContactID = -1;// if it fails to return data from database -1 will be returned

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"Insert into contacts(FirstName,LastName,Email,Phone,Address,DateOfBirth,CountryID,ImagePath) Values
                  (@FirstName,@LastName,@Email,@Phone,@Address,@DateOfBirth,@CountryID,@ImagePath); Select Scope_IDENTITY();";

            SqlCommand command=new SqlCommand(query,connection);

            command.Parameters.AddWithValue("@FirstName",FirstName);
            command.Parameters.AddWithValue("@LastName", LastName);
            command.Parameters.AddWithValue("@Email", Email);
            command.Parameters.AddWithValue("@Phone", Phone);
            command.Parameters.AddWithValue("Address", Address);
            command.Parameters.AddWithValue("@DateOfBirth", DateOfBirth);
            command.Parameters.AddWithValue("@CountryID", CountryID);


            if (ImagePath != "")
                command.Parameters.AddWithValue("@ImagePath", ImagePath);

            else
                command.Parameters.AddWithValue("@ImagePath", System.DBNull.Value);


            try
            {
                connection.Open();
                object result = command.ExecuteScalar();

                if(result!=null && int.TryParse(result.ToString(),out int insertedID))
                {
                    ContactID = insertedID;
                    
                }


            }

            catch(Exception ex)
            {

            }



            finally
            {
                connection.Close();

            }

            return ContactID;

        }


        public static bool UpdateContact(int ID,string FirstName,string LastName,string Email,string Phone,string Address,DateTime DateOfBirth, int CountryID,string ImagePath)
        {

            int RowsAffected = 0;
            SqlConnection connection=new SqlConnection (clsDataAccessSettings.ConnectionString);

            string query = @"Update Contacts set FirstName=@FirstName,LastName=@LastName,Email=@Email,Address=@Address,DateOfBirth=@DateOfBirth,CountryID=@CountryID,ImagePath=@ImagePath where ContactID=@ContactID";

            SqlCommand command=new SqlCommand(query,connection);

            command.Parameters.AddWithValue("@ContactID", ID);

            command.Parameters.AddWithValue("@FirstName",FirstName);

            command.Parameters.AddWithValue("@LastName",LastName);
            command.Parameters.AddWithValue("@Email",Email);
            command.Parameters.AddWithValue("@Address",Address);
            command.Parameters.AddWithValue("@Phone",Phone);
            command.Parameters.AddWithValue("@DateOfBirth", DateOfBirth);

            command.Parameters.AddWithValue("@CountryID", CountryID);

            if (ImagePath != "")
                command.Parameters.AddWithValue("@ImagePath", ImagePath);

            else
                command.Parameters.AddWithValue("@ImagePath", System.DBNull.Value);


            try
                {

                connection.Open();                  
                RowsAffected=command.ExecuteNonQuery();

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

        public static bool DeleteContact(int ContactID)
        {
            int RowsAffected = 0;
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"Delete contacts where ContactID=@ContactID";
            SqlCommand command=new SqlCommand(query,connection);
            command.Parameters.AddWithValue("@ContactID", ContactID);

            try
            {
                connection.Open();
                RowsAffected = command.ExecuteNonQuery();

            }

            catch(Exception ex)
            {
                return false;

            }

            finally
            {
                connection.Close();
            }

            return (RowsAffected > 0);


        }



        public static DataTable GetAllContact()
        {

            DataTable dt = new DataTable();

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);


            string query = "select *from Contacts";

            SqlCommand command = new SqlCommand(query, connection);

            try
            {

                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if(reader.HasRows)
                {
                    dt.Load(reader);
                }
                reader.Close();

            }


            catch(Exception ex)
            {

            }

            finally
            {
                connection.Close();
            }

            return dt;



        }

        static public bool isContactExist(int ID)
        {

          bool  isFound = false;


            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = "select Found=1 from Contacts where ContactID=@ContactID";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@ContactID", ID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                isFound = reader.HasRows;
                reader.Close();
            }

            catch(Exception ex)
            {
                isFound = false;
            }

            finally
            {
                connection.Close();
            }

            return isFound;

        }




    }
}
