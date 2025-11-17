using MediatR;
using StudentManagementSystemUsingCQRS.Data;
using StudentManagementSystemUsingCQRS.Models;


namespace StudentManagementSystemUsingCQRS.Commands.AddStudent
{
    public class AddStudentHandler : IRequestHandler<AddStudentCommand , int>
    {
        private readonly AppDbcontext _context;
        public AddStudentHandler(AppDbcontext context)
        {
            _context = context;
        }

        public async Task<int>  Handle(AddStudentCommand request, CancellationToken cancellationToken)
        {
            var student = new Student
            {
                Name = request.Name,
                Email = request.Email,
                Phone = request.Phone,
                Course = request.Course,


            };
            _context.Students.Add(student);
            await _context.SaveChangesAsync();
            return student.Id;
        }

    }
}
