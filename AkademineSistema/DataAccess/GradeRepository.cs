using AkademineSistema.Domain.Models;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;

namespace AkademineSistema.DataAccess
{
    public class GradeRepository
    {
  
        public List<GradeWithStudentInfo> GetGradesBySubjectIdWithStudentInfo(int subjectId)
        {
            List<GradeWithStudentInfo> gradesWithInfo = new List<GradeWithStudentInfo>();

            try
            {
                using (MySqlConnection conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();

                    string query = @"
                        SELECT 
                            g.Id,
                            g.StudentId,
                            g.SubjectId,
                            g.Value,
                            g.DateAssigned,
                            g.Notes,
                            u.FirstName,
                            u.LastName
                        FROM Grades g
                        JOIN Students s ON g.StudentId = s.Id
                        JOIN Users u ON s.Id = u.Id
                        WHERE g.SubjectId = @subjectId
                        ORDER BY u.FirstName, u.LastName";

                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@subjectId", subjectId);

                    MySqlDataReader reader = cmd.ExecuteReader();

                    while (reader.Read())
                    {
                        var gradeInfo = new GradeWithStudentInfo
                        {
                            GradeId = Convert.ToInt32(reader["Id"]),
                            StudentId = Convert.ToInt32(reader["StudentId"]),
                            SubjectId = Convert.ToInt32(reader["SubjectId"]),
                            Value = Convert.ToInt32(reader["Value"]),
                            DateAssigned = Convert.ToDateTime(reader["DateAssigned"]),
                            Notes = reader["Notes"] != DBNull.Value ? reader["Notes"].ToString() : "",
                            StudentFirstName = reader["FirstName"].ToString(),
                            StudentLastName = reader["LastName"].ToString()
                        };
                        gradesWithInfo.Add(gradeInfo);
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Klaida gaunant dalykų pažymius su studentų duomenimis: " + ex.Message);
            }

            return gradesWithInfo;
        }

        public bool UpdateGrade(Grade grade)
        {
            try
            {
                using (MySqlConnection conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();

                    string query = @"
                        UPDATE Grades
                        SET Value = @value, Notes = @notes
                        WHERE Id = @id";

                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@id", grade.Id);
                    cmd.Parameters.AddWithValue("@value", grade.Value);
                    cmd.Parameters.AddWithValue("@notes", grade.Notes ?? "");

                    return cmd.ExecuteNonQuery() > 0;
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Klaida atnaujinant pažymį: " + ex.Message);
            }
        }

     
        public GradeStatistics GetSubjectStatistics(int subjectId)
        {
            try
            {
                using (MySqlConnection conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();

                    string query = @"
                        SELECT 
                            COUNT(*) AS TotalGrades,
                            AVG(Value) AS AverageGrade,
                            MAX(Value) AS HighestGrade,
                            MIN(Value) AS LowestGrade
                        FROM Grades
                        WHERE SubjectId = @subjectId";

                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@subjectId", subjectId);

                    MySqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        return new GradeStatistics
                        {
                            TotalGrades = Convert.ToInt32(reader["TotalGrades"]),
                            AverageGrade = reader["AverageGrade"] != DBNull.Value ? Math.Round(Convert.ToDouble(reader["AverageGrade"]), 2) : 0,
                            HighestGrade = reader["HighestGrade"] != DBNull.Value ? Convert.ToInt32(reader["HighestGrade"]) : 0,
                            LowestGrade = reader["LowestGrade"] != DBNull.Value ? Convert.ToInt32(reader["LowestGrade"]) : 0
                        };
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Klaida gaunant statistiką: " + ex.Message);
            }

            return null;
        }
        public List<StudentGradeWithFullInfo> GetStudentGradesWithFullInfo(int studentId)
        {
            List<StudentGradeWithFullInfo> result = new List<StudentGradeWithFullInfo>();

            try
            {
                using (MySqlConnection conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();

                    string query = @"
                SELECT 
                    g.Id,
                    g.StudentId,
                    g.SubjectId,
                    g.Value,
                    g.DateAssigned,
                    g.Notes,
                    s.Name AS SubjectName,
                    s.Code AS SubjectCode,
                    s.Credits,
                    u.FirstName AS TeacherFirstName,
                    u.LastName AS TeacherLastName
                FROM Grades g
                JOIN Subjects s ON g.SubjectId = s.Id
                JOIN Teachers t ON s.TeacherId = t.Id
                JOIN Users u ON t.Id = u.Id
                WHERE g.StudentId = @studentId
                ORDER BY g.DateAssigned DESC";

                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@studentId", studentId);

                    MySqlDataReader reader = cmd.ExecuteReader();

                    while (reader.Read())
                    {
                        result.Add(new StudentGradeWithFullInfo
                        {
                            GradeId = Convert.ToInt32(reader["Id"]),
                            StudentId = Convert.ToInt32(reader["StudentId"]),
                            SubjectId = Convert.ToInt32(reader["SubjectId"]),
                            Value = Convert.ToInt32(reader["Value"]),
                            DateAssigned = Convert.ToDateTime(reader["DateAssigned"]),
                            Notes = reader["Notes"] != DBNull.Value ? reader["Notes"].ToString() : "",
                            SubjectName = reader["SubjectName"].ToString(),
                            SubjectCode = reader["SubjectCode"].ToString(),
                            Credits = Convert.ToInt32(reader["Credits"]),
                            TeacherFirstName = reader["TeacherFirstName"].ToString(),
                            TeacherLastName = reader["TeacherLastName"].ToString()
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Klaida: " + ex.Message);
            }

            return result;
        }

        public StudentGradeStatistics GetStudentStatistics(int studentId)
        {
            try
            {
                using (MySqlConnection conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();

                    string query = @"
                        SELECT 
                            COUNT(*) AS TotalGrades,
                            AVG(Value) AS AverageGrade,
                            MAX(Value) AS HighestGrade,
                            MIN(Value) AS LowestGrade
                        FROM Grades
                        WHERE StudentId = @studentId";

                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@studentId", studentId);

                    MySqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        return new StudentGradeStatistics
                        {
                            TotalGrades = Convert.ToInt32(reader["TotalGrades"]),
                            AverageGrade = reader["AverageGrade"] != DBNull.Value ? Math.Round(Convert.ToDouble(reader["AverageGrade"]), 2) : 0,
                            HighestGrade = reader["HighestGrade"] != DBNull.Value ? Convert.ToInt32(reader["HighestGrade"]) : 0,
                            LowestGrade = reader["LowestGrade"] != DBNull.Value ? Convert.ToInt32(reader["LowestGrade"]) : 0
                        };
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Klaida gaunant studentų statistiką: " + ex.Message);
            }

            return null;
        }
    }












    public class GradeWithStudentInfo
    {
        public int GradeId { get; set; }
        public int StudentId { get; set; }
        public int SubjectId { get; set; }
        public int Value { get; set; }
        public DateTime DateAssigned { get; set; }
        public string Notes { get; set; }
        public string StudentFirstName { get; set; }
        public string StudentLastName { get; set; }

        public string StudentFullName => $"{StudentFirstName} {StudentLastName}";
    }

    public class GradeWithFullInfo
    {
        public int GradeId { get; set; }
        public int StudentId { get; set; }
        public int SubjectId { get; set; }
        public int Value { get; set; }
        public DateTime DateAssigned { get; set; }
        public string Notes { get; set; }
        public string StudentFirstName { get; set; }
        public string StudentLastName { get; set; }
        public string SubjectName { get; set; }
        public string TeacherFirstName { get; set; }
        public string TeacherLastName { get; set; }

        public string StudentFullName => $"{StudentFirstName} {StudentLastName}";
        public string TeacherFullName => $"{TeacherFirstName} {TeacherLastName}";
    }

    
    public class GradeStatistics
    {
        public int TotalGrades { get; set; }
        public double AverageGrade { get; set; }
        public int HighestGrade { get; set; }
        public int LowestGrade { get; set; }
    }

   
    public class StudentGradeStatistics
    {
        public int TotalGrades { get; set; }
        public double AverageGrade { get; set; }
        public int HighestGrade { get; set; }
        public int LowestGrade { get; set; }
    }
    public class StudentGradeWithFullInfo
    {
        public int GradeId { get; set; }
        public int StudentId { get; set; }
        public int SubjectId { get; set; }
        public int Value { get; set; }
        public DateTime DateAssigned { get; set; }
        public string Notes { get; set; }
        public string SubjectName { get; set; }
        public string SubjectCode { get; set; }
        public int Credits { get; set; }
        public string TeacherFirstName { get; set; }
        public string TeacherLastName { get; set; }
    }
}