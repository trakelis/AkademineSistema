using AkademineSistema.Domain.Models;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;

namespace AkademineSistema.DataAccess
{
    public class TeacherRepository
    {
        public List<Teacher> GetAllTeachers()
        {
            List<Teacher> teachers = new List<Teacher>();

            try
            {
                using (MySqlConnection conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();

                    string query = @"
                        SELECT u.Id, u.FirstName, u.LastName 
                        FROM Users u
                        WHERE u.UserType = 'Teacher'
                        ORDER BY u.FirstName";

                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    MySqlDataReader reader = cmd.ExecuteReader();

                    while (reader.Read())
                    {
                        var teacher = new Teacher(
                            reader["FirstName"].ToString(),
                            reader["LastName"].ToString()
                        )
                        {
                            Id = Convert.ToInt32(reader["Id"])
                        };
                        teachers.Add(teacher);
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Klaida gaunant dėstytojus: " + ex.Message);
            }

            return teachers;
        }

        public Teacher GetTeacherById(int id)
        {
            try
            {
                using (MySqlConnection conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();

                    string query = @"
                        SELECT u.Id, u.FirstName, u.LastName 
                        FROM Users u
                        WHERE u.Id = @id AND u.UserType = 'Teacher'";

                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@id", id);

                    MySqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        return new Teacher(
                            reader["FirstName"].ToString(),
                            reader["LastName"].ToString()
                        )
                        {
                            Id = Convert.ToInt32(reader["Id"])
                        };
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Klaida gaunant dėstytoją: " + ex.Message);
            }

            return null;
        }

        public bool AddTeacher(Teacher teacher)
        {
            try
            {
                using (MySqlConnection conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();

                    string userQuery = "INSERT INTO Users (UserType, FirstName, LastName) VALUES (@type, @firstName, @lastName)";
                    MySqlCommand userCmd = new MySqlCommand(userQuery, conn);
                    userCmd.Parameters.AddWithValue("@type", "Teacher");
                    userCmd.Parameters.AddWithValue("@firstName", teacher.FirstName);
                    userCmd.Parameters.AddWithValue("@lastName", teacher.LastName);

                    userCmd.ExecuteNonQuery();
                    int teacherId = (int)userCmd.LastInsertedId;

                    string teacherQuery = "INSERT INTO Teachers (Id) VALUES (@id)";
                    MySqlCommand teacherCmd = new MySqlCommand(teacherQuery, conn);
                    teacherCmd.Parameters.AddWithValue("@id", teacherId);

                    return teacherCmd.ExecuteNonQuery() > 0;
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Klaida pridedant dėstytoją: " + ex.Message);
            }
        }

        public bool UpdateTeacher(Teacher teacher)
        {
            try
            {
                using (MySqlConnection conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();

                    string query = "UPDATE Users SET FirstName = @firstName, LastName = @lastName WHERE Id = @id";
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@id", teacher.Id);
                    cmd.Parameters.AddWithValue("@firstName", teacher.FirstName);
                    cmd.Parameters.AddWithValue("@lastName", teacher.LastName);

                    return cmd.ExecuteNonQuery() > 0;
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Klaida atnaujinant dėstytoją: " + ex.Message);
            }
        }

        public bool DeleteTeacher(int id)
        {
            try
            {
                using (MySqlConnection conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();

                    string query = "DELETE FROM Users WHERE Id = @id";
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@id", id);

                    return cmd.ExecuteNonQuery() > 0;
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Klaida ištrinant dėstytoją: " + ex.Message);
            }
        }
    }
}