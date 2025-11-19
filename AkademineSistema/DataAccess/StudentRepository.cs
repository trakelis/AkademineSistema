using AkademineSistema.Domain.Models;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;

namespace AkademineSistema.DataAccess
{
    public class StudentRepository
    {
        // Gauti visus studentus
        public List<Student> GetAllStudents()
        {
            List<Student> students = new List<Student>();

            try
            {
                using (MySqlConnection conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();

                    string query = @"
                        SELECT u.Id, u.FirstName, u.LastName, s.StudentNumber, s.GroupId 
                        FROM Users u
                        JOIN Students s ON u.Id = s.Id
                        ORDER BY u.FirstName";

                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    MySqlDataReader reader = cmd.ExecuteReader();

                    while (reader.Read())
                    {
                        var student = new Student(
                            reader["FirstName"].ToString(),
                            reader["LastName"].ToString(),
                            reader["StudentNumber"].ToString()
                        )
                        {
                            Id = Convert.ToInt32(reader["Id"]),
                            GroupId = reader["GroupId"] != DBNull.Value ? Convert.ToInt32(reader["GroupId"]) : 0
                        };
                        students.Add(student);
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Klaida gaunant studentus: " + ex.Message);
            }

            return students;
        }
        public Student GetStudentById(int id)
        {
            try
            {
                using (MySqlConnection conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();

                    string query = @"
                        SELECT u.Id, u.FirstName, u.LastName, s.StudentNumber, s.GroupId 
                        FROM Users u
                        JOIN Students s ON u.Id = s.Id
                        WHERE u.Id = @id";

                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@id", id);

                    MySqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        return new Student(
                            reader["FirstName"].ToString(),
                            reader["LastName"].ToString(),
                            reader["StudentNumber"].ToString()
                        )
                        {
                            Id = Convert.ToInt32(reader["Id"]),
                            GroupId = reader["GroupId"] != DBNull.Value ? Convert.ToInt32(reader["GroupId"]) : 0
                        };
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Klaida gaunant studentą: " + ex.Message);
            }

            return null;
        }
        public bool AddStudent(Student student)
        {
            try
            {
                using (MySqlConnection conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();

                    string userQuery = "INSERT INTO Users (UserType, FirstName, LastName) VALUES (@type, @firstName, @lastName)";
                    MySqlCommand userCmd = new MySqlCommand(userQuery, conn);
                    userCmd.Parameters.AddWithValue("@type", "Student");
                    userCmd.Parameters.AddWithValue("@firstName", student.FirstName);
                    userCmd.Parameters.AddWithValue("@lastName", student.LastName);

                    userCmd.ExecuteNonQuery();
                    int studentId = (int)userCmd.LastInsertedId;

                    string studentQuery = "INSERT INTO Students (Id, StudentNumber, GroupId) VALUES (@id, @studentNumber, @groupId)";
                    MySqlCommand studentCmd = new MySqlCommand(studentQuery, conn);
                    studentCmd.Parameters.AddWithValue("@id", studentId);
                    studentCmd.Parameters.AddWithValue("@studentNumber", student.StudentNumber);
                    studentCmd.Parameters.AddWithValue("@groupId", student.GroupId > 0 ? (object)student.GroupId : DBNull.Value);

                    return studentCmd.ExecuteNonQuery() > 0;
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Klaida pridedant studentą: " + ex.Message);
            }
        }

        public bool UpdateStudent(Student student)
        {
            try
            {
                using (MySqlConnection conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();

                    string userQuery = "UPDATE Users SET FirstName = @firstName, LastName = @lastName WHERE Id = @id";
                    MySqlCommand userCmd = new MySqlCommand(userQuery, conn);
                    userCmd.Parameters.AddWithValue("@id", student.Id);
                    userCmd.Parameters.AddWithValue("@firstName", student.FirstName);
                    userCmd.Parameters.AddWithValue("@lastName", student.LastName);

                    userCmd.ExecuteNonQuery();

                    string studentQuery = "UPDATE Students SET GroupId = @groupId WHERE Id = @id";
                    MySqlCommand studentCmd = new MySqlCommand(studentQuery, conn);
                    studentCmd.Parameters.AddWithValue("@id", student.Id);
                    studentCmd.Parameters.AddWithValue("@groupId", student.GroupId > 0 ? (object)student.GroupId : DBNull.Value);

                    return studentCmd.ExecuteNonQuery() > 0;
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Klaida atnaujinant studentą: " + ex.Message);
            }
        }
        public bool DeleteStudent(int id)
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
                throw new Exception("Klaida ištrinant studentą: " + ex.Message);
            }
        }       
    }
}