namespace StudentManagementApi.DTO
{
    public class StudentResDTO
    {
        public string Id { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public DateOnly DateOfBirth { get; set; }
        public DateOnly RegistrationDate { get; set; }
        public string DepartmentId { get; set; } = string.Empty;

    }
}
