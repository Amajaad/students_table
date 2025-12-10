using StudentsLibrary;
using System.Collections.Generic;
using System.Linq;

namespace StudentLibrary
{
    public class StudentList
    {
        private List<Student> students = new List<Student>();

        public List<Student> GetAll() => students;

        public void add(Student s)
        {
            students.Add(s);
        }

        public void delete(int id)
        {
            var s = students.FirstOrDefault(x => x.Id == id);
            if (s != null)
                students.Remove(s);
        }

        public void Update(Student updated)
        {
            var s = students.FirstOrDefault(x => x.Id == updated.Id);
            if (s != null)
            {
                s.FullName = updated.FullName;
                s.Age = updated.Age;
                s.Department = updated.Department;
            }
        }

        public Student Search(int id)
        {
            return students.FirstOrDefault(x => x.Id == id);
        }
    }
}
