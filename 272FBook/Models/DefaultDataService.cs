using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Configuration;
using System.Data.SqlClient;
using System.Data.Common;
using System.Xml.Linq;
using System.Reflection;

namespace RandomCourseFBook.Models
{
    public class DefaultDataService
    {
        private String ConnectionString;
        public static List<MarkRange> markRanges = null;

        public DefaultDataService() {
            ConnectionString = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;

            markRanges = new List<MarkRange>();
            markRanges.Add(new MarkRange { Symbol = "F", MinOfRange = 0, MaxOfRange = 59 });
            markRanges.Add(new MarkRange { Symbol = "D", MinOfRange = 60, MaxOfRange = 64 });
            markRanges.Add(new MarkRange { Symbol = "D+", MinOfRange = 65, MaxOfRange = 69 });
            markRanges.Add(new MarkRange { Symbol = "C", MinOfRange = 70, MaxOfRange = 74 });
            markRanges.Add(new MarkRange { Symbol = "C+", MinOfRange = 75, MaxOfRange = 79 });
            markRanges.Add(new MarkRange { Symbol = "B", MinOfRange = 80, MaxOfRange = 84 });
            markRanges.Add(new MarkRange { Symbol = "B+", MinOfRange = 85, MaxOfRange = 89 });
            markRanges.Add(new MarkRange { Symbol = "A", MinOfRange = 90, MaxOfRange = 94 });
            markRanges.Add(new MarkRange { Symbol = "A+", MinOfRange = 95, MaxOfRange = 100 });
        }

        public List<Student> getAllStudentsByMarkRange(int min, int max)
        {
            List<Student> students = new List<Student>();
            string sql = "SELECT ID, firstname, lastname, sex, grade FROM Students WHERE grade BETWEEN @MinGrade AND @MaxGrade";

            using (SqlConnection conn = new SqlConnection(ConnectionString))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@MinGrade", min);
                cmd.Parameters.AddWithValue("@MaxGrade", max);

                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                //loop processes each row returned from your SQL query one by one.
                while (reader.Read())
                {
                    students.Add(new Student    // Simplified object creation
                    {   
                        ID = (int)reader["ID"], // Cleaner way: access column by name
                        FirstName = reader["firstname"].ToString(),
                        Surname = reader["lastname"].ToString(), 
                        Sex = reader["sex"].ToString(),
                        Grade = (int)reader["grade"]
                    });
                }
            }
            return students;
        }

        public List<Student> getAllStudentsBySexAndMarkRange(String sex, int min, int max)
        {
            List<Student> students = new List<Student>();
            string sql = "SELECT ID, firstname, lastname, sex, grade FROM Students WHERE sex = @Sex AND grade BETWEEN @MinGrade AND @MaxGrade";

            using (SqlConnection conn = new SqlConnection(ConnectionString))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@Sex", sex);
                cmd.Parameters.AddWithValue("@MinGrade", min);
                cmd.Parameters.AddWithValue("@MaxGrade", max);

                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    students.Add(new Student
                    {
                        ID = (int)reader["ID"],
                        FirstName = reader["firstname"].ToString(),
                        Surname = reader["lastname"].ToString(),
                        Sex = reader["sex"].ToString(),
                        Grade = (int)reader["grade"]
                    });
                }
            }
            return students;
        }

        public List<Image> getAllImages()
        {
            List<Image> images = new List<Image>();
            string sql = "SELECT StudentID, B64Image FROM Images";

            using (SqlConnection conn = new SqlConnection(ConnectionString))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    images.Add(new Image
                    {
                        StudentID = (int)reader["StudentID"],
                        ImageRaw = reader["B64Image"].ToString()
                    });
                }
            }
            return images;
        }


    }
}