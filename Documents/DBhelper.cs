using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Data.OleDb.OleDbConnection;

namespace Documents
{
    internal class DBhelper
    {
        private readonly string _connectionString = $"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=D:\\DBs\\Document.accdb;Persist Security Info=False;OLE DB Services=-1";

        public void GetGridView(DataGridView dgv)
        {
            try
            {
                using (OleDbConnection con = new OleDbConnection(_connectionString))
                {
                    con.Open();
                    string sql = "SELECT * FROM Работники";

                    using (OleDbCommand cmd = new OleDbCommand(sql, con))
                    {
                        using (OleDbDataAdapter adapter = new OleDbDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            adapter.Fill(dt);

                            dgv.DataSource = dt;
                        }
                    }

                    con.Close();
                }
            }
            catch (Exception ex) 
            {
                MessageBox.Show(ex.Message, "Ошибка!");   
            }
        }

        public Rabotniki GetEmp(int ID)
        {
            try
            {
                using (OleDbConnection con = new OleDbConnection(_connectionString))
                {
                    con.Open();
                    string sql = "SELECT * FROM Работники WHERE ID=@ID";

                    using (OleDbCommand cmd = new OleDbCommand(sql, con))
                    {
                        cmd.Parameters.AddWithValue("@ID", ID);
                        using (OleDbDataAdapter adapter = new OleDbDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            adapter.Fill(dt);

                            if (dt.Rows.Count == 0)
                            {
                                return null;
                            }

                            DataRow row = dt.Rows[0];
                            Rabotniki emp = new Rabotniki
                            {
                                ID = Convert.ToInt32(row["ID"]),
                                FirstName = row["Имя"].ToString(),
                                SecondName = row["Фамилия"].ToString(),
                                Mail = row["Почта"].ToString(),
                                Phone = row["Номер_телефона"].ToString(),
                                Department = row["Отдел"].ToString(),
                                Salary = row["Зарплата"].ToString()
                            };

                            return emp;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка!");
                return null;
            }
        }

        public void DeleteEmployee(int id)
        {
            try
            {
                using (OleDbConnection con = new OleDbConnection(_connectionString))
                {
                    con.Open();
                    string sql = "DELETE FROM Работники WHERE id=@id";

                    using (OleDbCommand cmd = new OleDbCommand(sql, con))
                    {
                        cmd.Parameters.AddWithValue("@id", id);

                        cmd.ExecuteNonQuery();
                    }
                    con.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка!");
            }
        }

        public void AddEmployee(Rabotniki employee)
        {
            try
            {
                using (OleDbConnection con = new OleDbConnection(_connectionString))
                {
                    con.Open();
                    string sql = "INSERT INTO Работники (Имя, Фамилия, Почта, Номер_телефона, Отдел, Зарплата) VALUES (@firstname, @secondname, @mail, @phone, @department, @salary)";

                    using (OleDbCommand cmd = new OleDbCommand(sql, con))
                    {
                        cmd.Parameters.AddWithValue("@firstname", employee.FirstName);
                        cmd.Parameters.AddWithValue("@secondname", employee.SecondName);
                        cmd.Parameters.AddWithValue("@mail", employee.Mail);
                        cmd.Parameters.AddWithValue("@phone", employee.Phone);
                        cmd.Parameters.AddWithValue("@department", employee.Department);
                        cmd.Parameters.AddWithValue("@salary", employee.Salary);

                        cmd.ExecuteNonQuery();
                    }
                    con.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка!");
            }
        }

        public void UpdateEmployee(Rabotniki employee)
        {
            try
            {
                using (OleDbConnection con = new OleDbConnection(_connectionString))
                {
                    con.Open();
                    string sql = "UPDATE Работники SET Имя=@firstname, Фамилия=@secondname, Почта=@mail, Номер_телефона=@phone, Отдел=@department, Зарплата=@salary WHERE id=@id";

                    using (OleDbCommand cmd = new OleDbCommand(sql, con))
                    {
                        cmd.Parameters.AddWithValue("@firstname", employee.FirstName);
                        cmd.Parameters.AddWithValue("@secondname", employee.SecondName);
                        cmd.Parameters.AddWithValue("@mail", employee.Mail);
                        cmd.Parameters.AddWithValue("@phone", employee.Phone);
                        cmd.Parameters.AddWithValue("@department", employee.Department);
                        cmd.Parameters.AddWithValue("@salary", employee.Salary);
                        cmd.Parameters.AddWithValue("@id", employee.ID);

                        cmd.ExecuteNonQuery();
                    }
                    con.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка!");
            }
        }

        public DataTable SearchEmployees(string searchText, string searchField = "Фамилия")
        {
            try
            {
                using (OleDbConnection con = new OleDbConnection(_connectionString))
                {
                    con.Open();

                    string sql;
                    OleDbCommand cmd;

                    switch (searchField)
                    {
                        case "Поиск по...":
                        case "Все поля":
                            return SearchAllFields(searchText);

                        case "ID":
                            sql = "SELECT * FROM Работники WHERE ID = @searchValue";
                            cmd = new OleDbCommand(sql, con);
                            if (int.TryParse(searchText, out int id))
                            {
                                cmd.Parameters.AddWithValue("@searchValue", id);
                            }
                            else
                            {
                                return new DataTable();
                            }
                            break;

                        case "Имя":
                            sql = "SELECT * FROM Работники WHERE Имя LIKE @searchValue";
                            cmd = new OleDbCommand(sql, con);
                            cmd.Parameters.AddWithValue("@searchValue", $"%{searchText}%");
                            break;

                        case "Отдел":
                            sql = "SELECT * FROM Работники WHERE Отдел LIKE @searchValue";
                            cmd = new OleDbCommand(sql, con);
                            cmd.Parameters.AddWithValue("@searchValue", $"%{searchText}%");
                            break;

                        case "Почта":
                            sql = "SELECT * FROM Работники WHERE Почта LIKE @searchValue";
                            cmd = new OleDbCommand(sql, con);
                            cmd.Parameters.AddWithValue("@searchValue", $"%{searchText}%");
                            break;

                        case "Фамилия":
                        default:
                            return SearchAllFields(searchText);
                    }

                    using (OleDbDataAdapter adapter = new OleDbDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        return dt;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при поиске: {ex.Message}", "Ошибка!");
                return new DataTable();
            }
        }

        public DataTable SearchAllFields(string searchText)
        {
            try
            {
                using (OleDbConnection con = new OleDbConnection(_connectionString))
                {
                    con.Open();

                    if (int.TryParse(searchText, out int possibleId))
                    {
                        string sqlById = "SELECT * FROM Работники WHERE ID = @id";
                        using (OleDbCommand cmdById = new OleDbCommand(sqlById, con))
                        {
                            cmdById.Parameters.AddWithValue("@id", possibleId);
                            using (OleDbDataAdapter adapter = new OleDbDataAdapter(cmdById))
                            {
                                DataTable dtById = new DataTable();
                                adapter.Fill(dtById);

                                if (dtById.Rows.Count > 0)
                                {
                                    return dtById;
                                }
                            }
                        }
                    }

                    string sql = @"SELECT * FROM Работники 
                          WHERE Фамилия LIKE @searchValue 
                             OR Имя LIKE @searchValue 
                             OR Отдел LIKE @searchValue 
                             OR Почта LIKE @searchValue 
                             OR Номер_телефона LIKE @searchValue 
                             OR Зарплата LIKE @searchValue";

                    using (OleDbCommand cmd = new OleDbCommand(sql, con))
                    {
                        cmd.Parameters.AddWithValue("@searchValue", $"%{searchText}%");

                        using (OleDbDataAdapter adapter = new OleDbDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            adapter.Fill(dt);
                            return dt;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при поиске: {ex.Message}", "Ошибка!");
                return new DataTable();
            }
        }
    }
}
