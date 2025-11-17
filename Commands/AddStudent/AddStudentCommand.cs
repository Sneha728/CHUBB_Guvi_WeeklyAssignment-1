using MediatR;
using StudentManagementSystemUsingCQRS.Models;

namespace StudentManagementSystemUsingCQRS.Commands.AddStudent
{
    
       public record AddStudentCommand(
       string Name,
       string Email,
       string Phone,
       string Course
   ) : IRequest<int>;
    
}
