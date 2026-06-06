using MediatR;
using SecureLoginHub.Domain.Contracts.v1.Repositories;
using SecureLoginHub.Domain.Dto.v1.Users;
using SecureLoginHub.Domain.Exceptions.v1;
using SecureLoginHub.Domain.Mappers;

namespace SecureLoginHub.Infra.Data.Queries.v1.GetUserById;

public class GetUserByIdQueryHandler : IRequestHandler<GetUserByIdQuery, UserDetailsDto>
{
    private readonly IUserRepository _userRepository;

    public GetUserByIdQueryHandler(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<UserDetailsDto> Handle(GetUserByIdQuery request, CancellationToken cancellationToken)
    {
        var user = await _userRepository.GetByIdAsync(request.Id);
        if (user == null)
            throw new NotFoundBusinessException(Domain.Resources.v1.Message.UserNotFound);
        return user.ToDetailsDto();
    }
}
