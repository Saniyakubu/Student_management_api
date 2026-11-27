namespace StudentManagementApi.Model
{

public class StudentModel
    {
        public string Id { set; get; } = Guid.NewGuid().ToString();
        public string FirstName { set; get; } = string.Empty;
        public string LastName { set; get; } = string.Empty;
        public string Email { set; get; } = string.Empty;
        public string PhoneNumber { set; get; } = string.Empty;
        public DateOnly DateOfBirth { set; get; }
        public DateOnly RegistrationDate { set; get; } 

        public string DepartmentId { set; get; } = string.Empty;

        public DepartmentModel? Department { set; get; }

    }
}
