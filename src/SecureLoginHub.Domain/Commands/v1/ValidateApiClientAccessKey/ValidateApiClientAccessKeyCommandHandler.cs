using MediatR;
using SecureLoginHub.Domain.Contracts.v1.Repositories;
using SecureLoginHub.Domain.Contracts.v1.Services;
using SecureLoginHub.Domain.Dto.v1.ApiClients;
using SecureLoginHub.Domain.Exceptions.v1;

namespace SecureLoginHub.Domain.Commands.v1.ValidateApiClientAccessKey;

public class ValidateApiClientAccessKeyCommandHandler : IRequestHandler<ValidateApiClientAccessKeyCommand, ValidateAccessKeyResponseDto>
{
    private readonly IApiClientRepository _apiClientRepository;
    private readonly IAccessKeyHashService _accessKeyHashService;

    public ValidateApiClientAccessKeyCommandHandler(IApiClientRepository apiClientRepository, IAccessKeyHashService accessKeyHashService)
    {
        _apiClientRepository = apiClientRepository;
        _accessKeyHashService = accessKeyHashService;
    }

    public async Task<ValidateAccessKeyResponseDto> Handle(ValidateApiClientAccessKeyCommand request, CancellationToken cancellationToken)
    {
        var apiClient = await _apiClientRepository.GetByNameAsync(request.Name);
        if (apiClient == null)
            throw new NotFoundBusinessException(Resources.v1.Message.ApiClientNotFound);

        if (!apiClient.IsActive())
            throw new ForbiddenBusinessException(Resources.v1.Message.ApiClientInactive);

        if (!_accessKeyHashService.Verify(request.AccessKey, apiClient.AccessKeyHash))
            throw new UnauthorizedBusinessException(Resources.v1.Message.InvalidAccessKey);

        return new ValidateAccessKeyResponseDto(apiClient.Id, apiClient.Name, true);
    }
}
