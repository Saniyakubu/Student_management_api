namespace StudentManagementApi.Model


{

//    {
//  "name": "Computer Science",
//  "description": "Department responsible for computer science, software development, programming and information technology."
//}
public class DepartmentModel
    {
        public string Id { set; get; } = Guid.NewGuid().ToString();

        public string Name { set; get; } = string.Empty;
        public string Description { set; get; } = string.Empty;

        public List<StudentModel> Students { set; get; } = [];
        //public List<StudentModel> Students { set; get; } = new();

    }
}
