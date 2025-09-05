using StudentApp.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace StudentApp.Services
{
    public class StudentService
    {
        private readonly List<Student> _students;
        public StudentService()
        {
            _students = GenerateStudents(100000);
        }

        private List<Student> GenerateStudents(int count)
        {
            var list = new List<Student>();
            var rnd = new Random();
            string[] firstNames = { "An", "Hao", "Cuong", "Dung", "Hieu", "Khanh", "Lan", "Mai", "Nga", "Phuong" };
            string[] lastNames = { "Nguyen", "Tran", "Le", "Pham", "Hoang", "Vu", "Dang", "Do", "Bui", "Vo" };
            for (int i = 1; i <= count; i++)
            {
                var fn = firstNames[rnd.Next(firstNames.Length)];
                var ln = lastNames[rnd.Next(lastNames.Length)];
                list.Add(new Student
                {
                    Id = i,
                    FirstName = fn,
                    MiddleName = "Van",
                    LastName = ln,
                    Birthday = DateTime.Now.AddYears(-rnd.Next(19, 25)).AddDays(rnd.Next(1, 365)),
                    EClass = "CT" + rnd.Next(1, 50),
                    Phone = "09" + rnd.Next(10000000, 99999999).ToString(),
                    Email = fn.ToLower() + i + "@example.com"
                });
            }
            return list;
        }

        public IEnumerable<Student> GetPaged(int page, int pageSize)
        {
            return _students.Skip((page - 1) * pageSize).Take(pageSize).ToList();
        }

        public int Count() => _students.Count;
    }
}
