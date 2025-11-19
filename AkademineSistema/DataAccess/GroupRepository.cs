using AkademineSistema.Domain.Models;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;

namespace AkademineSistema.DataAccess
{
    public class GroupRepository
    {
        public List<Group> GetAllGroups()
        {
            List<Group> groups = new List<Group>();

            try
            {
                using (MySqlConnection conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();

                    string query = "SELECT * FROM Groups_ ORDER BY Name";
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    MySqlDataReader reader = cmd.ExecuteReader();

                    while (reader.Read())
                    {
                        var group = new Group(
                            reader["Name"].ToString(),
                            reader["Code"].ToString()
                        )
                        {
                            Id = Convert.ToInt32(reader["Id"])
                        };
                        groups.Add(group);
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Klaida gaunant grupes: " + ex.Message);
            }

            return groups;
        }
        public Group GetGroupById(int id)
        {
            try
            {
                using (MySqlConnection conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();

                    string query = "SELECT * FROM Groups_ WHERE Id = @id";
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@id", id);

                    MySqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        return new Group(
                            reader["Name"].ToString(),
                            reader["Code"].ToString()
                        )
                        {
                            Id = Convert.ToInt32(reader["Id"])
                        };
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Klaida gaunant grupę: " + ex.Message);
            }

            return null;
        }
        public bool AddGroup(Group group)
        {
            try
            {
                using (MySqlConnection conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();

                    string query = "INSERT INTO Groups_ (Name, Code) VALUES (@name, @code)";
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@name", group.Name);
                    cmd.Parameters.AddWithValue("@code", group.Code);

                    return cmd.ExecuteNonQuery() > 0;
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Klaida pridedant grupę: " + ex.Message);
            }
        }
        public bool UpdateGroup(Group group)
        {
            try
            {
                using (MySqlConnection conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();

                    string query = "UPDATE Groups_ SET Name = @name, Code = @code WHERE Id = @id";
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@id", group.Id);
                    cmd.Parameters.AddWithValue("@name", group.Name);
                    cmd.Parameters.AddWithValue("@code", group.Code);

                    return cmd.ExecuteNonQuery() > 0;
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Klaida atnaujinant grupę: " + ex.Message);
            }
        }

        public bool DeleteGroup(int id)
        {
            try
            {
                using (MySqlConnection conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();

                    string query = "DELETE FROM Groups_ WHERE Id = @id";
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@id", id);

                    return cmd.ExecuteNonQuery() > 0;
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Klaida ištrinant grupę: " + ex.Message);
            }
        }

    }

}