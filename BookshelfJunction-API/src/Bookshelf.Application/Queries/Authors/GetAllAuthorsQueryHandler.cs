using Bookshelf.Application.DTOs;
using Bookshelf.Application.Interfaces;
using MediatR;

namespace Bookshelf.Application.Queries.Authors
{
    public class GetAllAuthorsQueryHandler : IRequestHandler<GetAllAuthorsQuery, IEnumerable<AuthorDto>>
    {
        private readonly IAuthorRepository _authorRepository;

        public GetAllAuthorsQueryHandler(IAuthorRepository authorRepository)
            => _authorRepository = authorRepository;

        public async Task<IEnumerable<AuthorDto>> Handle(GetAllAuthorsQuery request, CancellationToken cancellationToken)
        {
            var authors = await _authorRepository.GetAllAsync(cancellationToken);
            return authors.Select(a => new AuthorDto(
                a.Id, a.FirstName, a.LastName, a.FullName, a.Email, a.Bio, a.BirthDate, a.CreatedAt));
        }
    }
}
