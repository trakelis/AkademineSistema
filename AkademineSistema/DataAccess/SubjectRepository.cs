using AkademineSistema.Domain.Models;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;

namespace AkademineSistema.DataAccess
{
    public class SubjectRepository
    {
        public List<Subject> GetAllSubjects()
        {
            List<Subject> subjects = new List<Subject>();

            try
            {
                using (MySqlConnection conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();

                    string query = "SELECT * FROM Subjects ORDER BY Name";
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    MySqlDataReader reader = cmd.ExecuteReader();

                    while (reader.Read())
                    {
                        var subject = new Subject(
                            reader["Name"].ToString(),
                            reader["Code"].ToString(),
                            Convert.ToInt32(reader["Credits"]),
                            Convert.ToInt32(reader["TeacherId"])
                        )
                        {
                            Id = Convert.ToInt32(reader["Id"])
                        };
                        subjects.Add(subject);
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Klaida gaunant dalykus: " + ex.Message);
            }

            return subjects;
        }
        public Subject GetSubjectById(int id)
        {
            try
            {
                using (MySqlConnection conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();

                    string query = "SELECT * FROM Subjects WHERE Id = @id";
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@id", id);

                    MySqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        return new Subject(
                            reader["Name"].ToString(),
                            reader["Code"].ToString(),
                            Convert.ToInt32(reader["Credits"]),
                            Convert.ToInt32(reader["TeacherId"])
                        )
                        {
                            Id = Convert.ToInt32(reader["Id"])
                        };
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Klaida gaunant dalyką: " + ex.Message);
            }

            return null;
        }
        public List<Subject> GetSubjectsByTeacherId(int teacherId)
        {
            List<Subject> subjects = new List<Subject>();

            try
            {
                using (MySqlConnection conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();

                    string query = "SELECT * FROM Subjects WHERE TeacherId = @teacherId ORDER BY Name";
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@teacherId", teacherId);

                    MySqlDataReader reader = cmd.ExecuteReader();

                    while (reader.Read())
                    {
                        var subject = new Subject(
                            reader["Name"].ToString(),
                            reader["Code"].ToString(),
                            Convert.ToInt32(reader["Credits"]),
                            Convert.ToInt32(reader["TeacherId"])
                        )
                        {
                            Id = Convert.ToInt32(reader["Id"])
                        };
                        subjects.Add(subject);
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Klaida gaunant dėstytojo dalykus: " + ex.Message);
            }

            return subjects;
        }

        public bool AddSubject(Subject subject)
        {
            try
            {
                using (MySqlConnection conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();

                    string query = "INSERT INTO Subjects (Name, Code, Credits, TeacherId) VALUES (@name, @code, @credits, @teacherId)";
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@name", subject.Name);
                    cmd.Parameters.AddWithValue("@code", subject.Code);
                    cmd.Parameters.AddWithValue("@credits", subject.Credits);
                    cmd.Parameters.AddWithValue("@teacherId", subject.TeacherId);

                    return cmd.ExecuteNonQuery() > 0;
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Klaida pridedant dalyką: " + ex.Message);
            }
        }

        public bool UpdateSubject(Subject subject)
        {
            try
            {
                using (MySqlConnection conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();

                    string query = "UPDATE Subjects SET Name = @name, Code = @code, Credits = @credits, TeacherId = @teacherId WHERE Id = @id";
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@id", subject.Id);
                    cmd.Parameters.AddWithValue("@name", subject.Name);
                    cmd.Parameters.AddWithValue("@code", subject.Code);
                    cmd.Parameters.AddWithValue("@credits", subject.Credits);
                    cmd.Parameters.AddWithValue("@teacherId", subject.TeacherId);

                    return cmd.ExecuteNonQuery() > 0;
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Klaida atnaujinant dalyką: " + ex.Message);
            }
        }

        public bool DeleteSubject(int id)
        {
            try
            {
                using (MySqlConnection conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();

                    string query = "DELETE FROM Subjects WHERE Id = @id";
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@id", id);

                    return cmd.ExecuteNonQuery() > 0;
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Klaida ištrinant dalyką: " + ex.Message);
            }
        }
    }
}