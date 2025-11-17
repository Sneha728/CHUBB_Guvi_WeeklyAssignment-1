using MediatR;
using StudentManagementSystemUsingCQRS.Data;
using Microsoft.EntityFrameworkCore;
namespace StudentManagementSystemUsingCQRS.Commands.DeleteStudent
{
    public class DeleteStudentHandler : IRequestHandler<DeleteStudentCommand, int>
    {
        private readonly AppDbcontext _context;
        public DeleteStudentHandler(AppDbcontext context)
        {
            _context = context;
        }

        public async Task<int> Handle(DeleteStudentCommand request, CancellationToken cancellationToken)
        {
            var student = await _context.Students
                .FirstOrDefaultAsync(s => s.Id == request.id, cancellationToken);
            if (student == null)
            {
                return 0;
            }
            _context.Students.Remove(student);
            await _context.SaveChangesAsync(cancellationToken);
            return student.Id;
        }
    }
}
