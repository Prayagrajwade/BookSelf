using Bookshelf.Application.DTOs;
using Bookshelf.Application.Interfaces;
using Bookshelf.Domain.Entities;
using MediatR;

namespace Bookshelf.Application.Commands.Authors
{
    public class CreateAuthorCommandHandler : IRequestHandler<CreateAuthorCommand, AuthorDto>
    {
        private readonly IAuthorRepository _authorRepository;
        private readonly IUnitOfWork _unitOfWork;

        public CreateAuthorCommandHandler(IAuthorRepository authorRepository, IUnitOfWork unitOfWork)
        {
            _authorRepository = authorRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<AuthorDto> Handle(CreateAuthorCommand request, CancellationToken cancellationToken)
        {
            var author = Author.Create(request.FirstName, request.LastName,
                request.Email, request.Bio, request.BirthDate);

            await _authorRepository.AddAsync(author, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return new AuthorDto(author.Id, author.FirstName, author.LastName,
                author.FullName, author.Email, author.Bio, author.BirthDate, author.CreatedAt);
        }
    }
}
