using Microsoft.AspNetCore.Mvc;
using StudentManagementApi.DTO;
using StudentManagementApi.Model;

namespace StudentManagementApi.Service
{
    public interface IStudentService
    {
        //public List<BookData> GetAllBooks()
        //{
        //    return Books.bookList;
        //}
        //List<BookData> GetAllBooks();

        Task<List<StudentResDTO>> GetAllStudentAsync();

        Task<StudentResDTO?> GetStudentByIdAsync(string ID);
        Task<StudentResDTO?> CreateStudentAsync(StudentCreateDTO s);


    }
}
