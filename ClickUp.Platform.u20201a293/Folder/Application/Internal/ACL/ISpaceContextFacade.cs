
namespace ClickUp.Platform.u20201a293.Folder.Application.Internal.ACL;

public interface ISpaceContextFacade
{
  
    Task<bool> ExistsSpaceForWorkSpaceIdAsync(int workSpaceId);
}