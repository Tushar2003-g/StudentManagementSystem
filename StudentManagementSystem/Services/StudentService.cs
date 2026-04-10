using StudentManagementSystem.Models;
using StudentManagementSystem.Repositories;

namespace StudentManagementSystem.Services
{
    public class StudentService : IStudentService
    {
        private readonly IStudentRepository _repo;

        public StudentService(IStudentRepository repo)
        {
            _repo = repo;
        }

        public List<Student> GetStudents()
        {
            return _repo.GetAll();
        }

        public void AddStudent(Student student)
        {
            _repo.Add(student);
        }

        public void UpdateStudent(int id, Student student)
        {
            var existing = _repo.GetById(id);
            if (existing == null)
                throw new Exception("Student not found");

            existing.Name = student.Name;
            existing.Email = student.Email;
            existing.Age = student.Age;
            existing.Course = student.Course;

            _repo.Update(existing);
        }

        public void DeleteStudent(int id)
        {
            var student = _repo.GetById(id);
            if (student == null)
                throw new Exception("Student not found");

            _repo.Delete(student);
        }
    }
}