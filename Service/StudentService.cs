using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentManagementApi.Data;
using StudentManagementApi.DTO;
using StudentManagementApi.Model;

namespace StudentManagementApi.Service
{
    public class StudentService(StudentDbContext _context) : IStudentService
    {
        public async Task<List<StudentResDTO>> GetAllStudentAsync()
        {
            return await _context.Students
                 .Select(s => new StudentResDTO
                 {
                     Id = s.Id,
                     FirstName = s.FirstName,
                     LastName = s.LastName,
                     Email = s.Email,
                     PhoneNumber = s.PhoneNumber,
                     DateOfBirth = s.DateOfBirth,
                     RegistrationDate = s.RegistrationDate,
                     DepartmentId = s.DepartmentId,
                 })
                 .ToListAsync();
        }

        public async Task<StudentResDTO?> GetStudentByIdAsync(string? ID)
        {

            var student = await _context.Students
         .Where(s => s.Id == ID)
         .Select(s => new StudentResDTO
         {
             Id = s.Id,
             FirstName = s.FirstName,
             LastName = s.LastName,
             Email = s.Email,
             PhoneNumber = s.PhoneNumber,
             DateOfBirth = s.DateOfBirth,
             RegistrationDate = s.RegistrationDate,
             DepartmentId = s.DepartmentId,
         }).FirstOrDefaultAsync();


            return student;



           
        }

        public async Task<StudentResDTO?> CreateStudentAsync(StudentCreateDTO s)
        {
            // The foreign key must point at a real department
            var departmentExists = await _context.Departments
                .AnyAsync(d => d.Id == s.DepartmentId);

            if (!departmentExists) return null;

            var newStudent = new StudentModel
            {
                FirstName = s.FirstName,
                LastName = s.LastName,
                Email = s.Email,
                PhoneNumber = s.PhoneNumber,
                DateOfBirth = s.DateOfBirth,
                RegistrationDate = s.RegistrationDate,
                DepartmentId = "s.DepartmentId"
            };

            _context.Students.Add(newStudent);
            await _context.SaveChangesAsync();

            return new StudentResDTO
            {
                Id = newStudent.Id,
                FirstName = newStudent.FirstName,
                LastName = newStudent.LastName,
                Email = newStudent.Email,
                PhoneNumber = newStudent.PhoneNumber,
                DateOfBirth = newStudent.DateOfBirth,
                RegistrationDate = newStudent.RegistrationDate,
                DepartmentId = "newStudent.DepartmentId"
            };
        }
    }
}
