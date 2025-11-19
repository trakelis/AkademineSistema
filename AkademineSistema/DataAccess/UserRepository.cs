using AkademineSistema.Domain.Models;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;

namespace AkademineSistema.DataAccess
{
    public class UserRepository
    {
        public User GetUserByFirstAndLastName(string firstName, string lastName)
        {
            try
            {
                using (MySqlConnection conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();

                    string query = "SELECT * FROM Users WHERE FirstName = @firstName AND LastName = @lastName";
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@firstName", firstName);
                    cmd.Parameters.AddWithValue("@lastName", lastName);

                    MySqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        int id = Convert.ToInt32(reader["Id"]);
                        string userType = reader["UserType"].ToString();


                        if (userType == "Administrator")
                        {
                            return new Administrator(firstName, lastName) { Id = id };
                        }
                        else if (userType == "Teacher")
                        {
                            return new Teacher(firstName, lastName) { Id = id };
                        }
                        else if (userType == "Student")
                        {
                            string studentNumber = GetStudentNumber(id);
                            return new Student(firstName, lastName, studentNumber) { Id = id };
                        }
                    }

                    return null;
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Klaida ieškant naudotojo: " + ex.Message);
            }
        }

        private string GetStudentNumber(int userId)
        {
            try
            {
                using (MySqlConnection conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    string query = "SELECT StudentNumber FROM Students WHERE Id = @userId";
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@userId", userId);

                    object result = cmd.ExecuteScalar();
                    return result != null ? result.ToString() : "UNKNOWN";
                }
            }
            catch
            {
                return "UNKNOWN";
            }
        }

    }
}